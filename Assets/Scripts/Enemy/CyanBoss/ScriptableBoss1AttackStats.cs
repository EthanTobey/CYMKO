using UnityEngine;

[CreateAssetMenu(menuName = "CyanBoss/AttackStats")]
public class ScriptableBoss1AttackStats : ScriptableObject{ //use for attack related stats (damage, range, etc.)

    [Header("DAMAGE")]
    [Tooltip("The damage of the bite, claw, and charge attacks respectively")]
    public int[] damage = {1,2,4};
    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask viewableLayer;

    [Header("Melee")]
    [Tooltip("The range of the bite attack")]
    public float biteRange = 1f;
    [Tooltip("The range of the claw swipe attack")]
    public float clawRange = 1.5f;
    [Tooltip("The delay (if any) of the claw swipe attack's damage")]
    public float clawDelay = 1.5f;
    [Tooltip("The velocity with which the player is pushed back by the claw attack")]
    public float pushBack = 10f; //this will be a velocity set to the player (effectively forcing a backwards dash on the player)
    [Tooltip("The time the player flies from the claw attack before regaining control")]
    public float flyTime = 0.1f;

    [Header("Charge")]
    [Tooltip("Charge Range")]
    public float chargeRange = 10f;
    [Tooltip("How long the attack lasts")]
    public float chargeAttackDuration = 0.5f;
    [Tooltip("Power of charge velocity")]
    public float chargingPower = 30f;
    [Tooltip("How long the charge takes to start moving")] //the puma has to "charge up" its charge
    public float chargeDelay = 5f;
    [Tooltip("The layer definition for walls to collide with in the charge attack")] //this needs to be different than the player layer
    public LayerMask wallLayer; //can also switch to a tag system if preferred

    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 1.5f;
}