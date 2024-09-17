using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyBehavior : MonoBehaviour
{

    public ScriptableBasicEnemyStats basicStats;
    private float nextAttackTime = 0f;
    private GameObject player;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    private bool PlayerInRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= basicStats.AttackRange;
    }

    private void AttackPlayer()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.takeDamage(basicStats.AttackDamage);
            Debug.Log("took damage! health: " + playerHealth);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerInRange() && Time.time >= nextAttackTime){
            AttackPlayer();
            nextAttackTime = Time.time + basicStats.AttackCooldown;
        }
    }
}
