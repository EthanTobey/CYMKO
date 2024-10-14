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
    private Rigidbody2D _bossRB;
    private SpriteRenderer _bossSprite;
    private Collider2D _col;

    # region State Info
    private Boss1Node _behaviorTree;     // behavior tree for boss actions
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _mouthPosition;     // current position of the boss's mouth (i.e. where it attacks from)
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 _localScale;        // the local scale of the boss transform
    private float _colliderShift;
    private float _lastBiteTime;
    private float _lastSlamTime;
    private bool _slamming = false;
    private float _lastChargeTime;
    private bool _charging = false;
    private bool _animating = false;
    private bool _chargeCanDamage = true;
    #endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _mouthPosition ; } }
    public ScriptableBoss1AttackStats AttackStats { get { return _attackStats; } }
    public int Facing { get { return (int)_localScale.x; } set { _localScale.x = value; } }
    public float LastBiteTime { get { return _lastBiteTime; } set { _lastBiteTime = value; } }
    public float LastSlamTime { get { return _lastSlamTime; } set { _lastSlamTime = value; } }
    public bool Slamming { get { return _slamming; } set { _slamming = value; } }
    public float LastChargeTime { get { return _lastChargeTime; } set { _lastChargeTime = value; } }
    public bool Charging { get { return _charging; } set { _charging = value; }}
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public bool NewCharge { set { _chargeCanDamage = value; } }
    # endregion
    
    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start() {
        _bossRB = GetComponent<Rigidbody2D>();
        _bossSprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _localScale = transform.localScale;
        _colliderShift = _col.bounds.size.x/2;
        _lastBiteTime = 0;
        _lastSlamTime = 0;
        _lastChargeTime = 0;

        _behaviorTree = new SelectorNode(new List<Boss1Node> {
            new SequenceNode(new List<Boss1Node> //claw (i.e. knockback attack) prioritized above basic attack where possible)
            {
                new SlamCondition(this),
                new SlamAction(this)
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
    void Update() {
        _animating = _slamming || _charging;

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _mouthPosition = (Vector2)transform.position + new Vector2(_localScale.x * _colliderShift, -0.2f);
        _distanceToPlayer = Vector2.Distance(_mouthPosition, _playerPosition);

        if (!_animating)
            _behaviorTree.Execute(this); // execute the behavior tree if not currently executing slam or charge

        //NOTE: this is where the charge attack deals its damage - FIX LATER?
        else if (_charging && _chargeCanDamage && _distanceToPlayer < 1 && _col.IsTouching(_player.GetComponent<Collider2D>())) {
            _player.GetComponent<PlayerHealth>().takeDamage(_attackStats.damage[2], _attackStats.chargeColor); //deals damage to player if in contact during the charge
            _chargeCanDamage = false;
        }
    }
}
