using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class ProjectileEnemyChaser : AbstractEnemyChaser {

    [Tooltip("The scriptable stats for projectile the enemy")]
    [SerializeField] private ScriptableProjectileEnemyStats projectileEnemyStats;

    private float distanceToEntity;

    private ChaserState currentState;
    private enum ChaserState { Patrolling, Chasing, Attacking}    // states of the chaser
    private ProjectileEnemyBehavior enemyBehavior;

    void Awake() {
        base.enemyStats = this.projectileEnemyStats;
        currentState = ChaserState.Patrolling;
        enemyBehavior = GetComponent<ProjectileEnemyBehavior>();
    }

    void FixedUpdate() {
        // update chaser and entity positions        
        chaserPosition = this.transform.position;

        if (CheckGravity() && !stunned) { //doesn't try to move if falling or being knocked back
            entityPosition = player.transform.position;

            // update distance between chaser and entity + sightline state
            distanceToEntity = Vector3.Distance(chaserPosition, entityPosition);

            //send can see info to ranged enemy behavior script
            if (enemyBehavior != null)
                enemyBehavior.CanSeePlayer = CanSeeEntity();

            // simple decision tree logic
            switch (currentState) {
                case ChaserState.Patrolling:
                    if (ShouldStopAndShoot()) { currentState = ChaserState.Attacking; }
                    else if (ShouldChase()) { currentState = ChaserState.Chasing; }
                    else { Patrol(); }
                    break;

                case ChaserState.Chasing:
                    if (ShouldStopAndShoot()) { currentState = ChaserState.Attacking; }
                    else if (ShouldPatrol()) { currentState = ChaserState.Patrolling; }
                    else { Chase(); }
                    break;

                case ChaserState.Attacking:
                    // conditions for stop and shooting
                    if (ShouldPatrol()) { currentState = ChaserState.Patrolling; }
                    else if (ShouldChase()) { currentState = ChaserState.Chasing; }
                    else { StopAndShoot(); }
                    break;
            }
        }
    }

    // determines if chaser has a sightline, if they are in range to chase, and if they are on even ground to engage in combat
    private bool ShouldChase() { return CanSeeEntity() && distanceToEntity >= projectileEnemyStats.minimumChaseDistance && distanceToEntity <= projectileEnemyStats.maximumChaseDistance 
                                                        && Mathf.Abs(chaserPosition.y - entityPosition.y) <= projectileEnemyStats.maximumHeightDifference;}

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !CanSeeEntity() || distanceToEntity < projectileEnemyStats.minimumChaseDistance || distanceToEntity > projectileEnemyStats.maximumChaseDistance; }

    //determines if chaser should stop
    private bool ShouldStopAndShoot() { return distanceToEntity <= projectileEnemyStats.AttackRange && CanSeeEntity();}

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    protected override void Chase() {
        if (Mathf.Abs(distanceToEntity - projectileEnemyStats.minimumChaseDistance) <= 0.5f) return;
        base.Chase();
    }

    /// <summary>
    /// Moves the chaser towards a specified target position and flips the sprite based on movement direction
    /// </summary>
    /// <param name="target">
    /// the position the chaser is to move towards
    ///</param>
    protected override void MoveTowards(Vector2 target) {
        Vector2 direction = new Vector2((target.x - chaserPosition.x), 0).normalized;

        spriteRenderer.flipX = direction.x < 0;

        Vector2 moveAmount = direction * (currentState == ChaserState.Patrolling ? projectileEnemyStats.patrolSpeed : projectileEnemyStats.chaseSpeed) * Time.deltaTime;

        chaserRb.MovePosition(chaserRb.position + moveAmount);   //move with RigidBody - physics likes to handle this way
    }

    private void StopAndShoot() {
        Vector2 direction = new Vector2((entityPosition.x - chaserPosition.x), 0).normalized;
        spriteRenderer.flipX = direction.x < 0; //faces enemy toward player
    }

    private bool CheckGravity() {
        bool grounded = Physics2D.CircleCast(chaserPosition, colliderSize * 0.75f, Vector2.down, 0.4f, enemyStats.groundLayer).collider != null;
        if (!grounded && chaserRb.velocity.y > enemyStats.maxFallSpeed)
            chaserRb.velocity += Vector2.down * enemyStats.fallAcceleration * Time.deltaTime;
        return grounded;
    }
}
