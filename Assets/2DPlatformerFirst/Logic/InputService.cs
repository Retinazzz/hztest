using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputService
{
    private InputActions _inputActions;

    public InputService()
    {
        _inputActions = new InputActions();        
        _movePerformed = callbackContext => OnMoveChanged?.Invoke(callbackContext.ReadValue<Vector2>().x);
        _moveCanceled = _ => OnMoveChanged?.Invoke(0f);
        _jumpPerformed = _ => OnJumpPressed?.Invoke();
    }

    public event Action<float> OnMoveChanged;

    public event Action OnJumpPressed;

    private readonly Action<InputAction.CallbackContext> _movePerformed;
    private readonly Action<InputAction.CallbackContext> _moveCanceled;
    private readonly Action<InputAction.CallbackContext> _jumpPerformed;

    public void Initialize()
    {
        _inputActions.Gameplay.Movement.performed += _movePerformed;
        _inputActions.Gameplay.Movement.canceled += _moveCanceled;

        _inputActions.Gameplay.Jump.performed += _jumpPerformed;

        _inputActions.Gameplay.Enable();
    }

    public void Enable() =>
        _inputActions.Gameplay.Enable();

    public void Disable() =>
        _inputActions.Gameplay.Disable();

    public void Dispose()
    {
        try
        {
            _inputActions.Gameplay.Movement.performed -= _movePerformed;
            _inputActions.Gameplay.Movement.canceled -= _moveCanceled;

            _inputActions.Gameplay.Jump.performed -= _jumpPerformed;
        }
        catch (Exception ex)
        {
#if UNITY_EDITOR
            Debug.LogException(ex);
#endif
        }

        try
        {
            _inputActions.Gameplay.Disable();
            _inputActions.Dispose();
        }
        catch (Exception ex)
        {
#if UNITY_EDITOR
            Debug.LogException(ex);
#endif
        }
    }
}
