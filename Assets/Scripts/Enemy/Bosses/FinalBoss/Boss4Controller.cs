using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Boss4AI;

using static Boss4SequenceManager.Boss4Sequences;
using static Boss4AI.Boss4Node;
using Boss4SequenceManager;

/// <summary>
/// Controls the behavior of the yellow boss in the game.
/// </summary>
public class Boss4Controller : MonoBehaviour {
    [SerializeField] private GameObject _player;                            // player reference for distance checks
    [SerializeField] private ScriptableBoss4AttackStats _attackStats;       // attack stats data
    [SerializeField] private GameObject _patrolLeftBound;
    [SerializeField] private GameObject _patrolRightBound;
    private Rigidbody2D _bossRB;
    private SpriteRenderer _bossSprite;
    private Collider2D _col;

    # region State Info
    private Boss4Node _behaviorTree;    // behavior tree for boss actions
    private Boss4Color _colorState;     // color state for boss attacks
    private Vector2 _playerPosition;    // current position of the player
    private Vector2 _blasterPosition;     // current position of the boss's blaster, may need two depending on sprite/animations
    private float _distanceToPlayer;    // distance from the boss to the player
    private Vector2 _localScale;        // the local scale of the boss transform
    private float _colliderShift;
    private float _lastSlashTime;
    private float _lastSpitTime;
    private float _lastChargeTime;
    private float _lastSummonTime;
    private float _lastRainTime;
    private bool _isGrounded;
    private bool _charging = false;
    private bool _spitting = false;  //to stop the boss movement while spitting
    private bool _raining = false;
    private bool _animating = false;
    private bool _chargeCanDamage = false;  //charge will set this to true once started
    private float _lastBombTime;
    private float _lastColorSwitch;
    private float _colorSwitchCooldown;
    private float _lastTakeoff;
    private float _takeoffCooldown;
    private Color _bossVisibleColor;    //right now just for charge flashing, may remove later if nothing else uses it
    # endregion

    # region Accessors
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 WeaponPosition { get { return _blasterPosition; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public ScriptableBoss4AttackStats AttackStats { get { return _attackStats; } }
    public int Facing { get { return (int)(_localScale.x); } set { _localScale.x = value; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public float LastSlashTime { get { return _lastSlashTime; } set { _lastSlashTime = value; } }
    public float LastSpitTime { get { return _lastSpitTime; } set { _lastSpitTime = value; } }
    public float LastBombTime { get { return _lastBombTime; } set { _lastBombTime = value; } }
    public float LastChargeTime { get { return _lastChargeTime; } set { _lastChargeTime = value; } }
    public float LastSummonTime { get { return _lastSummonTime; } set { _lastSummonTime = value; } }
    public float LastRainTime { get { return _lastRainTime; } set { _lastRainTime = value; } }
    public bool IsGrounded { get { return _isGrounded; } set { _isGrounded = value; } }
    public bool Charging { get { return _charging; } set { _charging = value; } }
    public bool Spitting { get { return _spitting; } set { _spitting = value; }}
    public bool NewCharge { set { _chargeCanDamage = value; } }
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public Boss4Color ColorState { get { return _colorState; } }
    public float LastColorSwitch { get { return _lastColorSwitch; } set { _lastColorSwitch = value; } }
    public float ColorSwitchCooldown { get { return _colorSwitchCooldown; } set { _colorSwitchCooldown = value; } }
    public Color VisibleColor { get { return _bossVisibleColor; } set { _bossVisibleColor = value; } }
    public bool Raining { get { return _raining; } set { _raining = value; } }
    public GameObject PatrolLeftBound {get {return _patrolLeftBound; } set { _patrolLeftBound = value; }}
    public GameObject PatrolRightBound {get {return _patrolRightBound; } set { _patrolRightBound = value; }}

    # endregion


    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    void Start() {
        _bossRB = GetComponent<Rigidbody2D>();
        _bossSprite = GetComponentInChildren<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _colorState = GetComponent<Boss4Color>();
        _localScale = transform.localScale;
        _colliderShift = _col.bounds.size.x/2 + _col.offset.x;
        _lastSlashTime = 0;
        _lastSpitTime = 0;
        _lastBombTime = 0;
        _lastColorSwitch = 0;
        _colorSwitchCooldown = _attackStats.initialColorCooldown;
        _takeoffCooldown = _attackStats.initialTakeoffCooldown;

        _behaviorTree = new SelectorNode(new List<Boss4Node> {
            new SequenceNode(new List<Boss4Node> {
                new SwitchColorCondition(this),
                new SwitchColorAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
                new SlashCondition(this),
                new SlashAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
               new InkSpitCondition(this),
               new InkSpitAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
                new BombLobCondition(this),
                new BombLobAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
               new ChargeCondition(this),
               new ChargeAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
                new SummoningCondition(this),
                new SummonningAction(this)
            }),
            new SequenceNode(new List<Boss4Node> {
                new SkyBeamCondition(this),
                new SkyBeamAction(this)
            }),
            new SequenceNode(new List<Boss4Node>  {
                new ProjectileRainCondition(this),
                new ProjectileRainAction(this)
            }),
            new SequenceNode(new List<Boss4Node>  {
                new PursuitCondition(this),
                new PursuitAction(this)
            })
        });
    }

    /// <summary>
    /// Updates the boss' state.
    /// </summary>
    void Update() {

        // handle takeoff
        if (Time.time >= _lastTakeoff + _takeoffCooldown && Random.Range(0f, 1f) < _attackStats.takeoffChance) StartCoroutine(Takeoff());

        _animating = _charging || _spitting || _raining;   //if we are animating an attack, don't do next action

        // update positions and calculate distance to the player
        _playerPosition = _player.transform.position;
        _blasterPosition = (Vector2)transform.position + new Vector2(_localScale.x*_colliderShift, -0.1f);
        _distanceToPlayer = Vector2.Distance(_blasterPosition, _playerPosition);

        if (!_animating) {
            // execute the behavior tree
            _behaviorTree.Execute(this);
        }
        //if animating, check if we are charging and should deal charge damage
        else if (_charging && _chargeCanDamage && _distanceToPlayer < 1.5 && _col.IsTouching(_player.GetComponent<Collider2D>())) 
        {
            _player.GetComponent<PlayerHealth>().takeDamage(_attackStats.chargeDamage, _colorState.getColor()); //deals damage to player if in contact during the charge
            _chargeCanDamage = false;
        }
    }

    public IEnumerator Takeoff() 
    {
        _lastTakeoff = Time.time;
        _takeoffCooldown = Random.Range(_attackStats.minTakeoffCooldown, _attackStats.maxTakeoffCooldown);

        Debug.Log("Going Up");
        _animating = true;
        _bossRB.gravityScale = -5.0f;
        while (WeaponPosition.y < _attackStats.maxAltitude) yield return null;

        Debug.Log("Floating");
        _isGrounded = false;
        _animating = false;
        _bossRB.gravityScale = 0f;
        yield return new WaitForSeconds(_attackStats.flightTime);

        Debug.Log("Going Down");
        _animating = true;
        _bossRB.gravityScale = 5.0f;
        while (!Boss4Sequences.IsGrounded(this)) yield return null;

        Debug.Log("Landed");
        _animating = false;
        _isGrounded = true;
        _bossRB.gravityScale = 0.0f;
        _bossRB.velocity = Vector2.zero;
    }
}
