using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum InputKind { KeyboardMouse, Gamepad }

public class InputManager : MonoBehaviour
{
    private static InputManager instance;

    public static InputKind Current { get; private set; } = InputKind.KeyboardMouse;
    public static InputDevice LastDevice { get; private set; }
    public static event Action<InputKind> Changed;

    public static InputSystem_Actions inputSystem { get; private set; }

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            inputSystem = new();
            inputSystem.Player.Enable();
            inputSystem.UI.Enable();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance != this)
            return;

        inputSystem.Player.Disable();
        inputSystem.UI.Disable();
    }

    private void OnEnable() => InputSystem.onActionChange += OnActionChange;
    private void OnDisable() => InputSystem.onActionChange -= OnActionChange;

    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change != InputActionChange.ActionPerformed) return;
        
        var device = (obj as InputAction)?.activeControl?.device;
        if (device == null) return;

        LastDevice = device;

        InputKind kind;
        if (device is Keyboard || device is Mouse) kind = InputKind.KeyboardMouse;
        else if (device is Gamepad || device is Joystick) kind = InputKind.Gamepad;
        else return; // touch, pen, etc.: ignore (or add your own case)

        if (kind == Current) return;

        Current = kind;
        Changed?.Invoke(kind);
    }
}