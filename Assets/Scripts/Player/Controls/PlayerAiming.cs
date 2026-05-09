using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAiming
{
    private ControlInput _input;

    private Vector3 _direction = Vector3.forward;

    private Vector2 _lastInput;

    public PlayerAiming(ControlInput input)
    {
        _input = input;
        _input.Movement.Look.performed += OnLookPerformed;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public Vector3 GetAimDirection()
    {
        return _direction;
    }

    private void OnLookPerformed(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        if (input.sqrMagnitude < 0.1f)
            return;
        
        if (context.control.device is Mouse)
        {
            _lastInput += input * 0.005f;
            _lastInput = _lastInput.normalized;
        }
        else
        {
            _lastInput = input.normalized;
        }

        _direction = new Vector3(_lastInput.x, 0, _lastInput.y);
    }
}
