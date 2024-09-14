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

    public abstract void takeDamage(int damage);
    public abstract void Die(Boolean isAlive);


}
