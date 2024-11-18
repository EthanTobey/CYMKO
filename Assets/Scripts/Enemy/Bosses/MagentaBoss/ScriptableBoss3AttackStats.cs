using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "MagentaBoss/AttackStats")]
public class ScriptableBoss3AttackStats : AbstractScriptableBossAttackStats {
    [Tooltip("The layer for the ground/collisions")]
    public LayerMask obstacleLayer;

    [Header("Claw")]

    [Tooltip("The minimum range beyond which the claw attack will involve a swoop")]
    public float minClawRange = 1.5f;
    [Tooltip("The targetting range of the claw attack")]
    public float clawRange = 8f;  
    [Tooltip("Damage dealt by the claw attack")]
    public int clawDamage = 2;
    [Tooltip("Cooldown for the claw attack")]
    public float clawCooldown = 5f;
    [Tooltip("Speed at which the boss swoops down during the claw attack")]
    public float swoopSpeed = 10f;
    [Tooltip("a Tolerance on y axis between player and boss")]
    public float yTolerance = 0.2f;
    [Tooltip("The minimum downward velocity of the boss during the swoop")]
    public float minFallSpeed = 1f;
    [Tooltip("The speed at which boss re-ascends into the air after grounding")]
    public float ascendSpeed = 10f;

    [Header("Beak")]   

    [Tooltip("The attack range of the beak attack -- doubles as the damage range of the claw attack")]
    public float beakRange = 2.0f;
    [Tooltip("The damage of the beak attack")]
    public int beakDamage = 1;
    [Tooltip("Cooldown of beak attack")]
    public float beakCooldown = 1.5f;
    [Tooltip("Amount of time the boss stops to deliver beak attack")]
    public float beakStopTime = 1f;

    [Header("Bomb Drop Extra Stats")]
    
    [Tooltip("Enemy's bomb attack max drop height")]
    public float maxBombHeight = 10;

    [Tooltip("Enemy's bomb attack min drop height")]
    public float minBombHeight = 1f;
    [Tooltip("Horizontal margin of error for bomb dropping")]
    public float bombHorizError = 0.5f;


    [Header("Pursuit")]

    [Tooltip("Max height above the player")]
    public float maxAltitude = 5.0f;

    [Tooltip("The minimum time the boss will reamin on the ground after landing (based on randomization) -- counts for both the swoop and getting knocked out of the air by attacks")]
    public float minGroundTime = 2f;
    [Tooltip("The maximum time the boss will reamin on the ground after landing (based on randomization) -- counts for both the swoop and getting knocked out of the air by attacks")]
    public float maxGroundTime = 6f;

    [Tooltip("The speed the boss moves while grounded")]
    public float walkSpeed = 3f; 

    [Header("Other")]
    [Tooltip("How long the player needs to be on boss' back to trigger a charge")]
    public float backStandTimer = 1f;
}