using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : EnemyHealth {
    
    private HealthBar healthBar;
    private Boss3Controller boss3Controller;

    protected override void Start() {
        color = GetComponent<AbstractColorState>();
        setCurrentHealth(maxHealth);                                                         // set current health to maximum health
        alive = getCurrentHealth() > 0;                                                     // validates health value

        sprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        this.healthBar = this.transform.GetChild(0).gameObject.GetComponent<HealthBar>();
        boss3Controller = GetComponent<Boss3Controller>();
    }

    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        boss3Controller.HitCount += 1;
        healthBar.UpdateHealth(currentHealth, maxHealth);
    }
}
