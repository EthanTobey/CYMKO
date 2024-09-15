using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractHealth : MonoBehaviour
    //class to be utilized when making enemies/player character hp
    //fields maxHealth, currentHealth, and isAlive. Also has takeDamage and Die functions.
{
    public int maxHealth;
    public int currentHealth;
    public Boolean isAlive;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        
    }

    public abstract void takeDamage(int damage); //could add, int color arg here
        /* take damage could look like:   
        takeDamage(int damage, int attackColor) {
            if (attackColor != color) // where color is the enemy's color
                currentHealth -= damage;
                //animations and sound fx here
        } */

    public abstract void Die(Boolean isAlive);


}
