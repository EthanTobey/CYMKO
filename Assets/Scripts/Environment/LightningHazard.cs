using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LightningStrike : MonoBehaviour
{
    public GameObject lightningIndicator; // indicator prefab
    public GameObject lightningEffect; // effect prefab
    public float strikeInterval = 5f; // Time between strikes
    public float strikeDelay = 2f; // Time after indicator before strike
    private GameObject player;

     void Start()
    {
        player = GameObject.FindWithTag("Player");
        InvokeRepeating(nameof(StrikeLightning), strikeInterval, strikeInterval); //calls strike lightning every 5 seconds
    }

    private void StrikeLightning()
    {
        Vector2 playerPosition = player.transform.position; // gets player position
        Vector2 strikePosition = GetRandomStrikePosition(playerPosition);

        ShowIndicator(strikePosition);
        Invoke(nameof(PerformStrike), strikeDelay);
    }

    private Vector2 GetRandomStrikePosition(Vector2 playerPosition)
    {
        float radius = 3f; 
        Vector2 randomOffset = Random.insideUnitCircle * radius;
        return playerPosition + randomOffset;
    }

    private void ShowIndicator(Vector2 position) //method to indicate position of the lightning strike
    {
        GameObject indicator = Instantiate(lightningIndicator, position, Quaternion.identity);
        Destroy(indicator, strikeDelay + 1f); 
    }

    private void PerformStrike()
    {
        
        Vector2 playerPosition = player.transform.position;
        GameObject strike = Instantiate(lightningEffect, playerPosition, Quaternion.identity);
        Destroy(strike, 1f);  
        Debug.Log("Lightning has struck");
    }


}


