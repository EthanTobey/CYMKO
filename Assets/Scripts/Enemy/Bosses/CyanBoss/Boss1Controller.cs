using UnityEngine;
using System.Collections.Generic;
using Boss1AI;

using static Boss1ColorState.Boss1Color;
using static Boss1AI.Boss1Node;
using System;

/// <summary>
/// Controls the behavior of the cyan boss in the game.
/// </summary>
public class Boss1Controller : AbstractBossController {


    [SerializeField] private ScriptableBoss1AttackStats _attackStats;   // attack stats data
    [SerializeField] public TrailRenderer tr;

    # region State Info
    private Boss1Node _behaviorTree;     // behavior tree for boss actions
    private float _lastBiteTime;
    private float _lastSlamTime;
    private bool _biting = false;
    private bool _slamming = false;
    private bool _playerOnBackLongEnough = false;
    private Vector2 _tailPosition;
    private Vector2 _backTopPosition;
    #endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _attackPosition ; } }
    public Vector2 TailPosition { get { return _tailPosition ; } }
    public Vector2 BossTopPosition { get { return _backTopPosition ; } }
    public ScriptableBoss1AttackStats AttackStats { get { return _attackStats; } }
    public float LastBiteTime { get { return _lastBiteTime; } set { _lastBiteTime = value; } }
    public float LastSlamTime { get { return _lastSlamTime; } set { _lastSlamTime = value; } }
    public bool Slamming { get { return _slamming; } set { _slamming = value; } }
    public bool Biting { get { return _biting; } set { _biting = value; } }
    public bool PlayerOnBackLongEnough { get { return _playerOnBackLongEnough; } set { _playerOnBackLongEnough = value; } }

    # endregion
    
    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    protected override void Start() {
        base.Start();
        _colliderShift = _col.bounds.extents.x;
        _lastBiteTime = 0;
        _lastSlamTime = 0;

        _behaviorTree = new SelectorNode(new List<Boss1Node> {
            new SequenceNode(new List<Boss1Node>
            {
                new PlayerOnBackCondition(this),
                new ChargeAction(this, false)   //false to not do windup
            }),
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
               new ChargeAction(this, true)  //true to do windup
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
        _animating = _biting || _slamming || _charging;

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _attackPosition = (Vector2)transform.position + new Vector2(_localScaleX * _colliderShift, -0.2f);
        _tailPosition = (Vector2)transform.position - new Vector2(_localScaleX * _colliderShift, -0.2f);
        _backTopPosition = (Vector2)transform.position + new Vector2(0, transform.localScale.y * _col.bounds.extents.y + 0.55f);  
        _distanceToPlayer = Vector2.Distance(_attackPosition, _playerPosition);

        if (!_animating)
            _behaviorTree.Execute(this); // execute the behavior tree if not currently executing slam or charge
    }
}
