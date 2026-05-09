using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement
{
    private ControlInput _input;

    private Vector3 _movement;

    public PlayerMovement(ControlInput input)
    {
        _input = input;
        _input.Movement.Move.performed += OnMovePerformed;
        _input.Movement.Move.canceled += OnMoveCanceled;
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _movement = Vector3.zero;
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        _movement = new(input.x, 0, input.y);
    }

    public Vector3 GetMovement()
    {
        return _movement;
    }
}
