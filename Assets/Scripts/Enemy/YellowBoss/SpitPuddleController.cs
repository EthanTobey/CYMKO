using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpitPuddleController : MonoBehaviour
{
    private ScriptableBoss2AttackStats AttackStats;

    private Boolean playerInPuddle = false;   //whether the player is currently in puddle

    //initialize the spit puddle with inputs
    public void Initialize(ScriptableBoss2AttackStats _stats) {
        this.AttackStats = _stats;
    }

    //check if player is stepping in puddle
    private void OnTriggerEnter2D(Collider2D enteringObject) {
        //check if is the player is the collision object
        if (enteringObject.CompareTag("Player")) {
            PlayerHealth playerHealth = enteringObject.GetComponent<PlayerHealth>();
            if (playerHealth != null) {
                playerInPuddle = true; //player is currently in the puddle
                StartCoroutine(DealPuddleDamage(playerHealth));
            }
        }
    }

    //check if player is leaving puddle
    private void OnTriggerExit2D(Collider2D exitingObject) {
        //check if player is the leaving object
        if (exitingObject.CompareTag("Player")) {
            playerInPuddle = false;
        }
    }

    //coroutine to deal DOT to player while in puddle
    private IEnumerator DealPuddleDamage(PlayerHealth playerHealth) {
        //deal damage as long as player is still in puddle
        while (playerInPuddle) {
            playerHealth.takeDamage(AttackStats.spitTickDamage);
            yield return new WaitForSeconds(AttackStats.spitTimePerTick);  //wait tick time before dealing damage again
        }
    }
}