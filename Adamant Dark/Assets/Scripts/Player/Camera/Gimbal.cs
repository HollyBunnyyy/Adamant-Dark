using UnityEngine;

public class Gimbal : MonoBehaviour
{
    [SerializeField]
    private Transform _body;

    [SerializeField]
    private Transform _anchor;

    [SerializeField]
    private float _smoothingInterpolation = 4.0f;

    private Vector3 _velocity;

    protected void LateUpdate()
    {
        _body.position = Vector3.SmoothDamp(_body.position, _anchor.position, ref _velocity, _smoothingInterpolation * Time.deltaTime);
    }
}
