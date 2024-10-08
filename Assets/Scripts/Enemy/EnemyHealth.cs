using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the health and health-related events of the enemy with respect to the player state
/// </summary>
public class EnemyHealth : AbstractHealth
{
    [Tooltip("Apply enemy stat configuration.")]
    [SerializeField] protected ScriptableBasicEnemyStats enemyStats;  // enemy scriptable stats
    protected SpriteRenderer sprite;

    [Tooltip ("Enable Debug.")]
    [SerializeField] protected bool enemyHealthDebug; // enables damage event test

    protected PlayerColor playerColorState;    // player's color state script
    protected int currentPlayerColor;         // player's color

    /// <summary>
    /// Initializes relevant player and enemy health/color information
    /// </summary>
    protected override void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;                                                          // set current health to maximum health
        playerColorState = GameObject.FindWithTag("Player").GetComponent<PlayerColor>();
        currentPlayerColor = (int)playerColorState.getColor();                            // extract player's current color state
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
    protected override void Update() 
    {
        currentPlayerColor = (int)playerColorState.getColor();
        if (enemyHealthDebug && Input.GetKeyDown(KeyCode.J)) takeDamage(1);
    }

    /// <summary>
    /// Applies damage to the enemy if conditions are met
    /// </summary>
    /// <param name="damage">amount of damage to apply to the enemy</param>
    public override void takeDamage(int damage)
    {
        // conditions for if enemy is alive and does not match the player's color
        if (isAlive() && color != currentPlayerColor) 
        {
            setCurrentHealth(getCurrentHealth() - damage);
            StartCoroutine(DamageTaken());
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
    protected IEnumerator DamageTaken() {
        float a = 0.5f;
        for (int i = 0; i < 2; i++) {
            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1 - a);
            a = Mathf.Abs(a - 0.5f);
            yield return new WaitForSeconds(0.3f);
        }
    }

    /// <summary>
    /// Handles enemy death event
    /// </summary>
    public override void Die() { base.Die(); Destroy(gameObject); }
}
