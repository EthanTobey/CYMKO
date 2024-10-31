using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behavior of a chaser that patrols between two points and chases a target entity under aggro conditions such as range and sightline.
/// </summary>
public class ProjectileAdaptedChaser : MonoBehaviour, IBoundSetter
{   
    [Tooltip("The scriptable stats for the ranged enemy")]
    public ScriptableProjectileEnemyStats projectileEnemyStats; 

    [Tooltip("Horizontal left bound of the chaser's patrol area.")]
    [SerializeField] private GameObject patrolLeftBound;

    [Tooltip("Horizontal right bound of the chaser's patrol area.")]
    [SerializeField] private GameObject patrolRightBound;

    public GameObject PatrolLeftBound { get { return patrolLeftBound; } set { patrolLeftBound = value; } }
    public GameObject PatrolRightBound { get { return patrolRightBound; } set { patrolRightBound = value; } }

    private GameObject player;                      //reference to the player GameObject    
    private Rigidbody2D chaserRb;                       //sprite's rigidbody - use for movement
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
    private enum ChaserState { Patrolling, Chasing, Attacking}    // states of the chaser
    private ProjectileEnemyBehavior enemyBehavior;

    // intialize patrol + retrieve sprite renderer for turning
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        enemyBehavior = GetComponent<ProjectileEnemyBehavior>();
        currentPatrolTarget = patrolLeftBound.transform.position;
        chaserRb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        currentState = ChaserState.Patrolling;
        colliderSize = GetComponent<CapsuleCollider2D>().size.x / 2 * transform.localScale.x; //radius of capsule collider
    }

    void FixedUpdate() {
        // update chaser and entity positions        
        chaserPosition = this.transform.position;

        if (CheckGravity()) { //doesn't try to move if falling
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
    private void Chase() 
    {
        if (Mathf.Abs(distanceToEntity - projectileEnemyStats.minimumChaseDistance) <= 0.5f) return;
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
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, (entityPosition - chaserPosition).normalized, Mathf.Infinity, projectileEnemyStats.obstacleLayer);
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
        Vector3 direction = new Vector3((target.x - chaserPosition.x), 0, 0).normalized;

        spriteRenderer.flipX = direction.x < 0;

        Vector2 moveAmount = direction * (currentState == ChaserState.Patrolling ? projectileEnemyStats.patrolSpeed : projectileEnemyStats.chaseSpeed) * Time.deltaTime;

        chaserRb.MovePosition(chaserRb.position + moveAmount);   //move with RigidBody - physics likes to handle this way
    }

    private void StopAndShoot(){
        transform.position = this.transform.position;  //stops movement
    }

    private bool CheckGravity() {
        bool grounded = Physics2D.CircleCast(chaserPosition, colliderSize * 0.75f, Vector2.down, 0.4f, projectileEnemyStats.groundLayer).collider != null;
        if (!grounded && chaserRb.velocity.y > projectileEnemyStats.maxFallSpeed)
            chaserRb.velocity += Vector2.down * projectileEnemyStats.fallAcceleration * Time.deltaTime;
        return grounded;
    }
}
