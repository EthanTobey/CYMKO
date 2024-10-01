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
    private Vector3 _playerPosition;    // current position of the player
    private Vector3 _bossPosition;      // current position of the boss
    private float _distanceToPlayer;    // distance from the boss to the player

    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start()
    {
        _behaviorTree = new SelectorNode(new List<BossNode>
        {
            new SequenceNode(new List<BossNode>
            {
                new BiteCondition(this),
                new BiteAction(this)
            }),
            new SequenceNode(new List<BossNode>
            {
                new ClawCondition(this),
                new ClawAction(this)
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
        _bossPosition = transform.position;
        _distanceToPlayer = Vector3.Distance(_bossPosition, _playerPosition);

        // execute the behavior tree
        _behaviorTree.Execute(this);
    }
}
