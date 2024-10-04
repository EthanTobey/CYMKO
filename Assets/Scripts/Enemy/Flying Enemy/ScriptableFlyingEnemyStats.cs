using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/BasicFlyingStats")]
public class ScriptableFlyingEnemyStats : ScriptableBasicEnemyStats
{
    //inherits stats of basic enemy for health, color, melee attack damage and range

    [Header("Flying ATTACK ATTRIBUTES")]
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

    [Header("PATROL AND CHASE SETTINGS")]
    [Tooltip("Speed at which the chaser moves during patrolling.")]
    public float patrolSpeed = 1;

    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    public float chaseSpeed = 5;

    [Tooltip("Minimum horizontal distance at which the chaser will stop chasing the entity.")]
    public float minHorizChaseDist = 0.5f;

    [Tooltip("Maximum horizontal distance at which the chaser will start chasing the entity.")]
    public float maxHorizChaseDist = 6;

    [Tooltip("Maximum vertical distance at which the chaser will start chasing the entity.")]
    public float maxVertChaseDist = 8;

    [Tooltip("Layer mask for detecting obstacles between the chaser and the target entity.")]
    public LayerMask obstacleLayer;

    

}