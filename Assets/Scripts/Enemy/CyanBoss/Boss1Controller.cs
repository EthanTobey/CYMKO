using UnityEngine;
using System.Collections.Generic;
using BossAI;

using static BossAI.BossNode;

/// <summary>
/// Controls the behavior of the boss in the game.
/// </summary>
public class Boss1Controller : MonoBehaviour
{
    [SerializeField] private GameObject _player;                        // player reference for distance checks
    [SerializeField] private ScriptableBoss1Stats _stats;               // boss stats data
    [SerializeField] private ScriptableBoss1AttackStats _attackStats;   // attack stats data

    private BossNode _behaviorTree;     // behavior tree for boss actions
    private Vector3 _playerPosition;    // current position of the player
    private Vector3 _bossPosition;      // current position of the boss
    private float _distanceToPlayer;    // distance from the boss to the player

    // returns the player game object
    public GameObject GetPlayer() { return _player; }

    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start()
    {
        _behaviorTree = new SelectorNode(new List<BossNode>
        {
            // this is where the behavior tree will live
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
