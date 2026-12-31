using UnityEngine;

[RequireComponent(typeof(Motor))]
public class PawnController : Pawn
{
    private Motor _motor;

    [Header("Pawn Settings")]

    [SerializeField]
    [Min(0.01f)]
    private float _height = 0.5f;
    public float Height
    {
        get { return _height; }
    }

    [SerializeField]
    [Min(0.05f)]
    private float _stepHeight = 0.4f;
    public float StepHeight
    {
        get { return _stepHeight; }
    }

    [SerializeField]
    private float _gravity = 24.0f;
    public float Gravity
    {
        get { return _gravity; }
    }

    [SerializeField]
    private float _maxFallingSpeed = 40.0f;
    public float MaxFallingSpeed
    {
        get { return _maxFallingSpeed; }
    }

    /// <summary>
    /// Specifies whether to apply a downwards gravity or not.
    /// </summary>
    public bool UseGravity = true;

    /// <summary>
    /// Specifies whether the pawn should actively snap it's position to the ground.
    /// </summary>
    public bool SnapToGround = true;

    /// <summary>
    /// Returns whether the Pawn is actively on the ground or not.
    /// </summary>
    private bool _isGrounded;
    public bool IsGrounded 
    {
        get { return _isGrounded; }
    }

    /// <summary>
    /// The hit info of the downwards-raycast.
    /// </summary>
    private RaycastHit _groundInfo;
    /// <inheritdoc cref="_groundInfo"/>
    public RaycastHit GroundInfo
    {
        get { return _groundInfo; }
    }

    // This offsets the raycast upwards into the collider of the player by the specified amount.
    // If we don't have padding and the player is exactly 0 units away from the "ground", the raycast will shoot through the ground and return no collider. Padding prevents this.
    private readonly float _raycastPadding = 0.2f;
    private float _targetHeight;

    protected override void Reset()
    {
        base.Reset();

        _motor = GetComponent<Motor>();
    }

    protected virtual void Start()
    {
        _motor = GetComponent<Motor>();
    }

    // A little messy, I'll come back and clean it up later - serves the purpose of bug squashing for now.
    protected virtual void Update()
    {
        // The raycast padding pushes the raycase further up into the collider, allowing for better ground detection.
        Physics.Raycast(transform.position + (Vector3.up * _raycastPadding), Vector3.down, out _groundInfo, 100.0f);

        _targetHeight = Height + _raycastPadding;

        // This adds extra height so when moving down stairs we're not counted as falling. This allows us to perfectly snap to each step.
        if (SnapToGround)
        {
            _targetHeight += _stepHeight;
        }

        _isGrounded = _groundInfo.collider && (_groundInfo.distance <= _targetHeight) && Gravity > 0.0f;
    }

    protected virtual void FixedUpdate()
    {
        if (IsGrounded)
        {
            //Set the position of the transform "height" amount from the ground.
            Teleport(GroundInfo.point);

            return;
        }

        if (!IsGrounded && UseGravity)
        {
            Rigidbody.AddForce(Vector3.down * Gravity, ForceMode.Acceleration);
            Rigidbody.linearVelocity = Vector3.ClampMagnitude(Rigidbody.linearVelocity, MaxFallingSpeed);
        }
    }

    /// <summary>
    /// Moves towards the given direction by the specified force, multipled against the given friction.
    /// </summary>
    /// <remarks>* Additionally projects the movement vector onto the normal of the ground, use Move if this isn't desired.</remarks>
    public virtual void MoveTowards(Vector3 direction, float force, float friction)
    {
        _motor.MoveTowards(VectorUtility.ProjectOnPlane(direction, _groundInfo.normal).normalized, force, friction);
    }

    /// <summary>
    /// Teleports the pawn to the given position, offset by the Height amount.
    /// </summary>
    public void Teleport(Vector3 position)
    {
        transform.position = position + Vector3.up * Height;
    }
}