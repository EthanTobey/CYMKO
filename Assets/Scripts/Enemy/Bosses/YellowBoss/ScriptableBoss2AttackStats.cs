using System;
using UnityEngine;

// use for attack related stats
[CreateAssetMenu(menuName = "YellowBoss/AttackStats")]
public class ScriptableBoss2AttackStats : AbstractScriptableBossAttackStats
{
  [Header("Bite")]
  [Tooltip("The attack range of the bite attack")]
  public float biteRange = 1;     //a bit longer than the player's default 
  [Tooltip("The damage of the bite attack")]
  public int biteDamage = 1;
  [Tooltip("Cooldown of bite attack")]
  public float biteCooldown = 1f;
  [Tooltip("Amount of time the boss stops to deliver bite attack")]
    public float biteStopTime = 1f;

  [Header("Tail Whip")]   
  [Tooltip("The attack range of the tail whip attack (back-facing)")]
  public float tailWhipRange = 3f; 

  [Tooltip("Damage of the tail whip attack")]
  public int tailWhipDamage = 2;

  [Tooltip("Delay before doing tail whip attack")]
  public float tailWhipDelay = 1f;

  [Tooltip("Knockback force applied to player")]
  public float knockbackForce = 15f;

  [Tooltip("Cooldown of tail whip attack")]
  public float tailWhipCooldown = 3f;

  [Tooltip("Time to react when player jumps over the boss")]
  public float turnReactionTime = 1f;
}