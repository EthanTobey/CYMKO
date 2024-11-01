using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class MeleeEnemyChaser : AbstractEnemyChaser {

    [Tooltip("The scriptable stats for melee the enemy")]
    [SerializeField] private ScriptableMeleeEnemyStats meleeEnemyStats;

    private float distanceToEntity;
    private ChaserState currentState;

    private enum ChaserState { Patrolling, Chasing }    // states of the chaser


    void Awake() {
        base.enemyStats = this.meleeEnemyStats;
        currentState = ChaserState.Patrolling;
    }

    void FixedUpdate() {
        // update chaser positions
        chaserPosition = this.transform.position;
        if (CheckGravity() && !stunned) { //doesn't try to move if falling or being knocked back
            entityPosition = player.transform.position;

            // update distance between chaser and entity + sightline state
            distanceToEntity = Vector3.Distance(chaserPosition, entityPosition);

            // simple decision tree logic
            switch (currentState) {
                case ChaserState.Patrolling:
                    // conditions for if chaser should chase
                    if (ShouldChase()) { currentState = ChaserState.Chasing; }
                    else { Patrol(); }
                    break;

                case ChaserState.Chasing:
                    // conditions for if chaser should patrol
                    if (ShouldPatrol()) { currentState = ChaserState.Patrolling; }
                    else { Chase(); }
                    break;
            }
        }
    }

    // determines if chaser has a sightline, if they are in range to chase, and if they are on even ground to engage in combat
    private bool ShouldChase() { return CanSeeEntity() && distanceToEntity <= meleeEnemyStats.maximumChaseDistance 
                                && Mathf.Abs(chaserPosition.y - entityPosition.y) <= meleeEnemyStats.maximumHeightDifference; }

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !CanSeeEntity() || distanceToEntity > meleeEnemyStats.maximumChaseDistance; }

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    protected override void Chase() {
        if (Mathf.Abs(entityPosition.x - chaserPosition.x) <= meleeEnemyStats.minimumChaseDistance) return;
        base.Chase();
    }

    /// <summary>
    /// Moves the chaser towards a specified target position and flips the sprite based on movement direction
    /// </summary>
    /// <param name="target">
    /// the position the chaser is to move towards
    ///</param>
    protected override void MoveTowards(Vector2 target) {

        Vector2 distToTarget = new Vector2(target.x - chaserPosition.x, 0);
        Vector2 direction = distToTarget.normalized;

        spriteRenderer.flipX = direction.x < 0;
        
        //the normal amount to move based on move speed
        Vector2 maxMoveAmount = direction * (currentState == ChaserState.Patrolling ? meleeEnemyStats.patrolSpeed : meleeEnemyStats.chaseSpeed) * Time.deltaTime;
        
        //move full distance only if we are at least that far away
        Vector2 moveAmount = distToTarget.magnitude >= maxMoveAmount.magnitude ? maxMoveAmount : distToTarget;

        chaserRb.MovePosition(chaserRb.position + moveAmount);   //move with RigidBody - physics likes to handle this way
    }

    private bool CheckGravity() {
        bool grounded = Physics2D.CircleCast(chaserPosition, colliderSize * 0.75f, Vector2.down, 0.4f, enemyStats.groundLayer).collider != null;
        if (!grounded && chaserRb.velocity.y > enemyStats.maxFallSpeed)
            chaserRb.velocity += Vector2.down * enemyStats.fallAcceleration * Time.deltaTime;
        return grounded;
    }
}
