using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Boss3AI;

using static Boss3SequenceManager.Boss3Sequences;
using static Boss3AI.Boss3Node;
using System;
using Boss3SequenceManager;

/// <summary>
/// Controls the behavior of the magenta boss in the game.
/// </summary>
public class Boss3Controller : AbstractBossController {

    [SerializeField] private ScriptableBoss3AttackStats _attackStats;   // attack stats data
    [SerializeField] public TrailRenderer tr;
    private SpriteRenderer[] _bossSprites;

    # region State Info
    private Boss3Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _clawPosition;      // current position of the boss's claws (for the claw attack damage)
    private Vector2 _bombPosition;   //position on bottom middle of the boss to drop bombs from
    private Vector2 _bossPosition;
    private float _lastClawTime;
    private float _lastBeakTime;
    private float _lastInkBombTime;
    private float _lastSpitTime;
    private bool _spitting = false;
    private bool _isGrounded;
    private int _hitCount;
    private bool _playerOnBackLongEnough = false;
    private Vector2 _tailPosition;
    private Vector2 _backTopPosition;
    # endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _attackPosition ; } set { _attackPosition = value; } }
    public Vector2 TailPosition { get { return _tailPosition ; } set { _tailPosition = value; } }
    public Vector2 BossTopPosition { get { return _backTopPosition ; } }
    public Vector2 ClawPosition { get { return _clawPosition ; } }
    public Vector2 BombPosition { get { return _bombPosition ; } }
    public float ColliderShift { get { return _colliderShift; } }
    public Vector2 BossPosition { get { return _bossPosition; } }
    public ScriptableBoss3AttackStats AttackStats { get { return _attackStats; } }
    public float LastClawTime { get { return _lastClawTime; } set { _lastClawTime = value;}}
    public float LastBeakTime { get { return _lastBeakTime; } set { _lastBeakTime = value;}}
    public float LastSpitTime { get { return _lastSpitTime; } set { _lastSpitTime = value; } }
    public float LastInkBombTime { get { return _lastInkBombTime; } set { _lastInkBombTime = value;}}
    public bool IsGrounded { get { return _isGrounded; } set { _isGrounded = value; } }
    public int HitCount { get { return _hitCount; } set { _hitCount = value; } }
    public bool Spitting { get { return _spitting; } set { _spitting = value; }}
    public bool PlayerOnBackLongEnough { get { return _playerOnBackLongEnough; } set { _playerOnBackLongEnough = value; } }
    public SpriteRenderer[] BossParts { get { return _bossSprites; } }
    # endregion


    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    protected override void Start() {
        _bossRB = GetComponent<Rigidbody2D>();
        _bossSprites = transform.Find("Sprite").GetComponentsInChildren<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _localScaleX = (int)transform.localScale.x;
        _lastChargeTime = 0;
        _colliderShift = _col.bounds.extents.x;
        _lastClawTime = 0;
        _lastBeakTime = 0;
        _lastInkBombTime = 0;
        _lastSpitTime = Time.time; //bosses have a delay after scene is loaded -- this prevents insta-kills from the spit
        _isGrounded = false; //starts out flying
        _hitCount = 0;
        Animator = GetComponentInChildren<Animator>();

        _behaviorTree = new SelectorNode(new List<Boss3Node> {
            new SequenceNode(new List<Boss3Node>
            {
                new PlayerOnBackCondition(this),
                new ChargeAction(this, false)   //false to not do windup
            }),
            new SequenceNode(new List<Boss3Node> {
                new ClawCondition(this),
                new ClawAction(this)
            }),
            new SequenceNode(new List<Boss3Node> {
                new BeakCondition(this),
                new BeakAction(this)
            }),
            new SequenceNode(new List<Boss3Node> {
               new InkBombCondition(this),
               new InkBombAction(this)
            }),
            new SequenceNode(new List<Boss3Node> {
                new ChargeCondition(this),
                new ChargeAction(this, true),   //true to do windup
            }),
            new SequenceNode(new List<Boss3Node> {
               new InkSpitCondition(this),
               new InkSpitAction(this)
            }),
            new SequenceNode(new List<Boss3Node> {
                new PursuitCondition(this),
                new PursuitAction(this)
            })
        });
    }

    /// <summary>
    /// Updates the boss' state.
    /// </summary>
    void Update() {
        //NOTE - _animating is updated by sequences for this boss, unlike prev ones

        // handle grounded state
        if (_hitCount > 3) {
            _hitCount = 0;
            StartCoroutine(Ground());
        }

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _bossPosition = transform.position;
        _attackPosition = (Vector2)transform.position + new Vector2(_localScaleX * _colliderShift, -0.2f);  //-0.2f is tuned height offset 
        _tailPosition = (Vector2)transform.position - new Vector2(_localScaleX * _colliderShift, -0.2f);
        _backTopPosition = (Vector2)transform.position + new Vector2(0, transform.localScale.y * _col.bounds.extents.y + 0.55f);
        _clawPosition = new Vector2(transform.position.x + _localScaleX * _colliderShift, _col.bounds.min.y);
        _bombPosition = new Vector2(transform.position.x, _col.bounds.min.y);
        _distanceToPlayer = Vector2.Distance(_attackPosition, _playerPosition);

        if(!_animating) _behaviorTree.Execute(this); // execute the behavior tree
   }

    private IEnumerator Ground() {
        Debug.Log("Falling from the sky");
        _animating = true;
        _bossRB.gravityScale = 1;

        while (!Boss3Sequences.IsGrounded(this)) yield return null;

        Debug.Log("Grounded");
        _animating = false;
        _isGrounded = true;

        float groundTime = UnityEngine.Random.Range(_attackStats.minGroundTime, _attackStats.maxGroundTime);  //randomize amount of ground time
        yield return new WaitForSeconds(groundTime);


        //insert sfx of wing flapping here
        Debug.Log("Taking flight");
        _isGrounded = false;
        _animating = true;
        _bossRB.gravityScale = -1;
        while (transform.position.y <= _attackStats.maxAltitude) yield return null;

        Debug.Log("Cruising Altitude");
        _animating = false;
        _bossRB.gravityScale = 0;
        _bossRB.velocity = Vector2.zero; //otherwise it keeps its momemtnum and floats away if player not moving
    }
}
