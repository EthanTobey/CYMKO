using UnityEngine;


[CreateAssetMenu(menuName = "Player/PlayerAttackStats")]
public class ScriptablePlayerAttackStats : ScriptableObject
{
    [Header("DAMAGE")]
    //should change this later this damage system is messy
    [Tooltip("The damage of attacks for different colors")]
    public int[] damage = {1, 1, 1, 1};  //4 b/c index 0 unaccounted for in this system :/
    [Tooltip("The layer definition for enemies (the Enemies layer)")]
    public LayerMask enemiesLayer;

    [Header("MELEE")]
    [Tooltip("The range of the melee attack")]
    public float meleeRange = 1f;
    [Tooltip("The knockback power (speed) of melee attack")]
    public float knockbackVel = 5f;
    [Tooltip("The time the enemy flies backward for when being knocked back")]
    public float knockbackTime = 0.2f;

    [Header("DASH")]
    [Tooltip("Power of dash velocity")]
    public float dashingPower = 24f;
    [Tooltip("How long the dash lasts")]
    public float dashingTime = 0.2f;
    [Tooltip("How long before player can dash again")]
    public float dashingCooldown = 1f;
    [Tooltip("Amount of ink/stamina used per dash")]
    public int dashInk = 2;

    [Header("RANGED")]
    [Tooltip("the bullet flying speed")]
    public float projectileSpeed = 14f;
    [Tooltip("the prefab to make the projectile from")]
    public GameObject projectilePrefab;
    [Tooltip("Amount of ink/stamina used per projectile")]
    public int projectileInk = 1;
    [Tooltip("How long before player can shoot again")]
    public float shootCooldown = 0.5f;

    [Header("AOE")]
    [Tooltip("The radius of the AOE attack")]
    public float aoeRadius = 2f;
    [Tooltip("Amount of ink/stamina used per AOE attack")]
    public int AOEInk = 4;
}