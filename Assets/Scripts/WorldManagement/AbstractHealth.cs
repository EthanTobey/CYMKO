using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractHealth : MonoBehaviour
    //class to be utilized when making enemies/player character hp
    //fields maxHealth, currentHealth, and isAlive. Also has takeDamage and Die functions.
{
    [SerializeField] protected int maxHealth;
    protected int currentHealth;
    protected bool alive;
    protected int color;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        color = 0;
        alive = true;
    }

    protected virtual void Update(){}

    public virtual void reset(){
        currentHealth = maxHealth;
        color = 0;
        alive = true;
    }

    public virtual void setColor(int hue){
        this.color = hue;
    }

    public virtual int getColor(){
        return this.color;
    }

    public virtual bool isAlive(){
        return this.alive;
    }

    public virtual int getCurrentHealth(){
        return this.currentHealth;
    }

    public virtual void setCurrentHealth(int value){
        this.currentHealth = value;
    }

    public virtual int getMaxHealth(){
        return this.maxHealth;
    }
    

    public abstract void takeDamage(int damage); //, string attackColor); //could add, int color arg here
        /* take damage could look like:   
        takeDamage(int damage, int attackColor) {
            if (attackColor != color) // where color is the enemy's color
                currentHealth -= damage;
                //animations and sound fx here
        } */

    public virtual void Die(){
        this.alive = false;
        Debug.Log("The entity is dead.");
    }

}