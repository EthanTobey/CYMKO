using System;
using UnityEngine;

public abstract class AbstractHealth : MonoBehaviour {
    //class to be utilized when making enemies/player character hp
    //fields maxHealth, currentHealth, and isAlive. Also has takeDamage and Die functions.

    [SerializeField] protected int maxHealth;
    protected int currentHealth;
    protected bool alive;
    protected AbstractColorState color;

    protected virtual void Start() {
        color = GetComponent<AbstractColorState>();
        setCurrentHealth(maxHealth);                                                         // set current health to maximum health
        alive = getCurrentHealth() > 0;                                                     // validates health value
    }

    public virtual void reset() {
        setCurrentHealth(maxHealth); //to preserve override functionality in PlayerHealth
        alive = true;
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

    public abstract void takeDamage(int damage); //for simple colorless attacks or cheats

    public virtual void takeDamage(int damage, ColorStates attackColor) { //does a damage check for color attacks
        if(!color.isInvincibleAgainst(attackColor)) {
            Debug.Log("Taking damage from color: " + attackColor);
            takeDamage(damage);  //deal the damage the normal way
        } else
            Debug.Log("No damage taken - color blocked!");
    }

    public virtual void Die(){
        this.alive = false;
        Debug.Log("An entity is dead.");
    }

}