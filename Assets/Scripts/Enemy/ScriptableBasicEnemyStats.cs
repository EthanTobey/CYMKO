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
}
