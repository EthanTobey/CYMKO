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
    [SerializeField] private ScriptableBoss2AttackStats _attackStats;       // attack stats data
    [SerializeField] private Boss2SegmentController _segmentController;     // reference ot the segment controller for grabbing body state info
    private Rigidbody2D _bossRB;
    private SpriteRenderer _bossSprite;
    private Collider2D _col;

    # region State Info
    private Boss2Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _mouthPosition;     // current position of the boss's mouth (i.e. where it attacks from)
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 _localScale;        // the local scale of the boss transform
    private float _colliderShift;
    private float _lastBiteTime;
    private float _lastSpitTime;
    private float _lastWhipTime;
    # endregion

    # region Accessors
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 HeadPosition { get { return _mouthPosition ; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public ScriptableBoss2AttackStats AttackStats { get { return _attackStats; } }
    public int FacingX { get { return (int) (-1*_localScale.x); } set { _localScale.x = value; } }
    public int FacingY { get { return (int)_localScale.y; } set { _localScale.y = value; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public float LastBiteTime { get { return _lastBiteTime; } set { _lastBiteTime = value;}}
    public float LastSpitTime { get { return _lastSpitTime; } set { _lastSpitTime = value;}}
    public float LastWhipTime { get { return _lastWhipTime; } set { _lastWhipTime = value;}}
    public Rigidbody2D BossRB { get { return _bossRB; } }
    # endregion


    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start()
    {
        _bossRB = GetComponent<Rigidbody2D>();
        _bossSprite = GetComponentInChildren<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _localScale = transform.localScale;
        _colliderShift = _col.bounds.size.x/2;
        _lastBiteTime = 0;
        _lastSpitTime = 0;
        _lastWhipTime = 0;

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
        _mouthPosition = (Vector2)transform.position + new Vector2(_localScale.x * _colliderShift, -0.2f);  //for debug
        _distanceToPlayer = Vector2.Distance(_mouthPosition, _playerPosition);

        // execute the behavior tree
        _behaviorTree.Execute(this);
    }
}
