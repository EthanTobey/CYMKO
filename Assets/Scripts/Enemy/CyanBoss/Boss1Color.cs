using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1Color : AbstractColorState {
    [SerializeField] public ScriptableBoss1AttackStats _cyanStats; //needs: damage array for each attack, melee range, spear speed, aoe range (see player attack stats for reference)
    private Boss1Controller b1C;

    void Start() {
        b1C = gameObject.GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
        currentColor = ColorStates.cyan; //starts as cyan (and stays there
    }

    // this is the only boss not to override colorShift(ColorStates bossColor) since it only has one color state (there is no color less than cyan for a boss)

    public void attack(int attackType, Vector2 attackDir) { 
        switch (attackType) {
            case 0: Slash(attackDir);
                break;
            case 1: Stab(attackDir); 
                break;
            case 2: PushBack(attackDir);
                break;
            case 3: ThrowSpear(attackDir);
                break;
            case 4: GroundPound();
                break;
        }
    }

    private void Slash(Vector2 slashDir) { // basic melee slash attack
    }

    private void Stab(Vector2 stabDir) { 
    
    }

    private void PushBack(Vector2 pushDir) { // pushes player out of melee range
    
    }

    private void ThrowSpear(Vector2 throwDir) { // launches spear/projectile in forward facing direction -- pure projectile (horizontal not lobbed/arc)
        
    }

    private void GroundPound() { //an AOE attack (all directions no direction)

    }
}
