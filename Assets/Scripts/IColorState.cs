using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public interface IColorState { // interface to keep track of colorState
    public abstract ColorStates getColor();
    public abstract void colorShift(ColorStates playerColor);
    public abstract bool canAttack(ColorStates enemyColor); //function checks player's current color state against enemy
    public abstract bool isInvincibleAgainst(ColorStates enemyColor); //checks current color of enemy against player
}