using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "MagentaBoss/AttackStats")]
public class ScriptableBoss3AttackStats : ScriptableObject
{
    [Header("GENERAL")]
    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask viewableLayer;


    [Header("Claw")]

    [Tooltip("The attack range of the claw attack")]
    public float clawRange = 1.5f;  
    [Tooltip("Damage dealt by the claw attack")]
    public int clawDamage = 10;
    [Tooltip("Cooldown for the claw attack")]
    public float clawCooldown = 2.0f;
    [Tooltip("Speed at which the boss swoops down during the claw attack")]
    public float swoopSpeed = 8f;
    [Tooltip("a Tolerance on y axis between player and boss")]
    public float yTolerance = 0.2f;

    [Header("Beak")]   

    [Tooltip("The attack range of the beak attack")]
    public float beakRange = 2.0f;
    [Tooltip("The damage of the beak attack")]
    public int beakDamage = 1;
    [Tooltip("Cooldown of beak attack")]
    public float beakCooldown = 1.5f;


    [Header("Ink Bomb")]   
    [Tooltip("Enemy's bomb attack damage")]
    public int bombDamage = 2;

    [Tooltip("Enemy's bomb attack cooldown")]
    public float bombCooldown = 5;

    [Tooltip("Enemy's bomb attack max drop height")]
    public float maxBombHeight = 4;

    [Tooltip("Enemy's bomb attack min drop height")]
    public float minBombHeight = 1f;

    [Tooltip("Bomb attack flying speed")]
    public float bombFlySpeed = 10f;

    [Tooltip("Horizontal margin of error for bomb dropping")]
    public float bombHorizError = 0.5f;

    [Tooltip("Explosion radius of bomb attack")]
    public float bombExplosionRadius = 0.5f;

    [Tooltip("Explosion radius of bomb attack")]
    public float bombDuration = 10f;

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;

    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f;
}