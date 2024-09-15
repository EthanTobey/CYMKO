using System;
using System.Collections;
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
    [SerializeField] private TrailRenderer tr; // trail renderer to visualize dash mechanic
    [SerializeField] private ScriptableMoveStats _stats;    //values for movement
    private Rigidbody2D _rb;                                //rigidbody component for movement
    private CapsuleCollider2D _col;                         //collider
    private FrameInput _frameInput;                         //gets input from keybinds
    private Vector2 _frameVelocity;                         //current velocity
    private bool _cachedQueryStartInColliders;
    private ColorState _color;

    #region Interface

    public Vector2 FrameInput => _frameInput.Move;
    public event Action<bool, float> GroundedChanged;
    public event Action Jumped;

    #endregion

 

    //dashing variables
    private bool _canDash = true;
    private bool _isDashing;
    private Vector2 _dashingDir;
    //end dashing variables
   
    private float _time;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        _color = GetComponent<ColorState>();

        _cachedQueryStartInColliders = Physics2D.queriesStartInColliders;
    }

    private void Update()
    {
        if(_isDashing) { //prevents player from executing any other input while dashing
            return;
        }

        _time += Time.deltaTime;
        GatherInput();

        if(Input.GetKeyDown(KeyCode.LeftShift) && _canDash) {
            ExecuteDash();
            if(_isDashing) {
                _rb.velocity = _dashingDir.normalized * _stats.dashingPower;
            }

            if(_grounded) {
                _canDash = true;
            }
        }
    }

    private void GatherInput()
    {
        //Can add inputs through Project Input Manager OR manually in here
        _frameInput = new FrameInput
        {
            JumpDown = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.UpArrow),
            JumpHeld = Input.GetButton("Jump") || Input.GetKey(KeyCode.UpArrow),
            Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
            Attack = Input.GetButtonDown("Fire1")
        };

        //if SnapInput is true, inputs from controller will be rounded to nearest integer
        // - this prevents varying movement speeds on controller
        if (_stats.SnapInput)   
        {
            _frameInput.Move.x = Mathf.Abs(_frameInput.Move.x) < _stats.HorizontalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.x);
            _frameInput.Move.y = Mathf.Abs(_frameInput.Move.y) < _stats.VerticalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.y);
        }

        if (_frameInput.JumpDown)
        {
            _jumpToConsume = true;
            _timeJumpWasPressed = _time;
        }

        if (Input.GetButtonDown("Grey")) //idk if this will be how we really implement this but it can be
            _color.colorShift(0);
        else if (Input.GetButtonDown("Cyan"))
            _color.colorShift(1);
        else if (Input.GetButtonDown("Yellow"))
            _color.colorShift(2);
        else if (Input.GetButtonDown("Magenta"))
            _color.colorShift(3);

        if (_frameInput.Attack)
            _color.attack(_frameInput.Move.x);
    }


    //player movement update loop
    private void FixedUpdate()
    {
        if(_isDashing) { //prevents player from executing any other input while dashing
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
    private bool _grounded;

    //checks for collisions between player and environment
    private void CheckCollisions()
    {
        Physics2D.queriesStartInColliders = false;

        // Ground and Ceiling
        bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
        bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.up, _stats.GrounderDistance, ~_stats.PlayerLayer);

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
    if(_isFacingRight && Input.GetAxisRaw("Horizontal") < 0f || !_isFacingRight && Input.GetAxisRaw("Horizontal") > 0f) {
        Vector3 localScale = transform.localScale;
        _isFacingRight = !_isFacingRight;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
   }

   #endregion
    
    
    #region Dashing

    private void ExecuteDash() { // function to execute dash
        _canDash = false;                                                                           //sets candash to false so player cant spam
        _isDashing = true;                                                                          //sets current dashing state to true
         tr.emitting = true;                                                                        //enable trail renderer to visualize dash
         _dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));  //gets the dashing direction, CHANGE Y VALUE TO 0 FOR HORIZONTAL ONLY DASH
         if(_dashingDir == Vector2.zero) {                                                        //if no input detected by user, find current direction the player is facing
            _dashingDir = new Vector2(transform.localScale.x, 0);
         }
        
        _rb.velocity = new Vector2(transform.localScale.x * _stats.dashingPower, 0f);             //dash
       StartCoroutine(StopDash()); 
       
    }

    private IEnumerator StopDash() {
        yield return new WaitForSeconds(_stats.dashingTime);        //wait for dash to finish
        tr.emitting = false;                                        //turn off trail
        _isDashing = false;                                         //set current dashing state to false
        yield return new WaitForSeconds(_stats.dashingCooldown);    //enable cool down
        _canDash = true;                                            // set candash to true after cooldown finish
    }

    #endregion

    #region Jumping

    private bool _jumpToConsume;
    private bool _bufferedJumpUsable;
    private bool _endedJumpEarly;
    private bool _coyoteUsable;
    private float _timeJumpWasPressed;
    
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
    private void ExecuteJump()
    {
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
    public bool Attack;
}


//an interface inherited by PlayerController
public interface IPlayerController
{
    public event Action<bool, float> GroundedChanged;

    public event Action Jumped;
    public Vector2 FrameInput { get; }
}
