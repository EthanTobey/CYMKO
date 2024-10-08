using UnityEngine;
using System.Collections.Generic;
using Boss2AI;

using static Boss2SequenceManager.Boss2Sequences;
using static Boss2AI.Boss2Node;

/// <summary>
/// Controls the behavior of the cyan boss in the game.
/// </summary>
public class Boss2Controller : MonoBehaviour
{
    [SerializeField] private GameObject _player;                            // player reference for distance checks
    [SerializeField] private ScriptableBoss2Stats _stats;                   // boss stats data
    [SerializeField] private ScriptableBoss2AttackStats _attackStats;       // attack stats data
    [SerializeField] private Boss2SegmentController _segmentController;     // reference ot the segment controller for grabbing body state info

    # region State Info
    private Boss2Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _bossPosition;      // current position of the boss
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 facingDir;          // the direction the boss is facing along the x axis (-1 is left, +1 is right)
    private Vector2 colliderShift;
    private SpriteRenderer _bossSprite;

    private float lastBiteTime = 0;
    private float lastSpitTime = 0;
    private float lastWhipTime = 0;
    # endregion

    # region Accessors
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 BossPosition { get { return _bossPosition ; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public ScriptableBoss2AttackStats AttackStats { get { return _attackStats; } }
    public Vector2 Facing { get { return facingDir; } set { facingDir = value; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public float LastBiteTime { get { return lastBiteTime; } set { lastBiteTime = value;}}
    public float LastSpitTime { get { return lastSpitTime; } set { lastSpitTime = value;}}
    public float LastWhipTime { get { return lastWhipTime; } set { lastWhipTime = value;}}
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
        _behaviorTree = new SelectorNode(new List<Boss2Node>
        {
            new SequenceNode(new List<Boss2Node>
            {
                new BiteCondition(this),
                new BiteAction(this)
            }),
            new SequenceNode(new List<Boss2Node>
            {
                new TailWhipCondition(this),
                new TailWhipAction(this)
            }),
            new SequenceNode(new List<Boss2Node>
            {
               new InkSpitCondition(this),
               new InkSpitAction(this)
            }),
            new SequenceNode(new List<Boss2Node>
            {
                new PursuitCondition(this),
                new PursuitAction(this)
            })
        });
    }

    /// <summary>
    /// Updates the boss' state.
    /// </summary>
    void Update()
    {
        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _bossPosition = (Vector2) transform.position + colliderShift;
        _distanceToPlayer = Vector2.Distance(_bossPosition, _playerPosition);

        // execute the behavior tree
        _behaviorTree.Execute(this);
    }
}
