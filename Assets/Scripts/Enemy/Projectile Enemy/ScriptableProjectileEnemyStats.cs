using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/ProjectileStats")]
public class ScriptableProjectileEnemyStats : ScriptableObject
{
    [Header("MELEE ATTACK ATTRIBUTES")]
    
    [Tooltip("Enemy's attack damage")]
    public int AttackDamage = 1;

    [Tooltip("Range within which the enemy can attack the player")]
    public float AttackRange = 100f;

    [Tooltip("Cooldown between attacks")]
    public float AttackCooldown = 2f;

    [Tooltip("Speed")]
    public float ProjectileSpeed = 7f;

    [Header("ENEMY HEALTH/COLOR STATE")]
    [Tooltip("This is the color type for the enemy.")]
    public int EnemyColor;
}