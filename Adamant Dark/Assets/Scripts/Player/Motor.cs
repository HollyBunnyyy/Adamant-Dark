using UnityEngine;

// This is placeholder-ish for now, syncing this movement up to the server will be a bit more complicated than just applying forces to the rigidbody.
// TODO : Implement a prediction and reconciliation system to make sure the player feels responsive - use server tick rate instead of fixed time.

[RequireComponent(typeof(Rigidbody))]
public class Motor : MonoBehaviour
{
    [SerializeField]
    private Rigidbody _rigidbody;

    [SerializeField]
    private AnimationCurve _frictionCurve;

    private Vector3 _targetVelocity;
    private Vector3 _targetAcceleration;

    private float _directionScalar;
    private float _frictionConstant;

    protected void Reset()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _frictionCurve = new AnimationCurve
        {
            keys = new Keyframe[]
            {
                new Keyframe( -1.0f,   2.0f,   0.0f,   0.0f ),
                new Keyframe(  0.0f,   1.0f,   0.0f,   0.0f ),
                new Keyframe(  1.0f,   1.0f,   0.0f,   0.0f )
            }
        };
    }

    // Uses fixed delta time for now, this will need to be changed to server-side tickrate later.
    public void MoveTowards(Vector3 direction, float force, float friction)
    {
        // Get the difference in direction between our current velocity and the target.
        _directionScalar = Vector3.Dot(direction, _rigidbody.linearVelocity.normalized);

        // Multiply the desired friction value onto the CurveProfile's time curve, giving a small scalar value to apply.
        // Super useful with changing directions while moving and not feeling like the ground is ice.
        _frictionConstant = friction * _frictionCurve.Evaluate(_directionScalar);

        // Calculate the change in direction and apply a flat friction value to it - it gives a more realistic feel when changing directions.
        _targetVelocity = Vector3.MoveTowards(_targetVelocity, direction * force, _frictionConstant * Time.fixedDeltaTime);

        // Calculate the acceleration needed to reach our target velocity in the next physics update.
        _targetAcceleration = (_targetVelocity - _rigidbody.linearVelocity) / Time.fixedDeltaTime;

        // Apply the claculated force to the rigidbody.
        _rigidbody.AddForce(_targetAcceleration, ForceMode.Force);
    }
}