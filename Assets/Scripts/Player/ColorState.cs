using System.Collections;
using System.Collections.Generic;
using TarodevController;
using UnityEngine;
using UnityEngine.Events;

public class ColorState : MonoBehaviour {
    public int colorsUnlocked;
    private int color;
    private float range = 1f;
    private Vector2 dir;
    private Vector2 meleePos;
    [SerializeField] LayerMask attackable;
    [SerializeField] int[] damage; //array of damages for each color attack
    [SerializeField] private ScriptableMoveStats _stats;    //values for movement
    private Rigidbody2D _rb;                                //rigidbody component for movement
    private CapsuleCollider2D _col;                         //collider
    private PlayerController pC;

    //dashing variables
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    private bool _canDash = true;
    private Vector2 _dashingDir;
    private bool dashAttack = false;
    //end dashing variables

  
    //this will have access to the sprites and animator as needed
    void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        pC = GetComponent<PlayerController>();
        meleePos = new Vector2(transform.position.x + _col.size.x/2, transform.position.y);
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
        dir = new Vector2(moveDir.x, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        dir.Normalize();
        RaycastHit2D[] hits = Physics2D.CircleCastAll(meleePos, range, dir, 0f, attackable);
        for (int i=0; i<hits.Length; i++) {
            AbstractHealth EnemyHealth = hits[i].collider.GetComponent<AbstractHealth>(); //this will be a non-abstract health class for enemies
            if(EnemyHealth != null) {
                EnemyHealth.takeDamage(damage[color]); //or however we go about this
            } else { 
                //h.collider.gameObject.getComponent<Destructable>().destroyObject(); //if we have destructables
            }
        }
    }
    
    public void colorAttack(Vector2 moveDir) {
        switch (color) {
            case 1: break; // a projectile attack, which should call another script to operate the projectile

            case 2: //dash
                if (_canDash) {
                    Debug.Log($"Dashing with color: {color}");
                    dashAttack = true;
                    _canDash = false;                                                                           //sets candash to false so player cant spam
                    pC._isDashing = true;                                                                          //sets current dashing state to true
                    tr.emitting = true;                                                                        //enable trail renderer to visualize dash
                    _dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));  //gets the dashing direction, CHANGE Y VALUE TO 0 FOR HORIZONTAL ONLY DASH
                    if (_dashingDir == Vector2.zero)                                                     //if no input detected by user, find current direction the player is facing
                        _dashingDir = new Vector2(transform.localScale.x, 0);
                    _rb.velocity = new Vector2(transform.localScale.x * _stats.dashingPower, 0f);             //dash
                    StartCoroutine(StopDash());
                    if (pC._isDashing)
                        _rb.velocity = _dashingDir.normalized * _stats.dashingPower;
                }
                break;

            case 3: break; //aoe?
        }
    }
    
    private IEnumerator StopDash() {
        yield return new WaitForSeconds(_stats.dashingTime);        //wait for dash to finish
        dashAttack = false;
        tr.emitting = false;                                        //turn off trail
        pC._isDashing = false;                                         //set current dashing state to false
        yield return new WaitForSeconds(_stats.dashingCooldown);    //enable cool down
        _canDash = true;                                            // set candash to true after cooldown finish
    }

     private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("Enemy")) {
            Rigidbody2D enemy = other.GetComponent<Rigidbody2D>();
            Debug.Log("collided with enemy");

            if(dashAttack) {

            if(enemy != null) {
                // AbstractHealth EnemyHealth = enemy.GetComponent<Collider>().GetComponent<AbstractHealth>(); //this will be a non-abstract health class for enemies
               
                Debug.Log("dash attack");

                // EnemyHealth.takeDamage(damage[color]); // change this to yellow?
                
                
                 }
            }
           
        }
    }

}
