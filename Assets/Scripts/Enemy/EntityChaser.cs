using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class EntityChaser : MonoBehaviour
{
    [Header("Patrol Settings")]
    [Tooltip("Horizontal left bound of the chaser's patrol area.")]
    [SerializeField] private float patrolLeftBound;

    [Tooltip("Horizontal right bound of the chaser's patrol area.")]
    [SerializeField] private float patrolRightBound;

    [Tooltip("Speed at which the chaser moves during patrolling.")]
    [SerializeField] private float patrolSpeed;
    
    [Header("Chase Settings")]
    [Tooltip("The entity that will be chased by the chaser.")]
    [SerializeField] private GameObject entity;

    [Tooltip("Layer mask for detecting obstacles between the chaser and the target entity.")]
    [SerializeField] private LayerMask obstacleLayer;

    [Tooltip("Maximum distance the chaser can see to detect the entity.")]
    [SerializeField] private float sightDistance;

    [Tooltip("Minimum distance at which the chaser will stop chasing the entity.")]
    [SerializeField] private float minimumChaseDistance;

    [Tooltip("Maximum distance at which the chaser will start chasing the entity.")]
    [SerializeField] private float maximumChaseDistance;

    [Tooltip("Speed at which the chaser moves while chasing the entity.")]
    [SerializeField] private float chaseSpeed;
    
    [Header("Movement Information")]
    [Tooltip("Current distance between the chaser and the entity.")]
    [SerializeField] private float distance;

    [Tooltip("Indicates whether the chaser is currently patrolling or chasing.")]
    [SerializeField] private bool isPatrolling = true;

    [Tooltip("Current target position for patrolling.")]
    [SerializeField] private Vector3 currentPatrolTarget;

    [Tooltip("Distance to the current patrol target.")]
    [SerializeField] private float distanceToPatrolTarget;

    private Vector3 chaserPosition;                 // chaser's transform.position
    private Vector3 entityPosition;                 // entity's transform.position
    private Vector3 horizontalDirectionToEntity;    // horizontal direction to entity relative to chaser
    private Vector3 patrolPoint1;                   // left bound of chaser's patrol as a vector
    private Vector3 patrolPoint2;                   // right bound of chaser's patrol as a vector
    private SpriteRenderer spriteRenderer;          // sprite renderer reference on chaser

    void Start()
    {
        // intialize patrol + retrieve sprite renderer for turning
        currentPatrolTarget = new Vector3(patrolLeftBound, this.transform.position.y, this.transform.position.z);
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        // update chaser and entity positions
        chaserPosition = this.transform.position;
        entityPosition = entity.transform.position;

        // update distance between chaser and entity
        distance = Vector3.Distance(chaserPosition, entityPosition);

        // condition for chasing
        if (CanSeeEntity() && distance >= minimumChaseDistance && distance <= maximumChaseDistance)
        {
            // this stops the frame delay from causes this jittering effect on the chaser while htey try to get closer and closer to the entity
            if (Mathf.Abs(distance - minimumChaseDistance) <= 0.5f)
            {
                isPatrolling = false;
            }
            else
            {
                // chaser chases
                isPatrolling = false;
                horizontalDirectionToEntity = new Vector3(entityPosition.x, chaserPosition.y, chaserPosition.z);
                MoveTowards(horizontalDirectionToEntity);
            }
        }
        else
        {
            // condition for chasing was not met, so patrol status is flipped and Patrol() is called on every frame until chase condition is met
            if (!isPatrolling)
                isPatrolling = true;

            if (isPatrolling)
                Patrol();
        }
    }

    /// <summary>
    /// Detemrines if chaser can see entity
    /// </summary>
    /// <returns>
    /// True if the chaser can see the entity; otherwise, false
    /// </returns>
    private bool CanSeeEntity()
    {
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, entityPosition - chaserPosition, sightDistance, obstacleLayer);

        if (hit.collider != null)
        {
            // condition for obstruciton of the entity
            if (hit.collider.gameObject != entity)
            {
                return false;
            }
        } 

        return true;
    }

    /// <summary>
    /// Handles the patrolling behavior of the chaser when passive
    /// </summary>
    private void Patrol()
    {
        // set patrol points based on bounds
        patrolPoint1 = new Vector3(patrolLeftBound, chaserPosition.y, chaserPosition.z);
        patrolPoint2 = new Vector3(patrolRightBound, chaserPosition.y, chaserPosition.z);
        distanceToPatrolTarget = Vector3.Distance(chaserPosition, currentPatrolTarget);

        // condition to switch the current patrol target
        if (distanceToPatrolTarget < 0.5f)
        {
            currentPatrolTarget = currentPatrolTarget == patrolPoint1 ? patrolPoint2 : patrolPoint1;        
        }

        MoveTowards(currentPatrolTarget);
    }

    /// <summary>
    /// Moves the chaser towards a specified target position and flips the sprite based on movement direction
    /// </summary>
    /// <param name="target">
    /// The position the chaser is to move towards
    ///</param>
    private void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - chaserPosition).normalized;

        // condition to flip the sprite. If the entity and chaser have the same x, then its probably the case that the player is on a plaform above 
        // the chaser and no action is required really. Or in the case of target a patrol point, the sprite will keep its same state until the very next frame
        if (direction.x > 0)
            spriteRenderer.flipX = false;
        else if (direction.x < 0)
            spriteRenderer.flipX = true;

        transform.position = Vector3.MoveTowards(chaserPosition, target, (isPatrolling ? patrolSpeed : chaseSpeed) * Time.deltaTime);
    }
}
