using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "InputManager")]
public class InputManager : ScriptableObject, InputMap.IInputActions
{
    [SerializeField]
    private float _mouseScaling = 0.05f;

    private InputMap _inputMap;

#region Mouse Input Parsing
    public Mouse CurrentMouse
    {
        get { return Mouse.current; }
    }

    public Vector3 MousePosition
    {
        get { return CurrentMouse.position.ReadValue(); }
    }

    public Vector3 MousePositionDelta
    {
        get { return CurrentMouse.delta.ReadValue() * _mouseScaling; }
    }

    public bool LeftMouse
    {
        get { return CurrentMouse.leftButton.wasPressedThisFrame; }
    }

    public bool LeftMouseHold
    {
        get { return CurrentMouse.leftButton.isPressed; }
    }

    public bool RightMouse
    {
        get { return CurrentMouse.rightButton.wasPressedThisFrame; }
    }

    public bool RightMouseHold
    {
        get { return CurrentMouse.rightButton.isPressed; }
    }
    #endregion

    #region Keyboard Input Parsing
    public Vector3 MovementAxis
    {
        get { return _inputMap.Input.Move.ReadValue<Vector3>().normalized; }
    }

    public bool Interact
    {
        get { return _inputMap.Input.Interact.WasPressedThisFrame(); }
    }

    public bool InteractHold
    {
        get { return _inputMap.Input.Interact.inProgress; }
    }

    public bool Move
    {
        get { return _inputMap.Input.Move.inProgress; }
    }

    public bool Jump
    {
        get { return _inputMap.Input.Jump.WasPressedThisFrame(); }
    }

    public bool Crouch
    {
        get { return _inputMap.Input.Crouch.inProgress; }
    }

    public bool Sprint
    {
        get { return _inputMap.Input.Sprint.inProgress; }
    }
#endregion

    public event Action Jumped;
    public event Action Crouched;
    public event Action Sprinted;
    public event Action Interacted;
    public event Action<Vector3> Moved;

    protected void OnEnable()
    {
        _inputMap ??= new InputMap();

        _inputMap.Input.SetCallbacks(this);
        _inputMap.Enable();
    }

    protected void OnDisable()
    {
        _inputMap.Input.SetCallbacks(null);
        _inputMap.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Moved?.Invoke(context.ReadValue<Vector3>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        Jumped?.Invoke();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        Crouched?.Invoke();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        Sprinted?.Invoke();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Interacted?.Invoke();
    }
}
