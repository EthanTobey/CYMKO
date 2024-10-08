using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : EnemyHealth {
    protected override void Start() {
        sprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;                                                          // set current health to maximum health
        playerColorState = GameObject.FindWithTag("Player").GetComponent<PlayerColor>();
        currentPlayerColor = (int)playerColorState.getColor();                            // extract player's current color state
        color = enemyStats.EnemyColor;                                                      // set enemy color from the scriptable stats
        alive = getCurrentHealth() > 0;                                                     // validates enemy health value
    }
}
