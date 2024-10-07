using UnityEditor.EditorTools;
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
    public float biteRange = 1.5f;     //a bit longer than the player's default 
    [Tooltip("The damage of the bite attack")]
    public int biteDamage = 1;
    [Tooltip("Cooldown of bite attack")]
    public float biteCooldown = 1f;

   // [Header("Tail Whip")]    fill in tail whip stats here

  //  [Header("Ink Spit")]     fill in ink spit stats here
}