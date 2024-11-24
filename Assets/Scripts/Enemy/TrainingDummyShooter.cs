using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummyShooter : MonoBehaviour {

    [SerializeField] private ScriptableProjectileEnemyStats _projectileEnemyStats; 
    private float _nextAttackTime = 0f; 
    private GameObject _player;  
    private AbstractColorState _dummyColor;
    [SerializeField] private bool _canOnlyShootHorizontal;

    private void Start() {
        _player = GameObject.FindWithTag("Player");
        _dummyColor = GetComponent<AbstractColorState>();
    }

    private void AttackPlayer() {

        Vector3 playerPosition = _player.transform.position;

        Vector2 direction = (playerPosition - transform.position).normalized;
        if (_canOnlyShootHorizontal)
            direction = (direction.x * Vector2.right).normalized;

        GameObject projectile = Instantiate(_projectileEnemyStats.ProjectilePrefab, transform.position, Quaternion.identity);

        EnemyProjectileController bulletController = projectile.GetComponent<EnemyProjectileController>();
        if (bulletController != null)
            bulletController.Initialize(direction, _projectileEnemyStats.ProjectileSpeed, _projectileEnemyStats.AttackDamage, _dummyColor.getColor());
    }

    private void Update() {
        if (CanSeeEntity() && Time.time >= _nextAttackTime) {
            AttackPlayer();
            _nextAttackTime = Time.time + _projectileEnemyStats.AttackCooldown;
        }
    }


    private bool CanSeeEntity() {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, (_player.transform.position - transform.position), _projectileEnemyStats.AttackRange, _projectileEnemyStats.obstacleLayer);
        return hit.collider == null || hit.collider.gameObject == _player;
    }
}
