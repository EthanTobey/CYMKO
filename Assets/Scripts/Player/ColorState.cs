using System.Collections;
using System.Collections.Generic;
using TarodevController;
using UnityEngine;
using UnityEngine.Events;

public class ColorState : MonoBehaviour {
    public int colorsUnlocked;
    private int color;
    [SerializeField] LayerMask enemiesLayer;  //currently unassigned - what is the purpose of this?

    [SerializeField] public ScriptablePlayerAttackStats _atkStats;    //stat values for attack
    [SerializeField] private GameObject projectilePrefab;
   // [SerializeField] int[] damage; //array of damages for each color attack  //NOTE - if we want to make color ENUM and not Int, we can make this a HashTable<enum, int>
    //NOTE - moving damage into ScriptableMoveStats
    private Rigidbody2D _rb;                                //rigidbody component for movement
    private CapsuleCollider2D _col;                         //collider
    private PlayerController pC;

    //dashing variables
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    private bool _canDash = true;
    private Vector2 _dashingDir;

    //TEMP for debugging AOE - delete later once have art
    private bool showAOEGizmo = false;

    //end dashing variables



    //this will have access to the sprites and animator as needed
    void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        pC = GetComponent<PlayerController>();
        color = 0; //start with black as 0
    }

    public int getCurrentColor(){
        return this.color;
    }

    public void colorShift(int numColor) {
        if (numColor <= colorsUnlocked) {
            color = numColor;
            //update sprite, animator, and potentially health script
        }
    }

    public void melee(Vector2 moveDir) {
        Vector2 meleePos = new Vector2(transform.position.x + _col.size.x/2, transform.position.y);
        Vector2 dir = new Vector2(moveDir.x, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        dir.Normalize();
        RaycastHit2D[] hits = Physics2D.CircleCastAll(meleePos, _atkStats.meleeRange, dir, 0f, enemiesLayer);  //NOTE - question - is our melee AOE? this seems like it hits all things in the box? - do we want to hit first enemy instead?
        for (int i=0; i<hits.Length; i++) {
            EnemyHealth EnemyHealth = hits[i].collider.GetComponent<EnemyHealth>(); //this will be a non-abstract health class for enemies
            if(EnemyHealth != null) {
                EnemyHealth.takeDamage(_atkStats.damage[color]); //or however we go about this
            } else { 
                //h.collider.gameObject.getComponent<Destructable>().destroyObject(); //if we have destructables
            }
        }
    }
    
    public void colorAttack(Vector2 moveDir) {
        switch (color) {
            case 1: // a projectile attack, which should call another script to operate the projectile
                if (moveDir == Vector2.zero)
                    moveDir = new Vector2(transform.localScale.x, 0);

                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

                PlayerBulletController bulletController = projectile.GetComponent<PlayerBulletController>();
                if (bulletController != null)
                    bulletController.Initialize(moveDir, _atkStats.projectileSpeed, _atkStats.damage[color]);

                break;
            case 2: //dash
                if (_canDash) {
                    //NOTE - would be good to abstract this to a method
                    _canDash = false;                                                                           //sets candash to false so player cant spam
                    pC._isDashing = true;                                                                          //sets current dashing state to true
                    tr.emitting = true;                                                                        //enable trail renderer to visualize dash
                    _dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));  //gets the dashing direction, CHANGE Y VALUE TO 0 FOR HORIZONTAL ONLY DASH
                    if (_dashingDir == Vector2.zero)                                                     //if no input detected by user, find current direction the player is facing
                        _dashingDir = new Vector2(transform.localScale.x, 0);
                    _rb.velocity = new Vector2(transform.localScale.x * _atkStats.dashingPower, 0f);             //dash
                    StartCoroutine(StopDash());
                    if (pC._isDashing)
                        _rb.velocity = _dashingDir.normalized * _atkStats.dashingPower;
                }
                break;

            case 3: 
                //do AOE attack
                //Note: DrawGizmo could be used to visualize the attack sphere?

                //collect the colliders of everything in radius
                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _atkStats.aoeRadius, enemiesLayer);
                //show AOE gizmo
                showAOEGizmo = true;

                //temporary visual of the AOE attack 
                //for each enemy, get its HealthComponent --> attack/takeDamage
                foreach (Collider2D enemy in colliders) {
                    EnemyHealth EnemyHealth = enemy.GetComponent<EnemyHealth>();
                    if (EnemyHealth != null) {     //check that it is a health that isn't PlayerHealth --> later just check that it is an EnemyHealth once that exists
                        EnemyHealth.takeDamage(_atkStats.damage[color]);   //take damage from the current color
                    }
                    //for proof of concept for now since enemies don't have a health class yet
                    Debug.Log("AOE hit: " +  enemy.gameObject.name);
                }
                //hide AOE attack gizmo - DELETE ONCE HAVE GRAPHICS
                StartCoroutine(ResetGizmoVisible());
                break; 
        }
    }

    //NOTE - only for debug showing attack range for AOE
    void OnDrawGizmos()
    {
        if (showAOEGizmo)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _atkStats.aoeRadius);
        }
    }

    //NOTE - only for debug showing attack range for AOE
    private IEnumerator ResetGizmoVisible()
    {
        yield return new WaitForSeconds(0.5f); // Adjust the time as needed
        showAOEGizmo = false; // Hide the gizmo
    }

    //NOTE: framework for moving color attacks to separate methods later

    //helper for Cyan attack - RANGE
    private void CyanAttack() 
    {
        //move code from switch here later
    }

    //helper for Yellow attack - DASH
    private void YellowAttack()
    {
        //move code from switch here later
    }

    //helper for Magenta attack - AOE
    private void MagentaAttack()
    {
        //move code from siwtch here later
    }

    private IEnumerator StopDash() {
        yield return new WaitForSeconds(_atkStats.dashingTime);        //wait for dash to finish
        tr.emitting = false;                                        //turn off trail
        pC._isDashing = false;                                         //set current dashing state to false
        yield return new WaitForSeconds(_atkStats.dashingCooldown);    //enable cool down
        _canDash = true;                                            // set candash to true after cooldown finish
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (!_canDash)
            if (other.gameObject.CompareTag("Enemy")) {
                Rigidbody2D enemy = other.GetComponent<Rigidbody2D>();
                Debug.Log("collided with enemy");
                if (enemy != null) {
                    EnemyHealth EnemyHealth = enemy.GetComponent<CapsuleCollider2D>().GetComponent<EnemyHealth>(); //this will be a non-abstract health class for enemies
                    Debug.Log("dash attack");
                    EnemyHealth.takeDamage(_atkStats.damage[color]); // change this to yellow?
                }
            }
    }
}
