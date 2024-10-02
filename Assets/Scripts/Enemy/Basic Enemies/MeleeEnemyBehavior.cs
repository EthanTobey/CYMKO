using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemyBehavior : MonoBehaviour
{

    public ScriptableBasicEnemyStats meleeStats;
    private float nextAttackTime = 0f;
    private GameObject player;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
       MeleeAttackPlayer();
    }

    private bool PlayerInMeleeRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= meleeStats.AttackRange;
    }

    //do melee attack on player if in range
    private void MeleeAttackPlayer()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        //check if can melee attack player
        if (PlayerInMeleeRange() && Time.time >= nextAttackTime) {
            if (playerHealth != null)
            {
                playerHealth.takeDamage(meleeStats.AttackDamage);
            }
            nextAttackTime = Time.time + meleeStats.AttackCooldown;
        }
    }
}
