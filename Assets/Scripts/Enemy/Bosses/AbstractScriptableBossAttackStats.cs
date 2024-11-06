using UnityEngine;

// use for attack related stats
//defines stats for all shared colored attacks and other attack properties between bosses
public abstract class AbstractScriptableBossAttackStats : ScriptableObject
{
    [Header("GENERAL")]

    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask playerLayer;

    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f;


    [Header("Charge")]

    [Tooltip("Charge Attack Color")]
    public ColorStates chargeColor = ColorStates.cyan;

    [Tooltip("Charge Attack Damage")]
    public int chargeDamage = 2;

    [Tooltip("Charge Range")]
    public float chargeRange = 10f;

    [Tooltip("How long the attack lasts")]
    public float chargeAttackDuration = 1f;

    [Tooltip("Power of charge velocity")]
    public float chargingPower = 35f;

    [Tooltip("How long the charge takes to start moving")] //the puma has to "charge up" its charge
    public float chargeDelay = 1f;

    [Tooltip("How long the boss is stunned after completing the charge")]
    public float stunDuration = 1.5f;

    [Tooltip("The cooldown for the charge attack to be useable again")]
    public float chargeCooldown = 8f;
    
    [Tooltip("The time the player flies from knockback before regaining control")]
    public float flyTime = 0.5f;


    [Header("Ink Spit")]   

    [Tooltip("Prefab for the spit projectile")]
    public GameObject spitProjectilePrefab;

    [Tooltip("Prefab for the spit projectile")]
    public GameObject spitPuddlePrefab;

    [Tooltip("Prefab for the spit projectile")]
    public float spitSpeed = 7;

    [Tooltip("Error margin betweenspits in the volley")]
    public float spitErrorMargin = 0.15f;

    [Tooltip("Gravity level applied to spit projectile")]
    public float spitGravityScale = 1f;

    [Tooltip("Min attack range for spit attack")]
    public float minSpitRange = 3.5f;

    [Tooltip("Max attack range for spit attack")]
    public float maxSpitRange = 20f;

    [Tooltip("Impact damage of spit attack")]
    public int spitImpactDamage = 2;

    [Tooltip("Impact damage of spit attack")]
    public int spitTickDamage = 1;  //idea is to do 1 dps persistent for a few seconds

    [Tooltip("Spit puddle duration")]
    public float spitDuration = 3f;

    [Tooltip("Spit time per tick")]
    public int spitTimePerTick = 1;   //NOTE must be int rn b/c playerhealth is ints

    [Tooltip("Cooldown of spit attack")]
    public float spitCooldown = 4f;
    [Tooltip("How long the boss stands still while spitting")]
    public float spitStopMoveDuration = 1f;


    [Header("Ink Bomb")]   
    [Tooltip("Enemy's bomb attack damage")]
    public int bombDamage = 2;

    [Tooltip("Enemy's bomb attack cooldown")]
    public float bombCooldown = 3;

    [Tooltip("Bomb attack flying speed")]
    public float bombFlySpeed = 10f;

    [Tooltip("Explosion radius of bomb attack")]
    public float bombExplosionRadius = 2f;

    [Tooltip("Explosion delay of bomb attack")]
    public float bombDuration = 5f;

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;
}