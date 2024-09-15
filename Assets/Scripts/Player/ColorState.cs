using System.Collections;
using System.Collections.Generic;
using TarodevController;
using UnityEngine;

public class ColorState : MonoBehaviour {
    public int colorsUnlocked;
    private int color;
    private float range = 1f;
    private Vector2 dir;
    private Vector2 meleePos;
    [SerializeField] LayerMask attackable;
    [SerializeField] int[] damage; //array of damages for each color attack

    //this will have access to the sprites and animator as needed
    void Start() {
        colorsUnlocked = 0;
        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        meleePos = new Vector2(transform.position.x + col.size.x/2, transform.position.y);
    }

    public void colorShift(int numColor) {
        if (numColor <= colorsUnlocked) {
            color = numColor;
            //update sprite, animator, and potentially health script
        }
    }

    public void attack(float moveDir) {
        dir = new Vector2(moveDir, 0); //attack direction follows player's movement, we can change this to follow the mouse or depend on different keybinds
        dir.Normalize();
        switch (color) {
            case 0: //a melee attack
                RaycastHit2D[] hits = Physics2D.CircleCastAll(meleePos, range, dir, 0f, attackable);
                for (int i=0; i<hits.Length; i++) {
                    AbstractHealth EnemyHealth = hits[i].collider.GetComponent<AbstractHealth>(); //this will be a non-abstract health class for enemies
                    if(EnemyHealth != null) {
                        EnemyHealth.takeDamage(damage[color]); //or however we go about this
                    } else { 
                        //h.collider.gameObject.getComponent<Destructable>().destroyObject(); //if we have destructables
                    }
                }
                break;
            case 1: break; // a projectile attack, which should call another script to operate the projectile
            case 2: break; //??
            case 3: break; //aoe?
        }
    }
}
