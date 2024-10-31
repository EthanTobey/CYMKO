using UnityEngine;

[CreateAssetMenu(menuName = "BasicEnemy/MeleeStats")]
public class ScriptableMeleeEnemyStats : ScriptableBasicEnemyStats {

    [Header("MELEE ATTACK ATTRIBUTES")]

    [Tooltip("Enemy's melee attack damage")]
    public int AttackDamage = 1;
    [Tooltip("Range within which the enemy can attack the player")]
    public float AttackRange = 1f;
    [Tooltip("Cooldown between melee attacks")]
    public float AttackCooldown = 2f;

}
