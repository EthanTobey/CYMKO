using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//NOTE - inheriting from BasicEnemy rn - should change this to be an abstract basic enemy class later
public class FlyingEnemyBehavior : MonoBehaviour  
{
    public ScriptableFlyingEnemyStats flyingStats;
    private float nextMeleeAttackTime = 0f;
    private float nextBombAttackTime = 0f;
    private GameObject player;
    private EnemyColor color;

    void Start()  {
        player = GameObject.FindWithTag("Player");
        color = GetComponent<EnemyColor>();
    }
    
    void Update()  {
        MeleeAttackPlayer();  //check if can melee attack
        BombAttackPlayer();   //check if can bomb attack
    }

    //do bomb attack - NOTE player must have "Player" tag
    private void BombAttackPlayer() {
        //check if player is in range && bomb attack not on cooldown
        if (PlayerInBombRange() && Time.time >= nextBombAttackTime) {
            GameObject bomb = Instantiate(flyingStats.bombPrefab, transform.position, Quaternion.identity);  //create a bomb
            FlyingBombController bombController = bomb.GetComponent<FlyingBombController>();  //get the bomb controller

            //run the Initialize method for the bomb
            if (bombController != null) {
                bombController.Initialize(flyingStats.bombFlySpeed, flyingStats.bombDamage, flyingStats.bombExplosionRadius, color.getColor(), flyingStats.bombDuration);
            }
            nextBombAttackTime = Time.time + flyingStats.bombCooldown;
            //set bomb attack on cooldown

        }
    }

    //helper to check if in bomb range
    private bool PlayerInBombRange() {
        bool abovePlayer = transform.position.y > player.transform.position.y + flyingStats.minBombHeight;
        float horizontalDistance = Vector2.Distance(new Vector2(transform.position.x, 0), 
                                                    new Vector2(player.transform.position.x, 0));
        float verticalDistance = Vector2.Distance(new Vector2(0, transform.position.y), 
                                                    new Vector2(0, player.transform.position.y));

        //if horizontally above player and in vertical range
        if (horizontalDistance <= flyingStats.bombHorizError && verticalDistance <= flyingStats.maxBombHeight && abovePlayer) {
            return true;
        }
        else {
            return false;
        }
    }


    //do melee attack on player if in range
    private void MeleeAttackPlayer()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        //check if can melee attack player
        if (PlayerInMeleeRange() && Time.time >= nextMeleeAttackTime) {
            if (playerHealth != null)
            {
                playerHealth.takeDamage(flyingStats.AttackDamage);
            }
            nextMeleeAttackTime = Time.time + flyingStats.AttackCooldown;
        }
    }
    
    //helper to check if in melee range
    private bool PlayerInMeleeRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= flyingStats.AttackRange;
    }
}
