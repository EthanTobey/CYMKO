using System;
using System.Collections;
using UnityEngine;

using static Boss1AI.Boss1Node;

public class BackDamager : MonoBehaviour
{
    public int backDamage = 1;
    public float damageTimerInterval = 1;
    private bool playerInDamager = false; //check if player is in trigger area
    private float damagerTimer = 0; 

    private PlayerHealth playerHealth;  //playerHealth object - assigned on enter

    void Start() {
        damagerTimer = damageTimerInterval;  //start ready to deal damage
    }

    private void Update()
    {
        //only run damager timer if player on boss' back
        if (playerInDamager)
        {
            damagerTimer += Time.deltaTime;

            //check if we can damage again
            if (damagerTimer >= damageTimerInterval)
            {               
                damagerTimer = 0f;  // Reset the timer
                
                playerHealth.takeDamage(backDamage);
                Debug.Log("Damaging player at time: " + Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponent<PlayerHealth>();

            ///only trigger damage loop if playerhealth component is valid
            if (playerHealth != null) {
                playerInDamager = true; // Start counting time
                //damagerTimer = damageTimerInterval; // set timer ready to do damage when player enters
            }
            
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = null;  //reset playerHealth object
            playerInDamager = false; // Stop counting time
            //damagerTimer = 0; // Reset timer to be ready to damage when player exits
        }
    }


    // void OnTriggerEnter2D(Collider2D other) {
    //     if (other.tag == "Player") {
    //         PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
    //         if (playerHealth != null && !damagedPlayer) {
    //             playerHealth.takeDamage(backDamage);
    //             damagedPlayer = true;
    //             Debug.Log("Player stepped on back!");
    //         }
    //     }
    // }
}