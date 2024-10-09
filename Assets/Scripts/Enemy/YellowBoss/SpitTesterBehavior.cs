using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpitTesterBehavior : MonoBehaviour
{
    public ScriptableProjectileEnemyStats projectileEnemyStats; 
    public ScriptableBoss2AttackStats boss2AttackStats;
    private float nextAttackTime = 0f; 
    private GameObject player;  
    private bool isFacingLeft = true; 

    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    private bool PlayerInRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= projectileEnemyStats.AttackRange;
    }

    private void AttackPlayer()
    {
        Vector3 playerPosition = player.transform.position;

        FacePlayer(playerPosition);

        Vector2 direction = (playerPosition - transform.position).normalized;
        Vector2 velocity = direction * boss2AttackStats.spitSpeed;

        GameObject inkSpit = Instantiate(boss2AttackStats.spitProjectilePrefab, transform.position, Quaternion.identity);

        SpitProjectileController spitController = inkSpit.GetComponent<SpitProjectileController>();
        if (spitController != null)
        {
            spitController.Initialize(velocity, boss2AttackStats);
        }       
    }


    private void FacePlayer(Vector3 playerPosition)
    {
        if ((playerPosition.x > transform.position.x && isFacingLeft) || 
            (playerPosition.x < transform.position.x && !isFacingLeft))
        {
            isFacingLeft = !isFacingLeft;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1;  
            transform.localScale = localScale;
        }
    }

    void Update()
    {
        if (PlayerInRange() && Time.time >= nextAttackTime)
        {
            AttackPlayer();
            nextAttackTime = Time.time + projectileEnemyStats.AttackCooldown;
        }
    }
}



