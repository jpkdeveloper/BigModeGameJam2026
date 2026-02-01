using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{

    private static InputManager _instance;
    private InputActions _inputActions;

    public static InputManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("InputManager is null");
            }

            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.Log("InputManager already exists");
            Destroy(gameObject);
        }

        _inputActions = new InputActions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    public bool GetTrailInput()
    {
        return _inputActions.Player.Trail.IsPressed();
    }

    public bool GetEscapeInput()
    {
        return _inputActions.UI.Settings.triggered;
    }

    public Vector2 GetMovementInput()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }

    public Vector3 GetMovementInputVector3()
    {
        return new Vector3(_inputActions.Player.Move.ReadValue<Vector2>().x, 0, _inputActions.Player.Move.ReadValue<Vector2>().y);
    }

    public Vector2 GetMouseDelta()
    {
        return _inputActions.Player.Look.ReadValue<Vector2>();
    }

    public void DisablePlayerActionMap()
    {
        _inputActions.Player.Disable();
    }

    public void EnablePlayerActionMap()
    {
        _inputActions.Player.Enable();
    }

    public bool IsPlayerActionMapEnabled()
    {
        return _inputActions.Player.enabled;
    }

    public void ToggleMovement(bool value)
    {
        if (!value)
        {
            _inputActions.Player.Move.Disable();
        }
        else
        {
            _inputActions.Player.Move.Enable();
        }
    }

    public void ToggleTrail(bool value)
    {
        if (!value)
        {
            _inputActions.Player.Trail.Disable();
        }
        else
        {
            _inputActions.Player.Trail.Enable();
        }
    }
}