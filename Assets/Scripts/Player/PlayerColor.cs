using System.Collections;
using UnityEngine;

public class PlayerColor : AbstractColorState {
    public int colorsUnlocked;
    [SerializeField] bool independentColor = false;
    [SerializeField] public ScriptablePlayerAttackStats _atkStats;    //stat values for attack
    private PlayerController controller;
    private PlayerHealth health;

    private SpriteRenderer aoeSprite;  //temporary until aoe animation
    private SpriteRenderer meleeWeapon;


    //dashing variables
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    private bool _canDash = true;
    private Vector2 _dashingDir;
    //end dashing variables


    //this will have access to the sprites and animator as needed
    private void Start() {
        controller = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();

        currentColor = ColorStates.white;
        //start with white/greyscale as 0
        sprite.enabled = false; //disables the color-changing part of the sprite initially

        //get gameobject for meleeWeapon sprite
        meleeWeapon = transform.Find("MeleeWeapon").gameObject.GetComponent<SpriteRenderer>();  //
        meleeWeapon.enabled = false;

        //get aoe sprite - start invisible
        aoeSprite = transform.Find("AOE-Circle").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        aoeSprite.enabled = false;  //make sure the explosion starts hidden
    }


    public override void colorShift(ColorStates color) {
        if(!independentColor)
            colorsUnlocked = StaticGameState.colorsUnlocked;

        if ((int)color <= colorsUnlocked && (int)color >= 0) {  
            sprite.enabled = true;
            currentColor = color;
            Debug.Log("Current color state: " + currentColor);
            switch(color) { //for now just switches sprite color, will switch sprite, I'm just lazy
                case ColorStates.cyan:
                    sprite.color = Color.cyan;
                    break;
                case ColorStates.yellow:
                    sprite.color = Color.yellow;
                    break;
                case ColorStates.magenta:
                    sprite.color = Color.magenta;
                    break;
                case ColorStates.white:
                    sprite.color = Color.white;
                    sprite.enabled = false;  //by convention, disable the overlay sprite
                    break;
            }
            //update sprite, animator, and potentially health script
        }
    }

    public void melee() {
        Vector2 dir = new Vector2(transform.localScale.x, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        Vector2 meleePos = new Vector2(transform.position.x + dir.x*_col.size.x/2, transform.position.y);
        StartCoroutine(ShowMelee()); //will replace with an animator call
        RaycastHit2D hit = Physics2D.CircleCast(meleePos, _atkStats.meleeRange, dir, 0f, _atkStats.enemiesLayer);  //hits first enemy in the range
        if(hit.collider != null) {    
            EnemyHealth EnemyHealth = hit.collider.GetComponent<EnemyHealth>(); //get EnemyHealth from hit collider
            if(EnemyHealth != null) {
                EnemyHealth.takeDamage(_atkStats.damage[0]); //melee is always the "colorless" damage value
                Vector2 direction = (hit.transform.position.x - transform.position.x) > 0 ? Vector2.right : Vector2.left;

                //attempt to deal knockback - "?" operator will make it not call function if enemy doesn't have AbstractEnemyChaser (ie bosses)
                hit.transform.GetComponent<AbstractEnemyChaser>()?.KnockBack(_atkStats.knockbackVel*direction, _atkStats.knockbackTime);
                
            } else { 
                //h.collider.gameObject.getComponent<Destructable>().destroyObject(); //if we have destructables
            }
        }
    }
    private IEnumerator ShowMelee() {
        Vector2 weaponPos;
        meleeWeapon.enabled = true;
        while (meleeWeapon.transform.localRotation.z > 0) {
            weaponPos = new Vector2(transform.position.x-0.04f*transform.localScale.x, transform.position.y-0.1f);
            meleeWeapon.transform.RotateAround(weaponPos, transform.localScale.x*Vector3.forward, -150*Time.deltaTime*4);
            yield return null;
        }
        meleeWeapon.transform.localEulerAngles = new Vector3 (0,0,150);
        meleeWeapon.transform.localPosition = new Vector2(0.11f, 0.17f);
        meleeWeapon.enabled = false;
    }

    public void colorAttack(bool AimingUp) {
        int ink = health.getStamina();
        switch (currentColor) {
            case ColorStates.cyan: // a projectile attack, which should call another script to operate the projectile
                if(ink >= _atkStats.dashInk && _canDash) {
                    PerformCyanAttack(); //dash
                    health.setStamina(ink - _atkStats.dashInk);
                }
                break;

            case ColorStates.yellow:
                if (ink >= _atkStats.projectileInk) {
                    PerformYellowAttack(AimingUp); //projectile
                    health.setStamina(ink - _atkStats.projectileInk);
                }
                break;

            case ColorStates.magenta:
                if (ink >= _atkStats.AOEInk) {
                    PerformMagentaAttack(); //aoe attack
                    health.setStamina(health.getStamina() - _atkStats.AOEInk);
                }
                break;
        }
    }

    public void PerformCyanAttack() {
        if (_canDash) {
            _canDash = false;                                                                           //sets candash to false so player cant spam
            controller._isDashing = true;                                                                          //sets current dashing state to true
            tr.emitting = true;                                                                        //enable trail renderer to visualize dash

            //disable collisions with enemies while dashing
            IgnoreEnemyCollisions(true); // basic enemy collisions already disabled, but this is still needed for bosses
            _dashingDir = new Vector2(transform.localScale.x, 0);  //no need to collect inputs
            _rb.velocity = new Vector2(transform.localScale.x * _atkStats.dashingPower, 0f);             //dash
            StartCoroutine(StopDash());
            if (controller._isDashing)
            {
                _rb.velocity = _dashingDir.normalized * _atkStats.dashingPower;  //continue applying dash velocity while still dashing
            }
        }

    }

    public void PerformYellowAttack(bool ShootUp) {
        Vector2 shootDir; // vector to aim the projectile
        if (ShootUp)
            shootDir = Vector2.up; //shoot up if player is aiming up
        else
            shootDir = new Vector2(transform.localScale.x, 0);  //shoot in horizontal direction player is facing if not aiming up
        GameObject projectile = Instantiate(_atkStats.projectilePrefab, transform.position, Quaternion.identity);
        PlayerProjectileController bulletController = projectile.GetComponent<PlayerProjectileController>();

        if (bulletController != null)
            bulletController.Initialize(shootDir, _atkStats.projectileSpeed, _atkStats.damage[(int)currentColor]);
    }

    //helper method to terminate dash
    private IEnumerator StopDash() {
        yield return new WaitForSeconds(_atkStats.dashingTime);        //wait for dash to finish
        IgnoreEnemyCollisions(false);                               //re-enable enemy collisions
        tr.emitting = false;                                        //turn off trail
        controller._isDashing = false;                                         //set current dashing state to false
        yield return new WaitForSeconds(_atkStats.dashingCooldown);    //enable cool down
        _canDash = true;                                            // set candash to true after cooldown finish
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

    public void PerformMagentaAttack()
    {
        //collect the colliders of everything in radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _atkStats.aoeRadius, _atkStats.enemiesLayer);
        
        //show AOE sprite
        StartCoroutine("ShowAOE");

        //temporary visual of the AOE attack 
        //for each enemy, get its HealthComponent --> attack/takeDamage
        foreach (Collider2D enemy in colliders)
        {
            EnemyHealth EnemyHealth = enemy.GetComponent<EnemyHealth>();
            if (EnemyHealth != null)
            {     //check that it is a health that isn't PlayerHealth --> later just check that it is an EnemyHealth once that exists
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor], currentColor);   //deals color damage
            }
            //for proof of concept for now since enemies don't have a health class yet
            Debug.Log("AOE hit: " + enemy.gameObject.name);
        }
    }

    //helper coroutine to show and hide aoe sprite
    private IEnumerator ShowAOE() {
        aoeSprite.enabled = true;  //show the explosion
        yield return new WaitForSeconds(0.15f);
        aoeSprite.enabled = false;  //despawn the bomb
    }

    

    //If player is dashing and touches enemy, enemy takes damage -- REQUIRES THE SECOND TRIGGER COLLIDER
    private void OnTriggerEnter2D(Collider2D other) {
        //if dashing
        if (controller._isDashing) {
            //if hit enemy
            if (other != null && other.gameObject.CompareTag("Enemy")) { 
                EnemyHealth EnemyHealth = other.GetComponent<Collider2D>().GetComponent<EnemyHealth>();
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor], currentColor); //deals color damage (cyan type)
            }
        }
    }
}