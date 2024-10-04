using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class FlyingEnemyChaser : MonoBehaviour
{
    [Header("Patrol Settings")]
    [Tooltip("Horizontal left bound of the chaser's patrol area.")]
    [SerializeField] private GameObject patrolLeftBound;

    [Tooltip("Horizontal right bound of the chaser's patrol area.")]
    [SerializeField] private GameObject patrolRightBound;

    [Tooltip("Speed at which the chaser moves during patrolling.")]
    [SerializeField] private float patrolSpeed;
    
    [Header("Chase Settings")]
    [Tooltip("The entity that will be chased by the chaser.")]
    [SerializeField] private GameObject entity;

    [Tooltip("Layer mask for detecting obstacles between the chaser and the target entity.")]
    [SerializeField] private LayerMask obstacleLayer;

    [Tooltip("Minimum horizontal distance at which the chaser will stop chasing the entity.")]
    [SerializeField] private float minimumChaseHorizDistance;

    [Tooltip("Maximum horizontal distance at which the chaser will start chasing the entity.")]
    [SerializeField] private float maximumChaseHorizDistance;

    [Tooltip("Minimum vertical distance at which the chaser will stop chasing the entity.")]
    [SerializeField] private float minimumChaseVertDistance;

    [Tooltip("Maximum vertical distance at which the chaser will start chasing the entity.")]
    [SerializeField] private float maximumChaseVertDistance;

    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    [SerializeField] private float chaseSpeed;
    
    private bool canSee = false;         //if the enemy can see the player
    private ChaserState currentState;    //current Enum state
    private float horizDistanceToEntity;      //the distance to an entity (the player) horizontally 
    private float vertDistanceToEntity;        //the distance to an entitity (the player) vertically 
    private float distanceToPatrolTarget;   //distance to the patrol marker
    private Vector2 currentPatrolTarget;     //current patrol marker to go to

    private Vector2 chaserPosition;                     // chaser's transform.position
    private Vector2 entityPosition;                     // entity's transform.position
    private Vector2 horizontalDirectionToEntity;        // horizontal direction to entity relative to chaser
    private Vector2 patrolPoint1;                       // left bound of chaser's patrol as a vector
    private Vector2 patrolPoint2;                       // right bound of chaser's patrol as a vector
    private SpriteRenderer spriteRenderer;              // sprite renderer reference on chaser
    private enum ChaserState { Patrolling, Chasing }    // states of the chaser

    // intialize patrol + retrieve sprite renderer for turning
    void Start()
    {
        currentPatrolTarget = patrolLeftBound.transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        currentState = ChaserState.Patrolling;
    }

    void Update()
    {
        // update chaser and entity positions        
        chaserPosition = this.transform.position;
        entityPosition = entity.transform.position;

        // update distance between chaser and entity + sightline state
        horizDistanceToEntity = Mathf.Abs(chaserPosition.x - entityPosition.x);
        vertDistanceToEntity = Mathf.Abs(chaserPosition.y - entityPosition.y);
        canSee = CanSeeEntity();

        // simple decision tree logic
        switch (currentState)
        {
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

    // determines if chaser has a sightline, if they are in range to chase,
    private bool ShouldChase() { return canSee && horizDistanceToEntity >= minimumChaseHorizDistance && horizDistanceToEntity <= maximumChaseHorizDistance && 
                                                   vertDistanceToEntity >= minimumChaseVertDistance && vertDistanceToEntity <= maximumChaseVertDistance; }

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !canSee || horizDistanceToEntity < minimumChaseHorizDistance || horizDistanceToEntity > maximumChaseHorizDistance||
                                                    vertDistanceToEntity < minimumChaseVertDistance || vertDistanceToEntity > maximumChaseVertDistance; }

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    private void Chase() 
    {
        if (Mathf.Abs(horizDistanceToEntity - minimumChaseHorizDistance) <= 0.5f) return;
        horizontalDirectionToEntity = new Vector2(entityPosition.x, entityPosition.y);
        MoveTowards(horizontalDirectionToEntity);
    }

    /// <summary>
    /// Determines if chaser can see entity
    /// </summary>
    /// <returns>
    /// True if the chaser can see the entity or if there are no obstacles, in which case there is nothing blocking the raycast from hitting; otherwise, false
    /// </returns>
    private bool CanSeeEntity()
    {
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, (entityPosition - chaserPosition).normalized, Mathf.Infinity, obstacleLayer);

        return hit.collider == null || hit.collider.gameObject == entity;
    }

    /// <summary>
    /// Controls the patrolling behavior of the chaser when passive
    /// </summary>
    private void Patrol()
    {
        // set patrol points based on bounds
        patrolPoint1 = patrolLeftBound.transform.position;
        patrolPoint2 = patrolRightBound.transform.position;

        distanceToPatrolTarget = Mathf.Abs(chaserPosition.x - currentPatrolTarget.x);

        // this condition stops the frame delay from causing this jittering effect on the chaser while they try to get closer and closer to the entity
        if (distanceToPatrolTarget <= 0.1f) { currentPatrolTarget = currentPatrolTarget == patrolPoint1 ? patrolPoint2 : patrolPoint1; }

        MoveTowards(currentPatrolTarget);
    }

    /// <summary>
    /// Moves the chaser towards a specified target position and flips the sprite based on movement direction
    /// </summary>
    /// <param name="target">
    /// the position the chaser is to move towards
    ///</param>
    private void MoveTowards(Vector2 target)
    {
        Vector2 direction = new Vector2(target.x - chaserPosition.x, target.y - chaserPosition.y).normalized;

        spriteRenderer.flipX = direction.x < 0;

        Vector2 moveAmount = direction * (currentState == ChaserState.Patrolling ? patrolSpeed : chaseSpeed) * Time.deltaTime;
        Debug.Log("Moving in: " + currentState + moveAmount.x + ", " + moveAmount.y);

        transform.position = new Vector2(transform.position.x + moveAmount.x, transform.position.y + moveAmount.y); 
    }
}