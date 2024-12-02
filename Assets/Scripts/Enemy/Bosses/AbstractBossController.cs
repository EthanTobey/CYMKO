using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractBossController : MonoBehaviour {
    [SerializeField] protected GameObject _player;                        // player reference for distance checks
    protected Rigidbody2D _bossRB;
    protected SpriteRenderer _bossSprite;
    protected CapsuleCollider2D _col;
    private Animator _animator;
    private TrailRenderer _tr;

    #region State Info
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
    #endregion

    # region Accessors
    public GameObject Player { get { return _player; } }
    public CapsuleCollider2D BossCol { get { return _col; } }
    public Vector2 PlayerPosition { get { return _playerPosition; } }
    public Vector2 AttackPosition { get { return _attackPosition; } }
    public float DistanceToPlayer { get { return _distanceToPlayer; } }
    public Rigidbody2D BossRB { get { return _bossRB; } }
    public SpriteRenderer BossSprite { get { return _bossSprite; } }
    public Animator BossAnimator { get { return _animator; } }
    public TrailRenderer TR { get { return _tr; } }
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
    protected void Awake() { //runs before derived start methods -- initializes some variables (namely _tr) to be used in other start methods
        _bossRB = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        _animator = transform.Find("Sprite").GetComponent<Animator>();
        _tr = _animator.GetComponent<TrailRenderer>();
        _bossSprite = _animator.GetComponent<SpriteRenderer>();
        _localScaleX = (int)transform.localScale.x;
        _lastChargeTime = 0;
    }
}
