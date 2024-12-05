using UnityEngine;


[CreateAssetMenu(menuName = "Player/PlayerMoveStats")]
public class ScriptableMoveStats : ScriptableObject {
    #region Interactions
    [Header("LAYERS")] 
    [Tooltip("Set this to the layer your player is on")]
    public LayerMask PlayerLayer;
    [Tooltip("Set this to the layer for jump/physics collisions")]
    public LayerMask ObstacleLayer;
    #endregion

    #region Controls
    [Header("INPUT")] 
    [Tooltip("Makes all Input snap to an integer. Prevents gamepads from walking slowly. Recommended value is true to ensure gamepad/keybaord parity.")]
    public bool SnapInput = true;

    [Tooltip("Minimum input required before you mount a ladder or climb a ledge. Avoids unwanted climbing using controllers"), Range(0.01f, 0.99f)]
    public float VerticalDeadZoneThreshold = 0.3f;

    [Tooltip("Minimum input required before a left or right is recognized. Avoids drifting with sticky controllers"), Range(0.01f, 0.99f)]
    public float HorizontalDeadZoneThreshold = 0.1f;

    [Tooltip("Primary movement controls, the option not chosen will be the aim controls")]
    public enum controlSchemes { ArrowKeys, WASD };
    public controlSchemes ControlScheme = controlSchemes.ArrowKeys;

    [Tooltip("Melee attack button")]
    public KeyCode MeleeKey = KeyCode.Q;

    [Tooltip("Color/Special attack button")]
    public KeyCode ColorKey = KeyCode.E;

    [Tooltip("Jump button")]
    public KeyCode JumpKey = KeyCode.Space;

    [Tooltip("Whether the color switch mechanic cycles on a single key or individual keys for each color")]
    public bool SingleColorSwitch = false;
    public bool ScrollWheel = false;

    [Tooltip("Single color switch button (If Single Color Switch is true)")]
    public KeyCode ColorCycleKey = KeyCode.T;

    [Tooltip("Button to select the first color (Cyan)")]
    public KeyCode CyanKey = KeyCode.Alpha1;

    [Tooltip("Button to select the second color (Yellow)")]
    public KeyCode YellowKey = KeyCode.Alpha2;

    [Tooltip("Button to select the first color (Magenta)")]
    public KeyCode MagentaKey = KeyCode.Alpha3;

    [Tooltip("Button to select noncolored (Greyscale)")]
    public KeyCode WhiteKey = KeyCode.Tab;
    #endregion

    #region Movement
    [Header("MOVEMENT")] 
    [Tooltip("The top horizontal movement speed")]
    public float MaxSpeed = 12;

    [Tooltip("The player's capacity to gain horizontal speed")]
    public float Acceleration = 80;

    [Tooltip("Deceleration on ground after stopping horizontal move input")]
    public float GroundDeceleration = 60;

    [Tooltip("Deceleration in air only after stopping input mid-air")]
    public float AirDeceleration = 30;

    [Tooltip("A constant downward force applied while grounded. Helps on slopes"), Range(0f, -10f)]
    public float GroundingForce = -1.5f;

    [Tooltip("The detection distance for grounding and roof detection"), Range(0f, 0.5f)]
    public float GrounderDistance = 0.05f;
    #endregion

    #region Jump Physics
    [Header("JUMP")] 
    [Tooltip("The immediate velocity applied when jumping")]
    public float JumpPower = 25;

    [Tooltip("maximum number of extra jumps")]
    public float bonusJumps = 1;

    [Tooltip("The maximum vertical movement speed")]
    public float MaxFallSpeed = 25;

    [Tooltip("The player's capacity to gain fall speed. a.k.a. In Air Gravity")]
    public float FallAcceleration = 90;

    [Tooltip("The gravity multiplier added when jump is released early")]
    public float JumpEndEarlyGravityModifier = 1;

    [Tooltip("The time before coyote jump becomes unusable. Coyote jump allows jump to execute even after leaving a ledge")]
    public float CoyoteTime = .15f;

    [Tooltip("The amount of time we buffer a jump. This allows jump input before actually hitting the ground")]
    public float JumpBuffer = .2f;
    #endregion
}
