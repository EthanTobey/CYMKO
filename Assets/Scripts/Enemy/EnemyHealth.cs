using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the health and health-related events of the enemy with respect to the player state
/// </summary>
public class EnemyHealth : AbstractHealth
{
    [Tooltip("Apply enemy stat configuration.")]
    [SerializeField] private ScriptableBasicEnemyStats enemyStats;  // enemy scriptable stats

    [Tooltip ("Enable Debug.")]
    [SerializeField] private bool enemyHealthDebug; // enables damage event test

    private ColorState playerColorState;    // player's color state script
    private int currentPlayerColor;         // player's color

    /// <summary>
    /// Initializes relevant player and enemy health/color information
    /// </summary>
    public override void Start()
    {
        currentHealth = maxHealth;                                                          // set current health to maximum health
        playerColorState = GameObject.FindWithTag("Player").GetComponent<ColorState>();
        currentPlayerColor = playerColorState.getCurrentColor();                            // extract player's current color state
        color = enemyStats.EnemyColor;                                                      // set enemy color from the scriptable stats
        alive = getCurrentHealth() > 0;                                                     // validates enemy health value

        // initialization log
        print("Enemy Initialization:\n" +
                "Enemy Health: " + currentHealth + "\n" +
                "Player Color: " + currentPlayerColor + "\n" + 
                "Enemy Color: " + color + "\n" +
                "Alive: " + alive + "\n"
        );
    }

    /// <summary>
    /// Tracks player's color state and initiaties a test damage event
    /// </summary>
    public override void Update() 
    {
        currentPlayerColor = playerColorState.getCurrentColor();
        if (enemyHealthDebug && Input.GetKeyDown(KeyCode.J)) takeDamage(1);
    }

    /// <summary>
    /// Applies damage to the enemy if conditions are met
    /// </summary>
    /// <param name="damage">amount of damage to apply to the enemy</param>
    public override void takeDamage(int damage)
    {
        Debug.Log("damage should take: " + damage);
        // conditions for if enemy is alive and does not match the player's color
        if (isAlive() && color != currentPlayerColor) 
        {
            setCurrentHealth(getCurrentHealth() - damage);
            if (getCurrentHealth() <= 0) Die();
        }

        // damage event log
        print("Damage Event:\n" +
                "Enemy Health: " + getCurrentHealth()  + "\n" +
                "Player Color: " + currentPlayerColor + "\n" +
                "Enemy Color: " + color + "\n" +
                "Alive: " + isAlive() + "\n"
        );
    }

    /// <summary>
    /// Handles enemy death event
    /// </summary>
    public override void Die() { base.Die(); Destroy(gameObject); }
}
