using UnityEngine;

[CreateAssetMenu(menuName = "CyanBoss/AttackStats")]
public class ScriptableBoss1AttackStats : AbstractScriptableBossAttackStats{ //use for attack related stats (damage, range, etc.)
    [Header("Melee")]
    [Tooltip("The range of the bite attack")]
    public float biteRange = 1f; //also used as the cutoff distance for where the boss will actively pursue the player
    [Tooltip("The cooldown for the bite attack to be usable again")]
    public float biteCooldown = 1f;
    [Tooltip("Amount of time the boss stops to deliver bite attack")]
    public float biteStopTime = 1f;
    
    [Tooltip("The damage of the bite attack")]
    public int biteDamage = 1;
    [Tooltip("The range of the slam attack")]
    public float slamRange = 2.5f;
    [Tooltip("The time it takes to animate the slam attack (and deal damage)")]
    public float slamDelay = 1f;
    [Tooltip("The damage of the slam attack")]
    public int slamDamage = 1;
    [Tooltip("The velocity with which the player is pushed back by the claw attack")]
    public float pushBack = 15f; //this will be a velocity set to the player (effectively forcing a backwards dash on the player)
    [Tooltip("The cooldown for the slam attack to be usable again")]
    public float slamCooldown = 4f;

    [Header("Other")]
    [Tooltip("How long the player needs to be on boss' back to trigger a charge")]
    public float backStandTimer = 1f;

    
    
}