using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "MagentaBoss/AttackStats")]
public class ScriptableBoss3AttackStats : ScriptableObject
{
    [Header("GENERAL")]
    [Tooltip("The layer definition for players (the Player layer)")]
    public LayerMask viewableLayer;


    [Header("Claw")]
    [Tooltip("The attack range of the claw attack")]
    public float clawRange = 1.5f;  

    [Header("Beak")]   


    [Header("Ink Bomb")]   


    [Header("Pursuit")]
    [Tooltip("This is the base movement speed of the boss")]
    public float pursuitSpeed = 5f;
}