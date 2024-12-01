using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractBossController : MonoBehaviour {
    [SerializeField] protected GameObject _player;                        // player reference for distance checks
    protected Rigidbody2D _bossRB;
    protected SpriteRenderer _bossSprite;
    protected Collider2D _col;

    # region State Info
    protected Vector2 _playerPosition;    // current position of the player
    protected Vector2 _attackPosition;     // current position of the boss's mouth (i.e. where it attacks from)
    protected float _distanceToPlayer;    // distance from the boss to the player
    protected int _localScaleX;        // the local x-scale of the boss transform -- should always be +/- 1
    protected float _colliderShift;
    protected float _lastChargeTime;
    protected bool _charging = false;
    protected bool _animating = false;
    protected bool _chargeCanDamage = false;  //charge will set this to true once started
    protected bool _controllingPlayer = false; // used to track cc over the player to disable when it dies if necessary
    private Animator _animator;
    #endregion

    # region Accessors
    public GameObject Player { get { return _player; } }
    public Collider2D BossCol { get { return _col; } }
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 AttackPosition { get { return _attackPosition; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public Animator Animator { get { return _animator; } set { _animator = value; } }
    public int Facing { get { return _localScaleX; } set { _localScaleX = value; } }
    public float LastChargeTime { get { return _lastChargeTime; } set { _lastChargeTime = value; } }
    public bool Animating { get { return _animating; } set { _animating = value; }}
    public bool Charging { get { return _charging; } set { _charging = value; }}
    public bool NewCharge { get { return _chargeCanDamage; } set { _chargeCanDamage = value; } }
    public bool ControllingPlayer { get { return _controllingPlayer; } set { _controllingPlayer = value; } }
    # endregion
    
    /// <summary>
    /// Initializes the behavior tree on start.
    /// </summary>
    protected virtual void Start() {
        _bossRB = GetComponent<Rigidbody2D>();
        _bossSprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        _col = GetComponent<Collider2D>();
        _localScaleX = (int)transform.localScale.x;
        _lastChargeTime = 0;
    }
}
