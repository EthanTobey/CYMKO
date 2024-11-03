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

    # region State Info
    private Boss3Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _clawPosition;      // current position of the boss's claws (for the claw attack damage)
    private Vector2 _bossPosition;
    private float _lastClawTime;
    private float _lastBeakTime;
    private float _lastInkBombTime;
    private float _lastSpitTime;
    private bool _spitting = false;
    private bool _isGrounded;
    private int _hitCount;
    # endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _attackPosition ; } set { _attackPosition = value; } }
    public Vector2 ClawPosition { get { return _clawPosition ; } }
    public float ColliderShift { get { return _colliderShift; } }
    public Vector2 BossPosition { get { return _bossPosition; } }
    public ScriptableBoss3AttackStats AttackStats { get { return _attackStats; } }
    public float LastClawTime { get { return _lastClawTime; } set { _lastClawTime = value;}}
    public float LastBeakTime { get { return _lastBeakTime; } set { _lastBeakTime = value;}}
    public float LastSpitTime { get { return _lastSpitTime; } set { _lastSpitTime = value; } }
    public float LastInkBombTime { get { return _lastInkBombTime; } set { _lastInkBombTime = value;}}
    public bool IsGrounded { get { return _isGrounded; } set { _isGrounded = value; } }
    public int HitCount { get { return _hitCount; } set { _hitCount = value; } }
    public bool Animating { get { return _animating; } set { _animating = value; } }
    public bool Spitting { get { return _spitting; } set { _spitting = value; }}
    # endregion


    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    protected override void Start() {
        base.Start();
        _colliderShift = _col.bounds.extents.x;
        _lastClawTime = 0;
        _lastBeakTime = 0;
        _lastInkBombTime = 0;
        _lastSpitTime = Time.time; //bosses have a delay after scene is loaded -- this prevents insta-kills from the spit
        _isGrounded = false; //starts out flying
        _hitCount = 0;

        _behaviorTree = new SelectorNode(new List<Boss3Node> {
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
                new ChargeAction(this),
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
        _clawPosition = new Vector2(transform.position.x, _col.bounds.min.y);
        _distanceToPlayer = Vector2.Distance(_attackPosition, _playerPosition);

        if(!_animating) {
            _behaviorTree.Execute(this); // execute the behavior tree
        }
        //if animating - check if we are charging and should deal damage
        else if (_charging && _chargeCanDamage && _distanceToPlayer < 1.5 && _col.IsTouching(_player.GetComponentInChildren<Collider2D>())) {
            Debug.Log("dealing color damage");
            _player.GetComponent<PlayerHealth>().takeDamage(_attackStats.chargeDamage, _attackStats.chargeColor); //deals damage to player if in contact during the charge
            _chargeCanDamage = false;
        }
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

        Debug.Log("Taking flight");
        _isGrounded = false;
        _animating = true;
        _bossRB.gravityScale = -1;
        while (transform.position.y <= _attackStats.maxAltitude) yield return null;

        Debug.Log("Cruising Altitude");
        _animating = false;
        _bossRB.gravityScale = 0;
        _bossRB.velocity = Vector2.zero; //otherwise it keeps its momemtnum and flots away if player not moving
    }
}
