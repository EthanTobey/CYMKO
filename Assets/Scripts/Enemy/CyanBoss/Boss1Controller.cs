using UnityEngine;
using System.Collections.Generic;
using Boss1AI;

using static Boss1ColorState.Boss1Color;
using static Boss1AI.Boss1Node;
using System;

/// <summary>
/// Controls the behavior of the cyan boss in the game.
/// </summary>
public class Boss1Controller : MonoBehaviour
{
    [SerializeField] private GameObject _player;                        // player reference for distance checks
    [SerializeField] private ScriptableBoss1Stats _stats;               // boss stats data
    [SerializeField] private ScriptableBoss1AttackStats _attackStats;   // attack stats data
    [SerializeField] private Rigidbody2D _bossRB;

    # region State Info
    private Boss1Node _behaviorTree;     // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _bossPosition;      // current position of the boss
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 facingDir; // the direction the boss is facing along the x axis (-1 is left, +1 is right)
    private Vector2 colliderShift;
    private float lastBiteTime = 0;
    private float lastClawTime = 0;
     private float lastChargeTime = 0;
     private bool charging = false;
    private SpriteRenderer _bossSprite;
    #endregion

    # region Accessors
    public Vector2 BossPosition { get { return _bossPosition ; } }
    public ScriptableBoss1AttackStats AttackStats { get { return _attackStats; } }
    public Vector2 Facing { get { return facingDir; } set { facingDir = value; } }
    public float LastBiteTime { get { return lastBiteTime; } set { lastBiteTime = value; } }
    public float LastClawTime { get { return lastClawTime; } set { lastClawTime = value; } }
    public float LastChargeTime { get { return lastChargeTime; } set { lastChargeTime = value; } }
    public bool isCharging { get { return charging; } set { charging = value; }}
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    # endregion
    
    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start()
    {
        _bossSprite = GetComponentInChildren<SpriteRenderer>();
        facingDir = new Vector2(-1,0);
        CapsuleCollider2D _col = GetComponent<CapsuleCollider2D>();
        colliderShift = new Vector2((facingDir.x * _col.size.x / 2 + _col.offset.x) * transform.localScale.x, (_col.offset.y - _col.size.y/4)*transform.localScale.y);
        _behaviorTree = new SelectorNode(new List<Boss1Node>
        {
            new SequenceNode(new List<Boss1Node> //claw (i.e. knockback attack) prioritized above basic attack where possible)
            {
                new ClawCondition(this),
                new ClawAction(this)
            }),
            new SequenceNode(new List<Boss1Node>
            {
                new BiteCondition(this),
                new BiteAction(this)
            }),
            new SequenceNode(new List<Boss1Node>
            {
               new ChargeCondition(this),
               new ChargeAction(this)
            }),
            new SequenceNode(new List<Boss1Node>
            {
                new PursuitCondition(this),
                new PursuitAction(this)
            })
        });
    }

    /// <summary>
    /// Updates the boss state each frame.
    /// </summary>
    void Update()
    {
        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _bossPosition = (Vector2)transform.position + colliderShift;
        _distanceToPlayer = Vector2.Distance(_bossPosition, _playerPosition);

        // execute the behavior tree
        _behaviorTree.Execute(this);
    }
}
