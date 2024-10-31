using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class EntityChaser : MonoBehaviour, IBoundSetter
{
    [Tooltip("The scriptable stats for the enemy")]
    public ScriptableBasicEnemyStats enemyStats;

    [Tooltip("Horizontal left bound of the chaser's patrol area.")]
    public GameObject patrolLeftBound;

    [Tooltip("Horizontal right bound of the chaser's patrol area.")]
    public GameObject patrolRightBound;

    public GameObject PatrolLeftBound { get { return patrolLeftBound; } set { patrolLeftBound = value; } }
    public GameObject PatrolRightBound { get { return patrolRightBound; } set { patrolRightBound = value; } }
    

    private GameObject player;                             //ref to the player
    private Rigidbody2D chaserRb;                        //chaser's rigidBody
    private SpriteRenderer spriteRenderer;              // sprite renderer reference on chaser
    private ChaserState currentState;
    private float distanceToEntity;
    private float distanceToPatrolTarget;
    private Vector3 currentPatrolTarget;
    private Vector3 chaserPosition;                     // chaser's transform.position
    private Vector3 entityPosition;                     // entity's transform.position
    private Vector3 horizontalDirectionToEntity;        // horizontal direction to entity relative to chaser
    private Vector3 patrolPoint1;                       // left bound of chaser's patrol as a vector
    private Vector3 patrolPoint2;                       // right bound of chaser's patrol as a vector
    private float colliderSize;
    private enum ChaserState { Patrolling, Chasing }    // states of the chaser

    // intialize patrol + retrieve sprite renderer for turning
    void Start() {
        player = GameObject.FindWithTag("Player");
        currentPatrolTarget = patrolLeftBound.transform.position;
        chaserRb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        currentState = ChaserState.Patrolling;
        colliderSize = GetComponent<CapsuleCollider2D>().size.x/2 * transform.localScale.x; //radius of capsule collider
    }

    void FixedUpdate() {
        // update chaser positions
        chaserPosition = this.transform.position;
        if (CheckGravity()) { //doesn't try to move if falling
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
    private bool ShouldChase() { return CanSeeEntity() && distanceToEntity <= enemyStats.maximumChaseDistance 
                                && Mathf.Abs(chaserPosition.y - entityPosition.y) <= enemyStats.maximumHeightDifference; }

    // determines if chaser no longer has a sightline or if they are no longer in range to chase
    private bool ShouldPatrol() { return !CanSeeEntity() || distanceToEntity > enemyStats.maximumChaseDistance; }

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    private void Chase() 
    {
        if (Mathf.Abs(entityPosition.x - chaserPosition.x) <= enemyStats.minimumChaseDistance) return;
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
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, (entityPosition - chaserPosition).normalized, Mathf.Infinity, enemyStats.obstacleLayer);

        return hit.collider == null || hit.collider.gameObject == player;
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

        else if (currentPatrolTarget != patrolPoint1 && currentPatrolTarget != patrolPoint2) { // for case of moving patrol bounds with final boss
            float distanceToPatrol1 = Mathf.Abs(chaserPosition.x - patrolPoint1.x);
            float distanceToPatrol2 = Mathf.Abs(chaserPosition.x - patrolPoint2.x);
            currentPatrolTarget = distanceToPatrol1 <= distanceToPatrol2 ? patrolPoint2 : patrolPoint1;
        }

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
        Vector2 distToTarget = new Vector2(target.x - chaserPosition.x, 0);
        Vector2 direction = distToTarget.normalized;

        spriteRenderer.flipX = direction.x < 0;
        
        //the normal amount to move based on move speed
        Vector2 maxMoveAmount = direction * (currentState == ChaserState.Patrolling ? enemyStats.patrolSpeed : enemyStats.chaseSpeed) * Time.deltaTime;
        
        //move full distance only if we are at least that far away
        Vector2 moveAmount = distToTarget.magnitude >= maxMoveAmount.magnitude ? maxMoveAmount : distToTarget;

        chaserRb.MovePosition(chaserRb.position + moveAmount);   //move with RigidBody - physics likes to handle this way
    }

    private bool CheckGravity()
    {
        bool grounded = Physics2D.CircleCast(chaserPosition, colliderSize*0.75f,Vector2.down, 0.4f, enemyStats.groundLayer).collider != null;
        if (!grounded && chaserRb.velocity.y > enemyStats.maxFallSpeed) {
            chaserRb.velocity += Vector2.down*enemyStats.fallAcceleration*Time.deltaTime;
        }
        return grounded;
    }
}
