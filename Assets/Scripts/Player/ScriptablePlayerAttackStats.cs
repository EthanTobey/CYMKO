using UnityEngine;


[CreateAssetMenu]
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

    [Header("DASH")]
    [Tooltip("Power of dash velocity")]
    public float dashingPower = 24f;
    [Tooltip("How long the dash lasts")]
    public float dashingTime = 0.2f;
    [Tooltip("How long before player can dash again")]
    public float dashingCooldown = 1f;

    [Header("AOE")]
    [Tooltip("The radius of the AOE attack")]
    public float aoeRadius = 2f;

    [Header("RANGED")]
    [Tooltip("the bullet flying speed")]
    public float projectileSpeed = 5f;
    public GameObject projectilePrefab;
}