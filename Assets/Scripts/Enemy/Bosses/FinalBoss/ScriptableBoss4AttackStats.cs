using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "FinalBoss/AttackStats")]
public class ScriptableBoss4AttackStats : ScriptableObject {
    [Header("GENERAL")]
    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask viewableLayer;


    [Header("Slash")] //can rename to punch or whatever if needed

    [Tooltip("The attack range of the slash attack")]
    public float slashRange = 1;
    [Tooltip("The damage of the slash attack")]
    public int slashDamage = 1;
    [Tooltip("Cooldown of slash attack")]
    public float slashCooldown = 1f;


    [Header("Spit Projectile")]

    [Tooltip("Prefab for the spit projectile")]
    public GameObject spitProjectilePrefab;
    [Tooltip("Prefab for the spit puddle")]
    public GameObject spitPuddlePrefab;
    [Tooltip("Speed for the spit projectile")]
    public float spitSpeed = 9;
    [Tooltip("Gravity level applied to spit projectile")]
    public float spitGravityScale = 1f;
    [Tooltip("Min attack range for spit attack")]
    public float minSpitRange = 3.5f; //may not use for final boss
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
    [Tooltip("Spit puddle splash radius")]
    public float spitSplashRadius = 1.5f;
    [Tooltip("Cooldown of spit attack")]
    public float spitCooldown = 4f;
    [Tooltip("How long the boss stands still while spitting")]
    public float spitStopMoveDuration = 1f;


    [Header("Bomb Projectile")]

    [Tooltip("The prefab to make the bomb from")]
    public GameObject bombPrefab;
    [Tooltip("Speed for the bomb projectile")]
    public float bombSpeed = 6;
    [Tooltip("Gravity level applied to bomb projectile")]
    public float bombGravityScale = 0.75f;
    [Tooltip("Min attack range for bomb attack")]
    public float minBombRange = 3.5f;
    [Tooltip("Max attack range for bomb attack")]
    public float maxBombRange = 20f;
    [Tooltip("Enemy's bomb attack damage")]
    public int bombDamage = 2;
    [Tooltip("Explosion radius of bomb attack")]
    public float bombExplosionRadius = 0.5f;
    [Tooltip("Enemy's bomb attack cooldown")]
    public float bombCooldown = 5;


    [Header("Charge")]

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
    [Tooltip("The cooldown for the charge attack to be useable again")]
    public float chargeCooldown = 8f;

    [Header("Summon Minions")]

    [Tooltip("Prefab to summon")]
    public GameObject minionPrefab;
    [Tooltip("Number to summon")]
    public int minionCount = 4;
    [Tooltip("Cooldown time for summoning")]
    public float summonCooldown = 15f;

    [Header("Projectile Rain")]
    [Tooltip("Prefab for projectile")]
    public GameObject rainPrefab;
    [Tooltip("Number to spawn")]
    public int rainCount = 20;
    [Tooltip("Cooldown time for rain")]
    public float rainCooldown = 20f;


    [Header("Pursuit")]

    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f; //right now I hadn't thought about pursuit for final boss, it might not need to move?


    [Header("Color Switching")]

    [Tooltip("The initial cooldown for the first color switch")]
    public float initialColorCooldown = 10f;
    [Tooltip("The minimum time between color switch calls")]
    public float minColorCooldown = 5f;
    [Tooltip("The range of times between color switch calls")]
    public float colorCooldownRange = 10f; //max color cooldown is thus minColorCooldown + colorCooldownRange
}