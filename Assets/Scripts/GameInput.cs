using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour 
{
    public static GameInput Instance { get; private set; }

    private PlayerInputActions _playerinputActions;

    public event EventHandler OnPlayerAttack;
    public event EventHandler OnPlayerDash;

    private void Awake()
    {
        Instance = this;

        _playerinputActions = new PlayerInputActions();
        _playerinputActions.Enable();

        _playerinputActions.Combat.Attack.started += PlayerAttack_started;
        _playerinputActions.Player.Dash.performed += PlayerDash_Performed;
    }

    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = _playerinputActions.Player.Move.ReadValue<Vector2>();

        return inputVector;
    }

    public Vector3 GetMousePosition()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        return mousePos;
    }

    public void DisableMovement()
    {
        _playerinputActions.Disable();
    }

    private void PlayerAttack_started(InputAction.CallbackContext obj)
    {
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void PlayerDash_Performed(InputAction.CallbackContext obj)
    {
        OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }

    private void OnDestroy()
    {
        _playerinputActions.Combat.Attack.started -= PlayerAttack_started;
    }
}
