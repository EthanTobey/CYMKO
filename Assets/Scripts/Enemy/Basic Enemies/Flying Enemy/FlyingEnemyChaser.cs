using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class FlyingEnemyChaser : AbstractEnemyChaser {

    [Tooltip("The scriptable stats for the flying enemy")] 
    [SerializeField] private ScriptableFlyingEnemyStats flyingEnemyStats;

    private ChaserState currentState;    //current Enum state
    private float horizDistanceToEntity;      //the distance to an entity (the player) horizontally 
    private float vertDistanceToEntity;        //the distance to an entitity (the player) vertically 

    private Animator animator;

    private enum ChaserState { Patrolling, Chasing }    // states of the chaser

    void Awake() {
        base.enemyStats = this.flyingEnemyStats;
        currentState = ChaserState.Patrolling;
        animator = GetComponent<Animator>();
    }

    //use FixedUpdate for things like movement
    void FixedUpdate()
    {
        if (!stunned) { // doesn't try to move while being knocked back
            // update chaser and entity positions        
            chaserPosition = this.transform.position;
            entityPosition = player.transform.position;

            // update distance between chaser and entity + sightline state
            horizDistanceToEntity = Mathf.Abs(chaserPosition.x - entityPosition.x);
            vertDistanceToEntity = Mathf.Abs(chaserPosition.y - entityPosition.y);

            // simple decision tree logic
            switch (currentState)
            {
                case ChaserState.Patrolling:
                    // conditions for if chaser should chase
                    if (ShouldChase()) { 
                        currentState = ChaserState.Chasing;
                        animator.SetBool("IsAttacking", true);
                    }
                    else { 
                        Patrol();
                        animator.SetBool("IsAttacking", false);
                    }
                    break;

                case ChaserState.Chasing:
                    // conditions for if chaser should patrol
                    if (ShouldPatrol()) { currentState = ChaserState.Patrolling; }
                    else {

                        Chase(); 
                    }
                    break;
            }
        }
    }

    // determines if chaser has a sightline, if they are in range to chase,
    private bool ShouldChase() { return CanSeeEntity() && horizDistanceToEntity <= flyingEnemyStats.maxHorizChaseDist && 
                                                   vertDistanceToEntity <= flyingEnemyStats.maxVertChaseDist; }

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !CanSeeEntity() || horizDistanceToEntity > flyingEnemyStats.maxHorizChaseDist||
                                                     vertDistanceToEntity > flyingEnemyStats.maxVertChaseDist; }

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    protected override void Chase() {
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, Vector2.down, flyingEnemyStats.maxBombHeight+0.1f, flyingEnemyStats.groundLayer);
        float hoverLevel;
        if (hit.collider != null)
            hoverLevel = hit.point.y + flyingEnemyStats.maxBombHeight;
        else
            hoverLevel = transform.position.y - flyingEnemyStats.maxBombHeight;
        horizontalDirectionToEntity = new Vector2(horizDistanceToEntity > flyingEnemyStats.minHorizChaseDist ? entityPosition.x : chaserPosition.x,
                                                    Math.Max(hoverLevel,entityPosition.y + flyingEnemyStats.targetBombHeight));  //move above the player
        MoveTowards(horizontalDirectionToEntity);
    }



    /// <summary>
    /// Moves the chaser towards a specified target position and flips the sprite based on movement direction
    /// </summary>
    /// <param name="target">
    /// the position the chaser is to move towards
    ///</param>
    protected override void MoveTowards(Vector2 target) {

        Vector2 distToTarget = new Vector2(target.x - chaserPosition.x, target.y - chaserPosition.y);
        Vector2 direction = distToTarget.normalized;

        if (horizDistanceToEntity > flyingEnemyStats.minHorizChaseDist)
            spriteRenderer.flipX = direction.x > 0;

        //the normal amount to move based on move speed
        Vector2 maxMoveAmount = direction * (currentState == ChaserState.Patrolling ? flyingEnemyStats.patrolSpeed : flyingEnemyStats.chaseSpeed) * Time.deltaTime;  //move full distance

        //move full distance only if we are at least that far away
        Vector2 moveAmount = distToTarget.magnitude >= maxMoveAmount.magnitude ? maxMoveAmount : distToTarget;

        chaserRb.MovePosition(chaserRb.position + moveAmount);   //move with RigidBody - physics likes to handle this way
    }
}