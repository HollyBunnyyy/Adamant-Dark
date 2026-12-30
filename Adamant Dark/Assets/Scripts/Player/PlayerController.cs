using UnityEngine;

// TODO : clean this shit up, make it more modular and abstract the state machine and motor into their own components.

[RequireComponent(typeof(PlayerStateMachine), typeof(Motor))]
public class PlayerController : Pawn
{
    [Header("Components")]

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private InputManager _inputManager;
    public InputManager InputManager
    {
        get { return _inputManager; }
    }

    [SerializeField]
    private PlayerStateMachine _stateMachine;
    public PlayerStateMachine StateMachine
    {
        get { return _stateMachine; }
    }

    private Motor _motor;

    [Header("Settings")]

    [SerializeField]
    [Min(0.01f)]
    private float _height = 0.5f;
    public float Height
    {
        get { return _height; }
    }

    [SerializeField]
    private float _gravity = 24.0f;
    public float Gravity
    {
        get { return _gravity; }
    }

    [SerializeField]
    private float _maxFallSpeed = 40.0f;
    public float MaxFallingSpeed
    {
        get { return _maxFallSpeed; }
    }

    [SerializeField]
    [Min(0.0f)]
    private float _movementSpeed = 5.0f;
    public float MovementSpeed
    {
        get { return _movementSpeed; }
    }

    [SerializeField]
    private float _movementFriction = 24.0f;
    public float MovementFriction
    {
        get { return _movementFriction; }
    }

    [SerializeField]
    private float _jumpForce = 1.0f;

    /// <summary>
    /// The hit info of the downwards-raycast or "feet" of the player.
    /// </summary>
    private RaycastHit _groundInfo;
    /// <inheritdoc cref="_groundInfo"/>
    public RaycastHit GroundInfo
    {
        get { return _groundInfo; }
    }

    // This offsets the raycast upwards into the collider of the player by the specified amount.
    // If we don't have padding and the player is exactly 0 units away from the "ground", the raycast will shoot through the ground and return no collider. Padding prevents this.
    private float _raycastPadding = 0.2f;

    /// <summary>
    /// Returns whether the Pawn is actively on the ground or not.
    /// </summary>
    public bool IsGrounded
    {
        get { return _groundInfo.collider && (_groundInfo.distance <= (Height + _raycastPadding)) && Gravity > 0.0f; }
    }

    public bool UseGravity = true;

    protected override void Reset()
    {
        base.Reset();

        _motor = GetComponent<Motor>();
        _stateMachine = GetComponent<PlayerStateMachine>();
    }

    protected virtual void Start()
    {
        _motor = GetComponent<Motor>();
        _stateMachine = GetComponent<PlayerStateMachine>();

        // Initialize the state machine with our player context (this) and set the intial state.
        _stateMachine.SetState(new PlayerStates.PlayerWalkState(_stateMachine, this));
    }

    protected virtual void Update()
    {
        // Raycasting in Update is generally more expensive than in FixedUpdate, but we want to check if the player is grounded every frame for better responsiveness.
        Physics.Raycast(transform.position + (Vector3.up * _raycastPadding), Vector3.down, out _groundInfo, 100.0f);

        if (IsGrounded is true)
        { 
            transform.position = GroundInfo.point + Vector3.up * Height;
        }

        Debug.DrawRay(transform.position + (Vector3.up * _raycastPadding), Vector3.down * _groundInfo.distance, Color.red);
    }

    protected virtual void FixedUpdate()
    {
        if (IsGrounded is false && UseGravity is true)
        {
            Rigidbody.AddForce(Vector3.down * Gravity, ForceMode.Acceleration);
            Rigidbody.linearVelocity = Vector3.ClampMagnitude(Rigidbody.linearVelocity, MaxFallingSpeed);
        }
    }

    /// <summary>
    /// Returns the player's input direction relative to the camera's rotation.
    /// </summary>
    public Vector3 GetInputDirection()
    {
        return Quaternion.Euler(0, _camera.transform.eulerAngles.y, 0) * _inputManager.MovementAxis;
    }

    /// <summary>
    /// Moves the player in the given direction by the given speed and friction amount.
    /// </summary>
    public void MoveTowards(Vector3 direction, float speed, float friction)
    {
        _motor.MoveTowards(direction, speed, friction);
    }

    /// <summary>
    /// Moves the player towards the given direction.
    /// </summary>
    public void MoveTowards(Vector3 direction)
    {
        MoveTowards(direction, MovementSpeed, MovementFriction);
    }

    public void Jump(float force)
    {
        //sqrt jump formula commonly used in fps game; sqrt(2.0f * height * gravity)
        Rigidbody.AddForce(Vector3.up * Mathf.Sqrt(2.0f * force * Gravity), ForceMode.Impulse);
    }

    public void Jump()
    {
        Jump(_jumpForce);
    }
}
