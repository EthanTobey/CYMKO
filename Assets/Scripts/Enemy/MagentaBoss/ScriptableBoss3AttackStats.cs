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

    [Header("Beak")]   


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

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;

    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f;
}