using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the health and health-related events of the enemy with respect to the player state
/// </summary>
public class EnemyHealth : AbstractHealth {

    [Tooltip("Enemy sprite")]
    protected SpriteRenderer sprite;

    [Tooltip ("Enable Debug.")]
    [SerializeField] protected bool enemyHealthDebug; // enables damage event test

    [SerializeField] private AudioClip meleeSFX;

    /// <summary>
    /// Initializes relevant player and enemy health/color information
    /// </summary>
    protected override void Start() {
        base.Start();
        sprite = GetComponent<SpriteRenderer>();

        // initialization log
        if(enemyHealthDebug)
            print("Enemy Initialization:\n" +
                    "Enemy Health: " + currentHealth + "\n" +
                    "Enemy Color: " + color + "\n" +
                    "Alive: " + alive + "\n"
            );
    }

    /// <summary>
    /// Tracks player's color state and initiaties a test damage event
    /// </summary>
    protected void Update() {
        if (enemyHealthDebug && Input.GetKeyDown(KeyCode.J)) takeDamage(1);
    }

    /// <summary>
    /// Applies damage to the enemy if conditions are met
    /// </summary>
    /// <param name="damage">amount of damage to apply to the enemy</param>
    public override void takeDamage(int damage) {
        if (isAlive()) { //if dead gameobject shouldn't even exist, but just in case
            setCurrentHealth(getCurrentHealth() - damage);
            if(meleeSFX != null)
                SFXManager.instance.playSoundFXClip(meleeSFX, transform, 1f);
            StartCoroutine(DamageTaken());
            if (getCurrentHealth() <= 0) Die();
        }

        // damage event log
        if(enemyHealthDebug)
            print("Damage Event:\n" +
                    "Enemy Health: " + getCurrentHealth()  + "\n" +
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
