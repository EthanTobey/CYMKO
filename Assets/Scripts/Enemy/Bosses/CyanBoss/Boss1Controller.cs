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

    # region State Info
    private Boss1Node _behaviorTree;     // behavior tree for boss actions
    private float _lastBiteTime;
    private float _lastSlamTime;
    private bool _slamming = false;
    #endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _attackPosition ; } }
    public ScriptableBoss1AttackStats AttackStats { get { return _attackStats; } }
    public float LastBiteTime { get { return _lastBiteTime; } set { _lastBiteTime = value; } }
    public float LastSlamTime { get { return _lastSlamTime; } set { _lastSlamTime = value; } }
    public bool Slamming { get { return _slamming; } set { _slamming = value; } }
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
        _attackPosition = (Vector2)transform.position + new Vector2(_localScaleX * _colliderShift, -0.2f);
        _distanceToPlayer = Vector2.Distance(_attackPosition, _playerPosition);

        if (!_animating)
            _behaviorTree.Execute(this); // execute the behavior tree if not currently executing slam or charge

        else if (_charging && _chargeCanDamage && _distanceToPlayer < 1 && _col.IsTouching(_player.GetComponent<Collider2D>())) {
            _player.GetComponent<PlayerHealth>().takeDamage(_attackStats.chargeDamage, _attackStats.chargeColor); //deals color damage to player if in contact during the charge
            _chargeCanDamage = false;
        }
    }
}
