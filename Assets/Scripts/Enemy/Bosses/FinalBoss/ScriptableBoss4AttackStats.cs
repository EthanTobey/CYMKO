using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "FinalBoss/AttackStats")]
public class ScriptableBoss4AttackStats : AbstractScriptableBossAttackStats {
    [Tooltip("The layer for the ground/collisions")]
    public LayerMask obstacleLayer;
    
    [Header("Slash")] //can rename to punch or whatever if needed

    [Tooltip("The attack range of the slash attack")]
    public float slashRange = 1;
    [Tooltip("The damage of the slash attack")]
    public int slashDamage = 1;
    [Tooltip("Cooldown of slash attack")]
    public float slashCooldown = 1f;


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


    [Header("Summon Minions")]

    [Tooltip("Prefabs to summon")]
    public GameObject[] minionPrefabs;
    [Tooltip("Number to summon")]
    public int minionCount = 3;
    [Tooltip("Cooldown time for summoning")]
    public float summonCooldown = 15f;


    [Header("Projectile Rain")]

    [Tooltip("Prefab for projectile")]
    public GameObject rainPrefab;
    [Tooltip("Number to spawn")]
    public int rainCount = 20;
    [Tooltip("Cooldown time for rain")]
    public float rainCooldown = 20f;
    [Tooltip("The conical spread in degrees for the rain to be fired")]
    public float rainSpread = 40f;
    [Tooltip("Speed the rain projectiles fly at")]
    public float rainSpeed = 8f;
    [Tooltip("Damage the rain projectiles deal")]
    public int rainDamage = 1;
    [Tooltip("The speed the boss rises into the air to perform the attack")]
    public float levitateSpeed = 2f;
    [Tooltip("How much higher the boss should rise up before shooting the rain attack")]
    public float levitateHeight = 2f;
    [Tooltip("How long the boss should hover in place during rain attack")]
    public float hoverTime = 1f;
    

    [Header("CYM Skybeam")]

    [Tooltip("cooldown time for skybeam")]
    public float skyBeamCooldown = 10f;    
    [Tooltip("minimum range ot initiate sky beam")]
    public float minSkyBeamRange = 0f;    
    [Tooltip("maximum range to initiate skybeam")]
    public float maxSkyBeamRange = 20f;    
    [Tooltip("thickness of the sky beam")]
    public float skyBeamWidth = 4f;
    [Tooltip("speed at which the boss flies through the air while attacking")]
    public float flightSpeed = 10f;    
    [Tooltip("speed at which the boss flies through the air while attacking")]
    public float skyBeamDuration = 3f;    
    [Tooltip("damage from sky beam")]
    public int skyBeamDamage = 1;


    [Header("Color Switching")]

    [Tooltip("The initial cooldown for the first color switch")]
    public float initialColorCooldown = 10f;
    [Tooltip("The minimum time between color switch calls")]
    public float minColorCooldown = 5f;
    [Tooltip("The range of times between color switch calls")]
    public float colorCooldownRange = 10f; //max color cooldown is thus minColorCooldown + colorCooldownRange

    [Header("Pursuit")]

    [Tooltip("cooldown for the first takeoff")]
    public float initialTakeoffCooldown = 10f;
    [Tooltip("The minimum time between takeoffs")]
    public float minTakeoffCooldown = 15f;
    [Tooltip("The maximum time between takeoffs")]
    public float maxTakeoffCooldown = 45f;
    [Tooltip("Max height above the player")]
    public float maxAltitude = 6.0f;
    [Tooltip("The amount of time the boss will remain in the sky for")]
    public float flightTime = 12f;
    [Tooltip("Chance following takeoff cooldown that the boss takes off again")]
    public float takeoffChance = 0.1f;
}