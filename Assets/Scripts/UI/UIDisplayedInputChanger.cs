using UnityEngine;

public class UIDisplayedInputChanger : MonoBehaviour
{
    [SerializeField] private GameObject keyboarDisplay;
    [SerializeField] private GameObject gamepadDisplay;

    void Start()
    {
        InputChanged(InputManager.Current);
        InputManager.Changed += InputChanged;
    }

    private void OnDestroy()
    {
        InputManager.Changed -= InputChanged;
    }

    private void OnEnable()
    {
        InputChanged(InputManager.Current);
    }

    private void InputChanged(InputKind input)
    {
        keyboarDisplay.SetActive(input == InputKind.KeyboardMouse);
        gamepadDisplay.SetActive(input == InputKind.Gamepad);
    }
}
