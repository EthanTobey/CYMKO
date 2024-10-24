using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Boss3AI;

using static Boss3SequenceManager.Boss3Sequences;
using static Boss3AI.Boss3Node;
using System;

/// <summary>
/// Controls the behavior of the magenta boss in the game.
/// </summary>
public class Boss3Controller : MonoBehaviour
{
    [SerializeField] private GameObject _player;                            // player reference for distance checks
    [SerializeField] private ScriptableBoss3AttackStats _attackStats;       // attack stats data
    private Rigidbody2D _bossRB;
    private SpriteRenderer _bossSprite;
    private Collider2D _col;

    # region State Info
    private Boss3Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _mouthPosition;    // current position of the boss's mouth (i.e. where it attacks from)
    private Vector2 _bossPosition;
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 _localScale;        // the local scale of the boss transform
    private float _colliderShift;
    private float _lastClawTime;
    private float _lastBeakTime;
    private float _lastInkBombTime;
    private bool _isGrounded;
    private float _groundedDuration;
    private int _hitCount;
    
    # endregion

    # region Accessors
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 HeadPosition { get { return _mouthPosition ; } }
    public Vector2 BossPosition { get { return _bossPosition; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public ScriptableBoss3AttackStats AttackStats { get { return _attackStats; } }
    public int Facing { get { return (int) (_localScale.x); } set { _localScale.x = value; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public float LastClawTime { get { return _lastClawTime; } set { _lastClawTime = value;}}
    public float LastBeakTime { get { return _lastBeakTime; } set { _lastBeakTime = value;}}
    public float LastInkBombTime { get { return _lastInkBombTime; } set { _lastInkBombTime = value;}}
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public bool IsGrounded { get { return _isGrounded; } set { _isGrounded = value; } }
    public int HitCount { get { return _hitCount; } set { _hitCount = value; } }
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
        _lastClawTime = 0;
        _lastBeakTime = 0;
        _lastInkBombTime = 0;
        _isGrounded = false;
        _groundedDuration = 3.0f;
        _hitCount = 0;

        _behaviorTree = new SelectorNode(new List<Boss3Node>
        {
            new SequenceNode(new List<Boss3Node>
            {
                new ClawCondition(this),
                new ClawAction(this)
            }),
            new SequenceNode(new List<Boss3Node>
            {
                new BeakCondition(this),
                new BeakAction(this)
            }),
            new SequenceNode(new List<Boss3Node>
            {
               new InkBombCondition(this),
               new InkBombAction(this)
            }),
            new SequenceNode(new List<Boss3Node>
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
        // handle grounded state
        if (_hitCount > 3)
        {
            _hitCount = 0;
            StartCoroutine(Grounded());
        }

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _bossPosition = transform.position;
        _mouthPosition = (Vector2)transform.position + new Vector2(_localScale.x * _colliderShift, -0.2f);
        _distanceToPlayer = Vector2.Distance(_mouthPosition, _playerPosition);

        // execute the behavior tree
        _behaviorTree.Execute(this);
    }

    private IEnumerator Grounded()
    {
        _isGrounded = true;
        _bossRB.gravityScale = 1.0f;

        yield return new WaitForSeconds(_groundedDuration);
        IsGrounded = false;

        _bossRB.gravityScale = -1.0f;
        while (transform.position.y <= _attackStats.maxAltitude) yield return null;

        _bossRB.gravityScale = 0.0f;
    }
}
