using UnityEngine;
using System.Collections.Generic;
using BossAI;

using static Boss1ColorState.Boss1Color;
using static BossAI.BossNode;

/// <summary>
/// Controls the behavior of the boss in the game.
/// </summary>
public class Boss1Controller : MonoBehaviour
{
    [SerializeField] private GameObject _player;                        // player reference for distance checks
    [SerializeField] private ScriptableBoss1Stats _stats;               // boss stats data
    [SerializeField] private ScriptableBoss1AttackStats _attackStats;   // attack stats data
    [SerializeField] private Rigidbody2D _enemyRB;

    private BossNode _behaviorTree;     // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _bossPosition;      // current position of the boss
    public float _distanceToPlayer;    // distance from the boss to the player

    private Vector2 facingDir; // the direction the boss is facing along the x axis (-1 is left, +1 is right)
    private Vector2 colliderShift;
    private float lastBiteTime = 0;
    private float lastClawTime = 0;

    public Vector2 BossPosition { get { return _bossPosition ; } }
    public ScriptableBoss1AttackStats AttackStats { get { return _attackStats; } }
    public Vector2 Facing { get { return facingDir; } set { facingDir = value; } }
    public float LastBiteTime { get { return lastBiteTime; } set { lastBiteTime = value; } }
    public float LastClawTime { get { return lastClawTime; } set { lastClawTime = value; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }

    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start()
    {
        facingDir = new Vector2(-1,0);
        CapsuleCollider2D _col = GetComponent<CapsuleCollider2D>();
        colliderShift = new Vector2((facingDir.x * _col.size.x / 2 + _col.offset.x) * transform.localScale.x, (_col.offset.y - _col.size.y/4)*transform.localScale.y);
        _behaviorTree = new SelectorNode(new List<BossNode>
        {
            new SequenceNode(new List<BossNode> //claw (i.e. knockback attack) prioritized above basic attack where possible)
            {
                new ClawCondition(this),
                new ClawAction(this)
            }),
            new SequenceNode(new List<BossNode>
            {
                new BiteCondition(this),
                new BiteAction(this)
            }),
            new SequenceNode(new List<BossNode>
            {
                new ChargeCondition(this),
                new ChargeAction(this)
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
