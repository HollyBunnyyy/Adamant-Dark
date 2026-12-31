using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private InputManager _inputManager;

    [SerializeField]
    private float _mouseSensitivity = 2.0f;

    [SerializeField]
    private float _strafeTiltDegrees = 4.0f;

    [SerializeField]
    private float _strafeTiltInterpolation = 2.0f;

    private Vector3 _inputRotationDelta;
    private Vector3 _targetRotationDelta;

    protected void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    protected void Update()
    {
        _inputRotationDelta = _inputManager.MousePositionDelta * _mouseSensitivity;

        // Unity uses quaternions for rotation calculation, so the "x axis" here is actually the vertical rotation, and the "y axis" is the horizontal rotation.
        // Additionally, we clamp the vertical rotation to prevent the camera from flipping upside down - that's the "90.0f" magic number here.
        _targetRotationDelta.x = Mathf.Clamp(_targetRotationDelta.x - _inputRotationDelta.y, -90.0f, 90.0f);
        _targetRotationDelta.y += _inputRotationDelta.x;
        _targetRotationDelta.z = Mathf.Lerp(_targetRotationDelta.z, -_inputManager.MovementAxis.x * _strafeTiltDegrees, _strafeTiltInterpolation * Time.deltaTime);
    }

    protected void LateUpdate()
    {
        _camera.transform.localEulerAngles = _targetRotationDelta;
    }
}
