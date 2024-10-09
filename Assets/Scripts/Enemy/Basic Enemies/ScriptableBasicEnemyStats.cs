using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/BasicStats")]
public class ScriptableBasicEnemyStats : ScriptableObject
{
    [Header("MELEE ATTACK ATTRIBUTES")]
    
    [Tooltip("Enemy's melee attack damage")]
    public int AttackDamage = 1;

    [Tooltip("Range within which the enemy can attack the player")]
    public float AttackRange = 1f;

    [Tooltip("Cooldown between melee attacks")]
    public float AttackCooldown = 2f;

    [Header("ENEMY HEALTH/COLOR STATE")]
    [Tooltip("This is the color type for the enemy.")]
    public int EnemyColor;

    
    [Header("PATROL AND CHASE SETTINGS")]

    [Tooltip("Speed at which the chaser moves during patrolling.")]
    public float patrolSpeed = 1;
    
    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    public float chaseSpeed = 5;

    [Tooltip("Minimum distance at which the chaser will stop chasing the entity.")]
    public float minimumChaseDistance = 0.5f;

    [Tooltip("Maximum distance at which the chaser will start chasing the entity.")]
    public float maximumChaseDistance = 6;

    [Tooltip("Maximum height difference between entity and chaser that will cause the chaser to start patrolling.")]
    public float maximumHeightDifference = 1;

    [Tooltip("Layer mask for detecting obstacles between the chaser and the target entity.")]
    public LayerMask obstacleLayer;


    [Header("PHYSICS SETTINGS")]

    [Tooltip("The rate at which the enemy accelerates downward in the air (in game units/s^2)")]
    public float fallAcceleration = 5;

    [Tooltip("The max fall speed the enemy can reach")]
    public float maxFallSpeed = 20;
}
