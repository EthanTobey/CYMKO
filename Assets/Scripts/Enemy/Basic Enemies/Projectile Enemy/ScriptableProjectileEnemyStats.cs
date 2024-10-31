using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/ProjectileStats")]
public class ScriptableProjectileEnemyStats : ScriptableObject
{
    [Header("RANGE ATTACK ATTRIBUTES")]
    
    [Tooltip("Enemy's attack damage")]
    public int AttackDamage = 1;

    [Tooltip("Range within which the enemy can attack the player")]
    public float AttackRange = 20f;

    [Tooltip("Cooldown between attacks")]
    public float AttackCooldown = 2f;

    [Tooltip("Speed")]
    public float ProjectileSpeed = 7f;

    [Header("ENEMY HEALTH/COLOR STATE")]
    [Tooltip("This is the color type for the enemy.")]
    public int EnemyColor;

    [Header("PATROL AND CHASE SETTINGS")]
    [Tooltip("Speed at which the chaser moves during patrolling.")]
    public float patrolSpeed = 1;

    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    public float chaseSpeed = 1.5f;

    [Tooltip("Minimum distance at which the chaser will stop chasing the entity.")]
    public float minimumChaseDistance = 1;

    [Tooltip("Maximum distance at which the chaser will start chasing the entity.")]
    public float maximumChaseDistance = 10;

    [Tooltip("Maximum height difference between entity and chaser that will cause the chaser to start patrolling.")]
    public float maximumHeightDifference = 1;

    [Tooltip("Layer mask for detecting obstacles between the chaser and the target entity.")]
    public LayerMask obstacleLayer;


    [Header("PHYSICS SETTINGS")]

    [Tooltip("The rate at which the enemy accelerates downward in the air (in game units/s^2)")]
    public float fallAcceleration = 5;

    [Tooltip("The max fall speed the enemy can reach")]
    public float maxFallSpeed = 20;
    
    [Tooltip("Layer mask for detecting the ground below the enemy.")]
    public LayerMask groundLayer;
}