using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "MagentaBoss/AttackStats")]
public class ScriptableBoss3AttackStats : AbstractScriptableBossAttackStats {
    [Tooltip("The layer for the ground/collisions")]
    public LayerMask obstacleLayer;

    [Header("Claw")]

    [Tooltip("The minimum range beyond which the claw attack will involve a swoop")]
    public float minClawRange = 1.5f;
    [Tooltip("The targetting range of the claw attack")]
    public float clawRange = 8f;  
    [Tooltip("Damage dealt by the claw attack")]
    public int clawDamage = 2;
    [Tooltip("Cooldown for the claw attack")]
    public float clawCooldown = 5f;
    [Tooltip("Speed at which the boss swoops down during the claw attack")]
    public float swoopSpeed = 6f;
    [Tooltip("a Tolerance on y axis between player and boss")]
    public float yTolerance = 0.2f;
    [Tooltip("The minimum downward velocity of the boss during the swoop")]
    public float minFallSpeed = 1f;

    [Header("Beak")]   

    [Tooltip("The attack range of the beak attack -- doubles as the damage range of the claw attack")]
    public float beakRange = 2.0f;
    [Tooltip("The damage of the beak attack")]
    public int beakDamage = 1;
    [Tooltip("Cooldown of beak attack")]
    public float beakCooldown = 1.5f;


    [Header("Ink Bomb")]   
    [Tooltip("Enemy's bomb attack damage")]
    public int bombDamage = 2;

    [Tooltip("Enemy's bomb attack cooldown")]
    public float bombCooldown = 3;

    [Tooltip("Enemy's bomb attack max drop height")]
    public float maxBombHeight = 10;

    [Tooltip("Enemy's bomb attack min drop height")]
    public float minBombHeight = 1f;

    [Tooltip("Bomb attack flying speed")]
    public float bombFlySpeed = 10f;

    [Tooltip("Horizontal margin of error for bomb dropping")]
    public float bombHorizError = 0.5f;

    [Tooltip("Explosion radius of bomb attack")]
    public float bombExplosionRadius = 0.5f;

    [Tooltip("Explosion delay of bomb attack")]
    public float bombDuration = 5f;

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;


    [Header("Pursuit")]

    [Tooltip("Max height above the player")]
    public float maxAltitude = 5.0f;

    [Tooltip("The time the boss will reamin on the ground after landing -- counts for both the swoop and getting knocked out of the air by attacks")]
    public float groundTime = 3f;

    [Tooltip("The rate at which the boss will accelarate downward when not flying")]
    public float fallAcceleration = 5f;

    [Tooltip("The maximum fall speed for the boss")]
    public float maxFallSpeed = 20f;

    [Tooltip("The speed the boss moves while grounded")]
    public float walkSpeed = 3f;
}