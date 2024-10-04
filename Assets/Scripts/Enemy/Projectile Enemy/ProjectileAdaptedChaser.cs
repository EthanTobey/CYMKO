using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class ProjectileAdaptedChaser : MonoBehaviour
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

    [Tooltip("Minimum distance at which the chaser will stop chasing the entity.")]
    [SerializeField] private float minimumChaseDistance;

    [Tooltip("Maximum distance at which the chaser will start chasing the entity.")]
    [SerializeField] private float maximumChaseDistance;

    [Tooltip("Maximum height difference between entity and chaser that will cause the chaser to start patrolling.")]
    [SerializeField] private float maximumHeightDifference;

    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    [SerializeField] private float chaseSpeed;
    
    //Question: why is this all SerializedFields?
    [Header("Movement Information")]
    [Tooltip("Indicates whether the chaser can see the entity.")]
    [SerializeField] private bool canSee = false;

    [Tooltip("Indicates the state of the chaser.")]
    [SerializeField] private ChaserState currentState;

    [Tooltip("Current distance between the chaser and the entity.")]
    [SerializeField] private float distanceToEntity;

    [Tooltip("Distance to the current patrol target.")]
    [SerializeField] private float distanceToPatrolTarget;

    [Tooltip("Current target position for patrolling.")]
    [SerializeField] private Vector3 currentPatrolTarget;

    public ScriptableProjectileEnemyStats projectileEnemyStats; 

    private Vector3 chaserPosition;                     // chaser's transform.position
    private Vector3 entityPosition;                     // entity's transform.position
    private Vector3 horizontalDirectionToEntity;        // horizontal direction to entity relative to chaser
    private Vector3 patrolPoint1;                       // left bound of chaser's patrol as a vector
    private Vector3 patrolPoint2;                       // right bound of chaser's patrol as a vector
    private SpriteRenderer spriteRenderer;              // sprite renderer reference on chaser
    private enum ChaserState { Patrolling, Chasing, Attacking}    // states of the chaser
    private ProjectileEnemyBehavior enemyBehavior;

    // intialize patrol + retrieve sprite renderer for turning
    void Start()
    {
        enemyBehavior = GetComponent<ProjectileEnemyBehavior>();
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
        distanceToEntity = Vector3.Distance(chaserPosition, entityPosition);
        canSee = CanSeeEntity();
        if (enemyBehavior != null)
            enemyBehavior.CanSeePlayer = canSee;

        // simple decision tree logic
        switch (currentState)
        {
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
                else{ StopAndShoot(); }
                break;
        }
    }

    // determines if chaser has a sightline, if they are in range to chase, and if they are on even ground to engage in combat
    private bool ShouldChase() { return canSee && distanceToEntity >= minimumChaseDistance && distanceToEntity <= maximumChaseDistance && Mathf.Abs(chaserPosition.y - entityPosition.y) <= maximumHeightDifference;}

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !canSee || distanceToEntity < minimumChaseDistance || distanceToEntity > maximumChaseDistance ; }

    //determines if chaser should stop
    private bool ShouldStopAndShoot() { return distanceToEntity <= projectileEnemyStats.AttackRange && canSee;}

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    private void Chase() 
    {
        if (Mathf.Abs(distanceToEntity - minimumChaseDistance) <= 0.5f) return;
        horizontalDirectionToEntity = new Vector3(entityPosition.x, chaserPosition.y, chaserPosition.z);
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
    private void MoveTowards(Vector3 target)
    {
        Vector3 direction = new Vector3((target.x - chaserPosition.x), 0, 0).normalized;

        spriteRenderer.flipX = direction.x < 0;

        transform.position += direction * (currentState == ChaserState.Patrolling ? patrolSpeed : chaseSpeed) * Time.deltaTime;
    }

    private void StopAndShoot(){
        transform.position = this.transform.position;  //stops movement
    }
}
