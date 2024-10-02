using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.Events;

public class PlayerColor : AbstractColorState {
    public int colorsUnlocked;
    [SerializeField] public ScriptablePlayerAttackStats _atkStats;    //stat values for attack
    private PlayerController controller;
    private PlayerHealth health;

    private SpriteRenderer aoeSprite;  //temporary until aoe animation


    //dashing variables
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    private bool _canDash = true;
    private Vector2 _dashingDir;
    //end dashing variables


    //this will have access to the sprites and animator as needed
    void Start() {
        controller = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();

        currentColor = ColorStates.white;
        //start with white/greyscale as 0

        //get aoe sprite - start invisible
        aoeSprite = transform.Find("AOE-Circle").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        aoeSprite.enabled = false;  //make sure the explosion starts hidden
    }


    public override void colorShift(ColorStates color) {
        if ((int)color <= colorsUnlocked) {
            currentColor = color;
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
            }
            //update sprite, animator, and potentially health script
        }
    }

    public void melee(Vector2 moveDir) {
        Vector2 dir = new Vector2(moveDir.x, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        dir.Normalize();
        Vector2 meleePos = new Vector2(transform.position.x + dir.x*_col.size.x/2, transform.position.y);
        RaycastHit2D[] hits = Physics2D.CircleCastAll(meleePos, _atkStats.meleeRange, dir, 0f, _atkStats.enemiesLayer);  //NOTE - question - is our melee AOE? this seems like it hits all things in the box? - do we want to hit first enemy instead?
        for (int i=0; i<hits.Length; i++) {
            EnemyHealth EnemyHealth = hits[i].collider.GetComponent<EnemyHealth>(); //this will be a non-abstract health class for enemies
            if(EnemyHealth != null) {
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor]); //or however we go about this
            } else { 
                //h.collider.gameObject.getComponent<Destructable>().destroyObject(); //if we have destructables
            }
        }
    }
    
    public void colorAttack(Vector2 moveDir) {
        int ink = health.getStamina();
        switch (currentColor) {
            case ColorStates.cyan: // a projectile attack, which should call another script to operate the projectile
                if(ink >= _atkStats.dashInk) {
                    PerformCyanAttack(moveDir); //dash
                    health.setStamina(ink - _atkStats.dashInk);
                }
                break;

            case ColorStates.yellow:
                if (ink >= _atkStats.projectileInk) {
                    PerformYellowAttack(moveDir); //projectile
                    health.setStamina(ink - _atkStats.projectileInk);
                }
                break;

            case ColorStates.magenta:
                if (ink >= _atkStats.AOEInk) {
                    PerformMagentaAttack(moveDir); //aoe attack
                    health.setStamina(health.getStamina() - _atkStats.AOEInk);
                }
                break;
        }
    }

    public void PerformCyanAttack(Vector2 moveDir)
    {
        
        if (_canDash)
        {
            _canDash = false;                                                                           //sets candash to false so player cant spam
            controller._isDashing = true;                                                                          //sets current dashing state to true
            tr.emitting = true;                                                                        //enable trail renderer to visualize dash

            //disable collisions with enemies while dashing
            IgnoreEnemyCollisions(true);

            _dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));  //gets the dashing direction, CHANGE Y VALUE TO 0 FOR HORIZONTAL ONLY DASH
            if (_dashingDir == Vector2.zero) { //if no input detected by user, find current direction the player is facing
                _dashingDir = new Vector2(transform.localScale.x, 0);
            }
            _rb.velocity = new Vector2(transform.localScale.x * _atkStats.dashingPower, 0f);             //dash
            StartCoroutine(StopDash());
            if (controller._isDashing)
            {
                _rb.velocity = _dashingDir.normalized * _atkStats.dashingPower;  //continue applying dash velocity while still dashing
            }
        }

    }

    public void PerformYellowAttack(Vector2 moveDir)
    {
        if (moveDir == Vector2.zero)
        {
            moveDir = new Vector2(transform.localScale.x, 0);
        }
        GameObject projectile = Instantiate(_atkStats.projectilePrefab, transform.position, Quaternion.identity);
        PlayerBulletController bulletController = projectile.GetComponent<PlayerBulletController>();

        if (bulletController != null)
        {
            bulletController.Initialize(moveDir, _atkStats.projectileSpeed, _atkStats.damage[(int)currentColor]);
        }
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

    public void PerformMagentaAttack(Vector2 moveDir)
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
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor]);   //take damage from the current color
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
                EnemyHealth EnemyHealth = other.GetComponent<CapsuleCollider2D>().GetComponent<EnemyHealth>();
                EnemyHealth.takeDamage(_atkStats.damage[(int)currentColor]);
            }

        }
    }
}