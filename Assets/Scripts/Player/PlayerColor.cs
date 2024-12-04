using System.Collections;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class PlayerColor : AbstractColorState {
    public int colorsUnlocked;
    [SerializeField] private bool _independentColor = false;
    [SerializeField] private ScriptablePlayerAttackStats _atkStats;    //stat values for attack
    [SerializeField] private SpriteLibraryAsset[] _spriteLibraries;
    [SerializeField] private AudioClip _colorswitchingSFX;
    [SerializeField] private AudioClip _meleeSFX;
    [SerializeField] private AudioClip _dashSFX;
    [SerializeField] private AudioClip _projSFX;
    [SerializeField] private AudioClip _aoeSFX;

    private PlayerController _controller;
    private PlayerHealth _health;
    private SpriteLibrary _spriteLib;

    private SpriteRenderer _aoeSprite;  //temporary until aoe animation
    private Animation _meleeAnim;
    private Animator _anim;


    //dashing variables
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    private bool _canDash = true;
    private bool _dashing = false;
    private bool _canShoot = true;
    private Vector2 _dashingDir;
    //end dashing variables

    private bool _starting = true; //set to false once inputs become available -- used to freeze player for cutscene
    public bool Starting { get { return _starting; } set { _starting = value; } }

    //this will have access to the sprites and animator as needed
    private void Start() {
        _spriteLib = transform.Find("Sprite").GetComponent<SpriteLibrary>();
        _controller = GetComponent<PlayerController>();
        _health = GetComponent<PlayerHealth>();

        currentColor = ColorStates.white;

        //get gameobject for _meleeWeapon sprite
        _meleeAnim = transform.Find("MeleeWeapon").GetComponent<Animation>();

        //get aoe sprite - start invisible
        _aoeSprite = transform.Find("AOE-Circle").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        _aoeSprite.enabled = false;  //make sure the explosion starts hidden

        _anim = _spriteLib.GetComponent<Animator>();
    }

    public override void colorShift(ColorStates color) {
        if(!_independentColor)
            colorsUnlocked = StaticGameState.colorsUnlocked;
        if ((int)color <= colorsUnlocked && (int)color >= 0) {
            //play color switch SFX if we are not switching to the color we're currently on
            if (_colorswitchingSFX != null && currentColor != color)
                SFXManager.instance.playSoundFXClip(_colorswitchingSFX, transform.position, 0.6f);

            currentColor = color;
            _spriteLib.spriteLibraryAsset = _spriteLibraries[(int)currentColor];
        }
        
    }

    public void melee() {
        Vector2 dir = new Vector2(transform.localScale.x, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        Vector2 meleePos = new Vector2(transform.position.x + dir.x*_col.size.x/2, transform.position.y);
        _anim.SetTrigger("Melee");
        if(Mathf.Abs(_controller.FrameInput.x) > 0)
            _meleeAnim.Play();
        if (_meleeSFX != null)
            SFXManager.instance.playSoundFXClip(_meleeSFX, meleePos, 0.6f);
        StartCoroutine(ClearMelee());
        RaycastHit2D hit = Physics2D.CircleCast(meleePos, _col.size.y*0.45f, dir, _atkStats.meleeRange, _atkStats.enemiesLayer);  //hits first enemy in range in front of player
        if(hit.collider != null) {    
            EnemyHealth EnemyHealth = hit.collider.GetComponent<EnemyHealth>(); //get EnemyHealth from hit collider
            if(EnemyHealth != null) {
                EnemyHealth.takeDamage(_atkStats.damage[0]); //melee is always the "colorless" damage value
                Vector2 direction = (hit.transform.position.x - transform.position.x) > 0 ? Vector2.right : Vector2.left;

                //attempt to deal knockback - "?" operator will make it not call function if enemy doesn't have AbstractEnemyChaser (ie bosses)
                hit.transform.GetComponent<AbstractEnemyChaser>()?.KnockBack(_atkStats.knockbackVel*direction, _atkStats.knockbackTime);
            }
        }
    }
    private IEnumerator ClearMelee() {
        yield return null;
        _anim.ResetTrigger("Melee"); // to ensure it doesn't trigger after player stops running
    }

    public void colorAttack(bool AimingUp) {
        int ink = _health.getStamina();
        switch (currentColor) {
            case ColorStates.cyan: // a projectile attack, which should call another script to operate the projectile
                if(ink >= _atkStats.dashInk && _canDash) {
                    PerformCyanAttack(); //dash
                    _health.setStamina(ink - _atkStats.dashInk);
                }
                break;

            case ColorStates.yellow:
                if (ink >= _atkStats.projectileInk && _canShoot) {
                    PerformYellowAttack(AimingUp); //projectile
                    _health.setStamina(ink - _atkStats.projectileInk);
                }
                break;

            case ColorStates.magenta:
                if (ink >= _atkStats.AOEInk) {
                    PerformMagentaAttack(); //aoe attack
                    _health.setStamina(_health.getStamina() - _atkStats.AOEInk);
                }
                break;
        }
    }

    public void PerformCyanAttack() {
        if (_canDash) {
            _canDash = false;                                                                           //sets candash to false so player cant spam
            _controller._isDashing = true;                                                              //sets current dashing state to true in controller
            _dashing = true;                                                                             //for damage check
            tr.emitting = true;                                                                        //enable trail renderer to visualize dash
            _anim.SetBool("Dashing",true);

            //disable collisions with enemies while dashing
            IgnoreEnemyCollisions(true); // basic enemy collisions already disabled, but this is still needed for bosses
            _health.SetInvulnerable(true);  //start I-Frames
            _dashingDir = new Vector2(transform.localScale.x, 0);  //no need to collect inputs
            _rb.velocity = _dashingDir.normalized * _atkStats.dashingPower;  //dash
            StartCoroutine(Dash());

            if (_dashSFX != null)
                SFXManager.instance.playSoundFXClip(_dashSFX, transform.position, 0.6f);
        }

    }

    public void PerformYellowAttack(bool ShootUp) {
        if (_canShoot) {
            _canShoot = false;  //start shoot cooldown
            StartCoroutine(ShootCooldown());

            Vector2 shootDir; // vector to aim the projectile
            string triggerKey; //corresponding trigger for animator call
            if (ShootUp) {
                shootDir = Vector2.up*_col.size.y/2; //shoot up if player is aiming up
                triggerKey = "ProjUp";
            } else {
                shootDir = new Vector2(transform.localScale.x*_col.size.x/2, 0);  //shoot in horizontal direction player is facing if not aiming up
                triggerKey = "ProjFwd";
            }
            _anim.SetTrigger(triggerKey);
            StartCoroutine(ClearProjectile(triggerKey));
            GameObject projectile = Instantiate(_atkStats.projectilePrefab, transform.position, Quaternion.identity);
            PlayerProjectileController bulletController = projectile.GetComponent<PlayerProjectileController>();

            if (bulletController != null)
                bulletController.Initialize(shootDir, _atkStats.projectileSpeed, _atkStats.damage[(int)currentColor]);

            if (_projSFX != null)
                SFXManager.instance.playSoundFXClip(_projSFX, (Vector2)transform.position + shootDir, 0.6f);
        }
    }
    private IEnumerator ClearProjectile(string triggerKey) { // covers firing a projectile in the air where no animation plays
        yield return null;
        _anim.ResetTrigger(triggerKey);
    }

    //helper method to terminate dash
    private IEnumerator Dash() {
        yield return new WaitForSeconds(_atkStats.dashingTime);        //wait for dash to finish
        StartCoroutine(StopDash());
    }

    private IEnumerator StopDash() {
        _controller._isDashing = false;                                         //set current dashing state to false
        if (_dashing) { //as opposed to knockback
            IgnoreEnemyCollisions(false);                               //re-enable enemy collisions
            _health.SetInvulnerable(false);                              //end I-Frames
            _anim.SetBool("Dashing", false);
            _dashing = false;                                           //disables damage
            tr.emitting = false;                                        //turn off trail
            yield return new WaitForSeconds(_atkStats.dashingCooldown);    //enable cool down
            _canDash = true;                                            // set candash to true after cooldown finish
        }
    }

    private IEnumerator ShootCooldown() {
        yield return new WaitForSeconds(_atkStats.shootCooldown);
        _canShoot = true;
    }

    //helper method to disable or re-enable collisions with enemies
    private void IgnoreEnemyCollisions(bool ignore) {
        //collect all enemies in scene
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        //iterate through list, editing collision with each enemy
        foreach (GameObject enemy in enemies) {
            Collider2D enemyCollider = enemy.GetComponent<Collider2D>();    //get collider of the enemy
            if (enemyCollider != null) {
                Physics2D.IgnoreCollision(_col, enemyCollider, ignore);   //set whether or not to ignore collision based on boolean input
            }
        }
    }

    public void PerformMagentaAttack() {
        //collect the colliders of everything in radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _atkStats.aoeRadius, _atkStats.enemiesLayer);
        
        //show AOE sprite
        StartCoroutine("ShowAOE");

        if (_aoeSFX != null)
            SFXManager.instance.playSoundFXClip(_aoeSFX, transform.position, 0.6f);

        //temporary visual of the AOE attack 
        //for each enemy, get its HealthComponent --> attack/takeDamage
        foreach (Collider2D enemy in colliders) {
            EnemyHealth EnemyHealth = enemy.GetComponent<EnemyHealth>();
            if (EnemyHealth != null) {     //check that it is a health that isn't PlayerHealth --> later just check that it is an EnemyHealth once that exists
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor], currentColor);   //deals color damage
            }
            //for proof of concept for now since enemies don't have a health class yet
            Debug.Log("AOE hit: " + enemy.gameObject.name);
        }
    }

    //helper coroutine to show and hide aoe sprite
    private IEnumerator ShowAOE() {
        _controller._isDashing = true;
        _rb.velocity = Vector2.zero; //AOE also stops player movement
        _anim.SetTrigger("AOE");
        _aoeSprite.enabled = true;  //show the explosion
        yield return new WaitForSeconds(0.15f);
        _controller._isDashing = false;
        _aoeSprite.enabled = false;  //despawn the bomb
    }

    

    //If player is dashing and touches enemy, enemy takes damage -- REQUIRES THE SECOND TRIGGER COLLIDER
    private void OnTriggerEnter2D(Collider2D other) {
        //if dashing
        if (_dashing) {
            //if hit enemy
            if (other != null && other.gameObject.CompareTag("Enemy")) { 
                EnemyHealth EnemyHealth = other.GetComponent<Collider2D>().GetComponent<EnemyHealth>();
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor], currentColor); //deals color damage (cyan type)
            }
        }
        if (!_starting && _controller._isDashing && Mathf.Abs(_rb.velocity.x) < 0.5f) // if the dash has lost momentum (colliding with something)
            StartCoroutine(StopDash()); //hitting a wall stops the dash (or knockback)
    }
}