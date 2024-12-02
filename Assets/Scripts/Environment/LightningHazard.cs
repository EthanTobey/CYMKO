using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class LightningStrike : MonoBehaviour
{

    [Header("Prefabs")]
    public GameObject lightningIndicator; // indicator prefab
    public GameObject lightningEffect; // effect prefab


    [Header("Timing Settings")]
    public float strikeInterval = 5f; // Time between strikes
    public float warningDuration = 2f; // Time after indicator before strike

    [Header("Strike Settings")]
    public float strikeRadius = 3f;
    public int strikeDamage = 2; 
    public float strikeEffectDuration = 7/12f;

    [SerializeField] private AudioClip _strikesound;
    [SerializeField] private AudioClip _warningSFX;


   
    
    private GameObject player;
    private PlayerHealth playerHealth;
    private Vector2 targetStrikePosition;
    public bool isStrikeQueued = false;


     void Start()
    {

        player = GameObject.FindWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();

        if(lightningIndicator == null || lightningEffect == null)
        {
            Debug.LogError("Could not instantiate lightningIndicator or lightningEffect prefabs");
            return;
        }

        if(player == null)
        {
            Debug.LogError("Could not instantiate Player prefab");
            return;
        }

        InvokeRepeating(nameof(InitiateStrike), strikeInterval, strikeInterval);



    }

    //requires a timing system, player location system, way to show where the lightning will strike, and actually striking lightning

    private void ShowStrikeIndicator(Vector2 strikePosition) //function to show where lightning strike will happen
    {

        GameObject indicator = Instantiate(lightningIndicator, strikePosition, Quaternion.identity);
        SFXManager.instance.playSoundFXClip(_warningSFX, transform.position, 0.6f);

        Destroy(indicator, warningDuration);

    }


    private void DealDamage()
    {

        playerHealth.takeDamage(strikeDamage);

    }


    private void PerformStrike()
    {
        /*Creates lightning strike
         * Checks for hitting player
         * applies damages
         * called after a delay from initiate strike
         */

        GameObject lightningStrike = Instantiate(lightningEffect, targetStrikePosition, Quaternion.identity);
        SFXManager.instance.playSoundFXClip(_strikesound, transform.position, 0.6f);
        Destroy(lightningStrike, strikeEffectDuration);

        //check if player is within strike radius

        float distanceFromStrike = Vector2.Distance(targetStrikePosition, player.transform.position);
        float damageRadius = 1f;

        if(distanceFromStrike <= damageRadius)
        {
            DealDamage();

        }

        isStrikeQueued = false;



    }

    private void InitiateStrike()
    {
        /*Method that initializes the lightning strike 
         * chooses where the strike will happen, 
         * shows warning indicator, and schedules the actual strike
         */

        if(isStrikeQueued is false) //if false, queue up a strike
        {
            Vector2 playerPosition = player.transform.position;

            targetStrikePosition = GetRandomStrikePosition(playerPosition);

            ShowStrikeIndicator(targetStrikePosition);

            isStrikeQueued = true;

            Invoke(nameof(PerformStrike), warningDuration);

        }

    }


    private Vector2 GetRandomStrikePosition(Vector2 playerPosition)
    {
        //takes an offset and adds it to player location, returns the sum 
        //so that lightning will always strike somewhere near the player 
        //with a a 1f offset

        Vector2 offset = UnityEngine.Random.insideUnitCircle;


        return playerPosition + offset;

    }





     


}


