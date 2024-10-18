using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "YellowBoss/AttackStats")]
public class ScriptableBoss2AttackStats : ScriptableObject
{
  [Header("GENERAL")]

  [Tooltip("The layer definition for players (the Player layer)")]
  public LayerMask viewableLayer;


  [Header("Bite")]
  [Tooltip("The attack range of the bite attack")]
  public float biteRange = 1;     //a bit longer than the player's default 
  [Tooltip("The damage of the bite attack")]
  public int biteDamage = 1;
  [Tooltip("Cooldown of bite attack")]
  public float biteCooldown = 1f;

  [Header("Tail Whip")]   
  [Tooltip("The attack range of the tail whip attack (back-facing)")]
  public float tailWhipRange = 2f; 

  [Tooltip("Damage of the tail whip attack")]
  public int tailWhipDamage = 2;

  [Tooltip("Knockback force applied to player")]
  public float knockbackForce = 5f;

  [Tooltip("Cooldown of tail whip attack")]
  public float tailWhipCooldown = 3f;


  [Header("Ink Spit")]   

  [Tooltip("Prefab for the spit projectile")]
  public GameObject spitProjectilePrefab;

  [Tooltip("Prefab for the spit projectile")]
  public GameObject spitPuddlePrefab;

  [Tooltip("Prefab for the spit projectile")]
  public float spitSpeed = 9;

   [Tooltip("Gravity level applied to spit projectile")]
   public float spitGravityScale = 1f;

  [Tooltip("Min attack range for spit attack")]
  public float minSpitRange = 3.5f;

  [Tooltip("Max attack range for spit attack")]
  public float maxSpitRange = 20f;

  [Tooltip("Impact damage of spit attack")]
  public int spitImpactDamage = 3;

  [Tooltip("Impact damage of spit attack")]
  public int spitTickDamage = 1;  //idea is to do 1 dps persistent for a few seconds

  [Tooltip("Spit puddle duration")]
  public float spitDuration = 3f;

  [Tooltip("Spit time per tick")]
  public int spitTimePerTick = 1;   //NOTE must be int rn b/c playerhealth is ints

  // [Tooltip("Spit puddle splash radius")]
  // public float spitSplashRadius = 1.5f;

  [Tooltip("Cooldown of spit attack")]
  public float spitCooldown = 4f;
  [Tooltip("How long the boss stands still while spitting")]
  public float spitStopMoveDuration = 1f;


  [Header("Charge")]

  [Tooltip("Charge Attack Color")]
  public ColorStates chargeColor = ColorStates.cyan;

  [Tooltip("Charge Attack Damage")]
  public int chargeDamage = 2;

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