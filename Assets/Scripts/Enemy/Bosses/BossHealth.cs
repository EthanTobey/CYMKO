using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : EnemyHealth {
    
    private EnemyHealthBar healthBar;

    protected override void Start() {
        color = GetComponent<AbstractColorState>();
        setCurrentHealth(maxHealth);                                                         // set current health to maximum health
        alive = getCurrentHealth() > 0;                                                     // validates health value

        sprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        this.healthBar = this.transform.GetChild(0).gameObject.GetComponent<EnemyHealthBar>();
    }

    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        //healthBar.UpdateHealth(currentHealth, maxHealth); //commented out until boss health bars are fixed
    }
}
