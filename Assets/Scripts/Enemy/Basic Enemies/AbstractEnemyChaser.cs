using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractEnemyChaser : MonoBehaviour, IBoundSetter {

    protected ScriptableBasicEnemyStats enemyStats;

    [Tooltip("Horizontal left bound of the chaser's patrol area.")]
    [SerializeField] protected GameObject patrolLeftBound;

    [Tooltip("Horizontal right bound of the chaser's patrol area.")]
    [SerializeField] protected GameObject patrolRightBound;

    public GameObject PatrolLeftBound { get { return patrolLeftBound; } set { patrolLeftBound = value; } }
    public GameObject PatrolRightBound { get { return patrolRightBound; } set { patrolRightBound = value; } }

    protected GameObject player;                      //reference to the player GameObject    
    protected Rigidbody2D chaserRb;                       //sprite's rigidbody - use for movement
    protected SpriteRenderer spriteRenderer;              // sprite renderer reference on chaser
    protected float distanceToPatrolTarget;
    protected Vector2 currentPatrolTarget;
    protected Vector2 chaserPosition;                     // chaser's transform.position
    protected Vector2 entityPosition;                     // entity's transform.position
    protected Vector2 horizontalDirectionToEntity;        // horizontal direction to entity relative to chaser
    protected Vector2 patrolPoint1;                       // left bound of chaser's patrol as a vector
    protected Vector2 patrolPoint2;                       // right bound of chaser's patrol as a vector
    protected float colliderSize;                         // used for gravity operations
    protected bool stunned = false;                       // used for cc (knockback)
    
    // intialize patrol + retrieve sprite renderer for turning
    protected virtual void Start()
    {
        player = GameObject.FindWithTag("Player");
        currentPatrolTarget = patrolLeftBound.transform.position;
        chaserRb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        colliderSize = GetComponent<CapsuleCollider2D>().size.x / 2 * transform.localScale.x; //radius of capsule collider
    }

    /// <summary>
    /// Controls the chasing behavior of the chaser when aggro
    /// </summary>
    protected virtual void Chase() {
        horizontalDirectionToEntity = new Vector2(entityPosition.x, chaserPosition.y);
        MoveTowards(horizontalDirectionToEntity);
    }

    /// <summary>
    /// Determines if chaser can see entity
    /// </summary>
    /// <returns>
    /// True if the chaser can see the entity or if there are no obstacles, in which case there is nothing blocking the raycast from hitting; otherwise, false
    /// </returns>
    protected bool CanSeeEntity()
    {
        RaycastHit2D hit = Physics2D.Raycast(chaserPosition, (entityPosition - chaserPosition).normalized, Mathf.Infinity, enemyStats.obstacleLayer);
        return hit.collider == null || hit.collider.gameObject == player;
    }

    /// <summary>
    /// Controls the patrolling behavior of the chaser when passive
    /// </summary>
    protected void Patrol()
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

    protected abstract void MoveTowards(Vector2 target);

    public void KnockBack(Vector2 velocity, float duration) {
        stunned = true;
        chaserRb.velocity = velocity;
        StartCoroutine(Recoiling(duration));
    }

    private IEnumerator Recoiling(float duration) {
        yield return new WaitForSeconds(duration);
        chaserRb.velocity = Vector2.zero;
        stunned = false;
    }
}
