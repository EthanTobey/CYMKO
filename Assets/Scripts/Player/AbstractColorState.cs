using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractColorState
    // keeps track 

{
    public Color attackColor;

    public abstract bool canAttack(Color enemyColor); //function checks player's current color state against enemy
    public abstract bool isInvincibleAgainst(Color enemyColor); //checks current color of enemy against player

}
