using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileEnemyBehavior : MonoBehaviour {
    public bool CanSeePlayer;
    public ScriptableProjectileEnemyStats projectileEnemyStats; 
    private float nextAttackTime = 0f; 
    private GameObject player;  
    private bool isFacingLeft = true;  
    [SerializeField] private GameObject projectilePrefab; 
    private EnemyColor enemyColor;

    void Start() {
        CanSeePlayer = false;
        player = GameObject.FindWithTag("Player");
        enemyColor = GetComponent<EnemyColor>();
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

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        EnemyProjectileController bulletController = projectile.GetComponent<EnemyProjectileController>();
        if (bulletController != null)
            bulletController.Initialize(direction, projectileEnemyStats.ProjectileSpeed, projectileEnemyStats.AttackDamage, enemyColor.getColor());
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
        if (PlayerInRange() && Time.time >= nextAttackTime && CanSeePlayer)
        {
            AttackPlayer();
            nextAttackTime = Time.time + projectileEnemyStats.AttackCooldown;
        }
    }
}



