using UnityEngine;
using System.Collections.Generic;
using Boss2AI;

using static Boss2SequenceManager.Boss2Sequences;
using static Boss2AI.Boss2Node;

/// <summary>
/// Controls the behavior of the yellow boss in the game.
/// </summary>
public class Boss2Controller : AbstractBossController {

    [SerializeField] private ScriptableBoss2AttackStats _attackStats;   // attack stats data
    [SerializeField] private Boss2SegmentController _segmentController;     // reference ot the segment controller for grabbing body state info

    # region State Info
    private Boss2Node _behaviorTree;    // behavior tree for boss actions
    private Vector2 _tailPosition;      //current position of boss's tail tip
    private float _lastBiteTime;
    private float _lastSpitTime;
    private bool _spitting = false;             //to stop the snake while spitting for a rearing animation
    private float _lastWhipTime;
    private bool _isTurning; // tracks if the boss is currently turning around
    # endregion

    # region Accessors
    public Vector2 HeadPosition { get { return _attackPosition ; } set { _attackPosition = value; }}
    public float ColliderShift { get { return _colliderShift; } }
    public Vector2 TailPosition { get { return _tailPosition ; } }
    public ScriptableBoss2AttackStats AttackStats { get { return _attackStats; } }
    public float LastBiteTime { get { return _lastBiteTime; } set { _lastBiteTime = value;}}
    public float LastSpitTime { get { return _lastSpitTime; } set { _lastSpitTime = value;}}
    public float LastWhipTime { get { return _lastWhipTime; } set { _lastWhipTime = value;}}
    public bool Spitting { get { return _spitting; } set { _spitting = value; }}
    public bool IsTurning { get { return _isTurning; } set { _isTurning = value; } }
    # endregion


    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    protected override void Start() {
        base.Start();
        _colliderShift = _col.bounds.extents.x;
        _lastBiteTime = 0;
        _lastSpitTime = 0;
        _lastWhipTime = 0;

        _behaviorTree = new SelectorNode(new List<Boss2Node>
        {
            new SequenceNode(new List<Boss2Node>
            {
               new TurnCondition(this),
               new TurnAction(this)
            }),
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
               new ChargeCondition(this),
               new ChargeAction(this)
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
        _animating = _charging || _spitting;   //if we are animating charge or spit, don't do next action

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _attackPosition = (Vector2)transform.position + new Vector2(_localScaleX * _colliderShift, 0);
        _tailPosition = (Vector2)transform.position - new Vector2(_localScaleX * _colliderShift, 0);
        _distanceToPlayer = Vector2.Distance(_attackPosition, _playerPosition);

        if (!_animating) {
            // execute the behavior tree
            _behaviorTree.Execute(this);
        }
        //if animating, check if we are charging and should deal charge damage
        else if (_charging && _chargeCanDamage && _distanceToPlayer < 1.5 && _col.IsTouching(_player.GetComponent<Collider2D>())) {
            Debug.Log("dealing color damage");
            _player.GetComponent<PlayerHealth>().takeDamage(_attackStats.chargeDamage, _attackStats.chargeColor); //deals damage to player if in contact during the charge
            _chargeCanDamage = false;
        }
    }
}
