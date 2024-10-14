using UnityEngine;

[CreateAssetMenu(menuName = "CyanBoss/AttackStats")]
public class ScriptableBoss1AttackStats : ScriptableObject{ //use for attack related stats (damage, range, etc.)

    [Header("DAMAGE")]
    [Tooltip("The damage of the bite, slam, and charge attacks respectively")]
    public int[] damage = {1,1,2};
    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask viewableLayer;

    [Header("Melee")]
    [Tooltip("The range of the bite attack")]
    public float biteRange = 1f; //also used as the cutoff distance for where the boss will actively pursue the player
    [Tooltip("The cooldown for the bite attack to be usable again")]
    public float biteCooldown = 1f;
    [Tooltip("The range of the slam attack")]
    public float slamRange = 2.5f;
    [Tooltip("The time it takes to animate the slam attack (and deal damage)")]
    public float slamDelay = 1f;
    [Tooltip("The velocity with which the player is pushed back by the claw attack")]
    public float pushBack = 15f; //this will be a velocity set to the player (effectively forcing a backwards dash on the player)
    [Tooltip("The time the player flies from the claw attack before regaining control")]
    public float flyTime = 0.5f;
    [Tooltip("The cooldown for the slam attack to be usable again")]
    public float slamCooldown = 4f;

    [Header("Charge")]
    [Tooltip("Charge Attack Color")]
    public ColorStates chargeColor = ColorStates.cyan;
    [Tooltip("Charge Range")]
    public float chargeRange = 10f;
    [Tooltip("How long the attack lasts")]
    public float chargeAttackDuration = 1f;
    [Tooltip("Power of charge velocity")]
    public float chargingPower = 35f;
    [Tooltip("How long the charge takes to start moving")] //the puma has to "charge up" its charge
    public float chargeDelay = 1f;
    [Tooltip("How long the boss is stunned after completing the charge")]
    public float stunDuration = 1.5f;
    [Tooltip("The cooldown for the charge attack to be useable again")]
    public float chargeCooldown = 8f;

    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f;
}