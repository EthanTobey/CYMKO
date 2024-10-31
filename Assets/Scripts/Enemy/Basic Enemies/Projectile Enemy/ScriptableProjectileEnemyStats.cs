using UnityEngine;

[CreateAssetMenu(menuName = "BasicEnemy/ProjectileStats")]
public class ScriptableProjectileEnemyStats : ScriptableBasicEnemyStats {
    [Header("RANGE ATTACK ATTRIBUTES")]
    
    [Tooltip("Enemy's attack damage")]
    public int AttackDamage = 1;

    [Tooltip("Range within which the enemy can attack the player")]
    public float AttackRange = 20f;

    [Tooltip("Cooldown between attacks")]
    public float AttackCooldown = 2f;

    [Tooltip("Speed")]
    public float ProjectileSpeed = 7f;

    [Tooltip("The prefab for the enemy projectile bullet")]
    public GameObject ProjectilePrefab;
}