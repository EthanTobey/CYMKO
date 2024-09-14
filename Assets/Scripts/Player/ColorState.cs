using System.Collections;
using System.Collections.Generic;
using TarodevController;
using UnityEngine;

public class ColorState : MonoBehaviour {
    public int colorsUnlocked;
    private int color;
    private float range = 1f;
    private Vector2 dir;
    [SerializeField] LayerMask attackable;
    private Vector2 meleePos;
    //this will have access to the sprites and animator as needed
    void Start() {
        colorsUnlocked = 0;
        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        meleePos = new Vector2(transform.position.x + col.size.x/2, transform.position.y);
    }

    public void colorShift(int numColor) {
        if (numColor <= colorsUnlocked) {
            color = numColor;
            //update sprite
        }
    }

    public void attack(float moveDir) {
        dir = new Vector2(moveDir, 0);
        dir.Normalize();
        RaycastHit2D[] hits = Physics2D.CircleCastAll(meleePos, range, dir, 0f, attackable);
        for (int i=0; i<hits.Length; i++) {
            AbstractHealth EnemyHealth = hits[i].collider.GetComponent<AbstractHealth>();
            if(EnemyHealth != null) {
                //EnemyHealth.takeDamage(); //or however we do this
            } else { 
                //h.collider.gameObject.getComponent<Destructable>().destroyObject();
            }

        }
    }
}

public class GreyState : ColorState {
}

public class CyanState : ColorState {

}
public class YellowState : ColorState
{

}
public class MagentaState : ColorState
{

}
