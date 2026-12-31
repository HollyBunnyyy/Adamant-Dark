using UnityEngine;

[RequireComponent(typeof(PlayerStateMachine))]
public class PlayerController : PawnController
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

    [Header("Player Settings")]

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

    protected override void Reset()
    {
        base.Reset();

        _stateMachine = GetComponent<PlayerStateMachine>();
    }

    protected override void Start()
    {
        base.Start();

        _stateMachine = GetComponent<PlayerStateMachine>();

        // Initialize the state machine with our player context (this) and set the intial state.
        _stateMachine.SetState(new PlayerStates.PlayerWalkState(_stateMachine, this));
    }

    /// <summary>
    /// Returns the player's input direction relative to the camera's rotation.
    /// </summary>
    public Vector3 GetInputDirection()
    {
        return Quaternion.Euler(0, _camera.transform.eulerAngles.y, 0) * _inputManager.MovementAxis;
    }

    public virtual void MoveTowards(Vector3 direction)
    {
        base.MoveTowards(direction, _movementSpeed, _movementFriction);
    }

    public virtual void Jump(float force)
    {
        //sqrt jump formula commonly used in fps game; sqrt(2.0f * height * gravity)
        Rigidbody.AddForce(Vector3.up * Mathf.Sqrt(2.0f * force * Gravity), ForceMode.Impulse);
    }

    public virtual void Jump()
    {
        Jump(_jumpForce);
    }
}
