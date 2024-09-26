using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public abstract class AbstractColorState
    // keeps track 



{
    public ColorStates playerColor;
    public abstract ColorStates getColor();
    public abstract ColorStates colorShift();
    public abstract bool canAttack(Color enemyColor); //function checks player's current color state against enemy
    public abstract bool isInvincibleAgainst(Color enemyColor); //checks current color of enemy against player

    public enum ColorStates
    {
        cyan,
        yellow,
        magenta
    }

}
