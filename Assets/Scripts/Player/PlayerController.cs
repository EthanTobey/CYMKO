using System;
using System.Collections;
using TMPro.Examples;
using UnityEngine;

/*  Description: A class to control the movement of the player. 
                Computes actions like collisions, running, jumping, and gravity  
    Dependencies: 
                ScriptableMoveStats: provides input for movement statistic values
                Rigidbody2D: used for applying physics and movement velocities
                CapsuleCollider2D: used for collisions
*/


[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour, IPlayerController
{
    [SerializeField] private ScriptableMoveStats _stats;    //values for movement                                                  
    private Rigidbody2D _rb;                                //rigidbody component for movement
    private CapsuleCollider2D _col;                         //collider
    private FrameInput _frameInput;                         //gets input from keybinds
    private Vector2 _frameVelocity;                         //current velocity
    private bool _cachedQueryStartInColliders;
    private PlayerColor _color;
    //private float _scrollCooldown = 0.05f; //could prevent uncontrollable scroll (for mouse scroll wheels without clear detents or trackpads)
    //private float _lastScrollRead = -1f; //with the above -- this is annoying with detented scroll wheels though, so maybe those people just can't use the scroll wheel
    private float lastMeleeAttack = -1f;
    private float _meleeInterval = 0.5f;
    private PlayerHealth _health;
    private FollowController _followCam; //camera script controller, used to pan the camera when "looking down" or up
    [SerializeField] private AudioClip _runningSFX;
    [SerializeField] private AudioClip _landingSFX;
    [SerializeField] private AudioClip _jumpSFX;



    #region Interface

    public Vector2 FrameInput => _frameInput.Move;
    public event Action<bool, float> GroundedChanged;
    public event Action Jumped;
    public event Action Fall;

    #endregion

    #region _movementControls
    private string HorzAxis;
    private string LookAxis;
    #endregion

    private float _time;
    public bool _isDashing = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        _color = GetComponent<PlayerColor>();
        _health = GetComponent<PlayerHealth>();
        _followCam = GameObject.Find("WorldCamera/Follow Camera").GetComponent<FollowController>();

        _cachedQueryStartInColliders = Physics2D.queriesStartInColliders;

        SwitchControls();
    }

    public void SwitchControls() { // public call rather than checking every update
        switch (_stats.ControlScheme) {
            case ScriptableMoveStats.controlSchemes.ArrowKeys:
                HorzAxis = "HorizontalArrows";
                LookAxis = "VerticalArrows";
                break;
            case ScriptableMoveStats.controlSchemes.WASD:
                HorzAxis = "HorizontalAD";
                LookAxis = "VerticalWS";
                break;
        }
    }

    private void Update() {
        if(_isDashing || !_health.alive) //prevents player from executing any other input while animating
            return;

        _time += Time.deltaTime;
        GatherInput();
    }

    private void GatherInput() {
        //Can add inputs through Project Input Manager OR manually in here
        _frameInput = new FrameInput
        {
            JumpDown = Input.GetKeyDown(_stats.JumpKey),
            JumpHeld = Input.GetKey(_stats.JumpKey),
            Move = _health.alive ? new Vector2(Input.GetAxisRaw(HorzAxis),0) : Vector2.zero,
            Melee = Input.GetKey(_stats.MeleeKey),
            Color = Input.GetKeyDown(_stats.ColorKey),
            Look = Input.GetAxisRaw(LookAxis)
        };

        //if SnapInput is true, inputs from controller will be rounded to nearest integer
        // - this prevents varying movement speeds on controller
        if (_stats.SnapInput) {
            _frameInput.Move.x = Mathf.Abs(_frameInput.Move.x) < _stats.HorizontalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.x);
            _frameInput.Look = Mathf.Abs(_frameInput.Look) < _stats.VerticalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Look);
        }

        if (_frameInput.JumpDown) {
            _jumpToConsume = true;
            _timeJumpWasPressed = _time;
        }

        if (_frameInput.Melee && _time - lastMeleeAttack >= _meleeInterval) {
            _color.melee();
            lastMeleeAttack = _time;
        }

        if (_frameInput.Color) {
            _color.colorAttack(_frameInput.Look > 0); // input bool is true if looking/aiming up
        }

        if (_grounded && Math.Abs(_frameInput.Look) > _stats.VerticalDeadZoneThreshold && _followCam) //since _grounded has not yet been updated this will have a 1-frame lag but not that important
            _followCam.Look(_frameInput.Look); // pans camera in look direction

        if (!_stats.SingleColorSwitch) {
            if (Input.GetKeyDown(_stats.CyanKey))
                _color.colorShift(ColorStates.cyan);

            else if (Input.GetKeyDown(_stats.YellowKey))
                _color.colorShift(ColorStates.yellow);

            else if (Input.GetKeyDown(_stats.MagentaKey))
                _color.colorShift(ColorStates.magenta);

            else if (Input.GetKeyDown(_stats.WhiteKey))
                _color.colorShift(ColorStates.white);
                
        } else if ( (_stats.SingleColorSwitch && !_stats.ScrollWheel)
            && Input.GetKeyDown(_stats.ColorCycleKey)) {

            switch (_color.getColor()) {
                case ColorStates.white:
                    _color.colorShift(ColorStates.cyan); break;

                case ColorStates.cyan:
                    _color.colorShift(ColorStates.yellow); break;

                case ColorStates.yellow:
                    _color.colorShift(ColorStates.magenta); break;

                case ColorStates.magenta:
                    _color.colorShift(ColorStates.white); break;
            }
        } else if ((_stats.SingleColorSwitch && _stats.ScrollWheel)
            && Time.timeScale != 0f) {
                //scroll wheel for color shifting
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                 if (scroll > 0) {
                    _color.colorShift(NextEnumValue(_color.getColor()));
                } else if (scroll < 0) {
                    _color.colorShift(PreviousEnumValue(_color.getColor()));
                }
            }

        if (_color.Starting)
            _color.Starting = false;
    }

    // Method to get the next enum value, wrapping around if needed
    private ColorStates NextEnumValue(ColorStates current){
        int next = ((int)current + 1) % System.Enum.GetValues(typeof(ColorStates)).Length;
        return (ColorStates)next;
    }

    // Method to get the previous enum value, wrapping around if needed
    private ColorStates PreviousEnumValue(ColorStates current){
        int prev = ((int)current - 1 + System.Enum.GetValues(typeof(ColorStates)).Length) % System.Enum.GetValues(typeof(ColorStates)).Length;
        return (ColorStates)prev;
    }


    //player movement update loop
    private void FixedUpdate() {
        if (!_health.alive) { 
            _rb.velocity = Vector2.zero;
            return;
        } if(_isDashing) { //prevents player from executing any other input while dashing
            _frameVelocity.y = 0f; //prevents weird momentum persistance after dash when jumping
            return;
        }

        CheckCollisions();

        HandleJump();
        HandleDirection();
        HandleGravity();
        
        ApplyMovement();
        Flip();

 
    }

    #region Collisions
    
    private float _frameLeftGrounded = float.MinValue;
    private bool _grounded = true;

    //checks for collisions between player and environment
    private void CheckCollisions()
    {
        Physics2D.queriesStartInColliders = false;

        // Ground and Ceiling
        bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, _stats.ObstacleLayer);
        bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.up, _stats.GrounderDistance, _stats.ObstacleLayer);

        // Hit a Ceiling
        if (ceilingHit) _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);

        // Landed on the Ground
        if (!_grounded && groundHit)
        {
            _grounded = true;
            _coyoteUsable = true;
            _bufferedJumpUsable = true;
            _endedJumpEarly = false;
            GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
            if (_landingSFX != null)
                SFXManager.instance.playSoundFXClip(_landingSFX, _col.bounds.min + Vector3.right*_col.bounds.extents.x, 0.5f);
        }
        // Left the Ground
        else if (_grounded && !groundHit)
        {
            _grounded = false;
            _frameLeftGrounded = _time;
            GroundedChanged?.Invoke(false, 0);
        }

        Physics2D.queriesStartInColliders = _cachedQueryStartInColliders;
    }

    #endregion
   
    #region Flip 
   private bool _isFacingRight = true;
   //flip player direction helper function

   private void Flip() {
    if(_isFacingRight && Input.GetAxisRaw(HorzAxis) < 0f || !_isFacingRight && Input.GetAxisRaw(HorzAxis) > 0f) {
        Vector3 localScale = transform.localScale;
        _isFacingRight = !_isFacingRight;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
   }

   #endregion

    #region Jumping

    private bool _jumpToConsume;
    private bool _bufferedJumpUsable;
    private bool _endedJumpEarly;
    private bool _coyoteUsable;
    private float _timeJumpWasPressed = -1; //prevents unprompted jumps when _time == 0
    
    private float _bonusJumps = 1; //initialize bonus jumps -- for some reason I cant set it to _stats.bonusJumps

    private bool HasBufferedJump => _bufferedJumpUsable && _time < _timeJumpWasPressed + _stats.JumpBuffer;
    private bool CanUseCoyote => _coyoteUsable && !_grounded && _time < _frameLeftGrounded + _stats.CoyoteTime;

    //manages jump
    private void HandleJump()
    {
        
        if (!_endedJumpEarly && !_grounded && !_frameInput.JumpHeld && _rb.velocity.y > 0) 
            _endedJumpEarly = true;

        if (!_jumpToConsume && !HasBufferedJump) 
            return;

        if (_grounded || CanUseCoyote)  //see Coyote explanation in ScriptableMoveStats if confused
            ExecuteJump();

        _jumpToConsume = false;

        if(_timeJumpWasPressed > 0 && _bonusJumps > 0) { //if still jumping and there is a bonus jump (can double jump)
            _bonusJumps--;                               //decrement # of bonus jumps
            ExecuteJump();                               //execute double jump

            //bonus jumps reset when player is grounded again (go to HandleGravity() function)
        }
    }

    //a helper method for HandleJump to execute jump functionality
    private void ExecuteJump() {
        if (_jumpSFX != null)
            SFXManager.instance.playSoundFXClip(_jumpSFX, _col.bounds.min + Vector3.right * _col.bounds.extents.x, 0.5f);
        _endedJumpEarly = false;
        _timeJumpWasPressed = 0;
        _bufferedJumpUsable = false;
        _coyoteUsable = false;
        _frameVelocity.y = _stats.JumpPower;
        Jumped?.Invoke();
    }

    #endregion

    #region Horizontal

    //handles horizontal movement
    private void HandleDirection()
    {
        if (_frameInput.Move.x == 0)
        {
            var deceleration = _grounded ? _stats.GroundDeceleration : _stats.AirDeceleration;
            _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, _frameInput.Move.x * _stats.MaxSpeed, _stats.Acceleration * Time.fixedDeltaTime);
        }
    }

    #endregion

    #region Gravity

    //handles application of gravity
    private void HandleGravity()
    {
        if (_grounded && _frameVelocity.y <= 0f)
        {
            _bonusJumps = _stats.bonusJumps; //resets bonus jump
            _frameVelocity.y = _stats.GroundingForce;
        }
        else
        {
            var inAirGravity = _stats.FallAcceleration;
            if (_endedJumpEarly && _frameVelocity.y > 0) inAirGravity *= _stats.JumpEndEarlyGravityModifier;
            _frameVelocity.y = Mathf.MoveTowards(_frameVelocity.y, -_stats.MaxFallSpeed, inAirGravity * Time.fixedDeltaTime);
            if (_frameVelocity.y < 0) Fall?.Invoke();
        }
    }

    #endregion

    //applies movement to player
    private void ApplyMovement() => _rb.velocity = _frameVelocity;     //sets velocity of RigidBody component to calculated frameVelocity value

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_stats == null) Debug.LogWarning("Please assign a ScriptableStats asset to the Player Controller's Stats slot", this);
    }
#endif
}

public struct FrameInput
{
    public bool JumpDown;
    public bool JumpHeld;
    public Vector2 Move;
    public bool Melee;
    public bool Color;
    public float Look;
}


//an interface inherited by PlayerController
public interface IPlayerController
{
    public event Action<bool, float> GroundedChanged;

    public event Action Jumped;

    public event Action Fall;
    public Vector2 FrameInput { get; }
}