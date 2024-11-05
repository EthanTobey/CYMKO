using UnityEngine;

[CreateAssetMenu(menuName = "BasicEnemy/FlyingStats")]
public class ScriptableFlyingEnemyStats : ScriptableMeleeEnemyStats { //inherits stats of melee enemy for health, color, melee attack damage and range


    [Header("FLYING ATTACK ATTRIBUTES")]
    [Tooltip("Enemy's bomb attack damage")]
    public int bombDamage = 2;

    [Tooltip("Enemy's bomb attack cooldown")]
    public float bombCooldown = 2;

    [Tooltip("Enemy's bomb attack max drop height")]
    public float maxBombHeight = 4;

    [Tooltip("The minimum height above the player the enemy tries to maintain")]
    public float targetBombHeight = 2;

    [Tooltip("Enemy's bomb attack min drop height")]
    public float minBombHeight = 1;

    [Tooltip("Bomb attack flying speed")]
    public float bombFlySpeed = 6;

    [Tooltip("Horizontal margin of error for bomb dropping")]
    public float bombHorizError = 1;

    [Tooltip("Explosion radius of bomb attack")]
    public float bombExplosionRadius = 1;

     [Tooltip("Explosion delay of bomb attack")]
    public float bombDuration = 0;

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;

    [Header("PATROL AND CHASE SETTINGS")]

    [Tooltip("Minimum horizontal distance at which the chaser will stop chasing the entity.")]
    public float minHorizChaseDist = 0.5f;

    [Tooltip("Maximum horizontal distance at which the chaser will start chasing the entity.")]
    public float maxHorizChaseDist = 6;

    [Tooltip("Maximum vertical distance at which the chaser will start chasing the entity.")]
    public float maxVertChaseDist = 8;

}