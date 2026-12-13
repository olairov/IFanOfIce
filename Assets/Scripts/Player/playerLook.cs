using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;

    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float gamepadSensitivity = 100f;

    [Header("Constraints")]
    [SerializeField] private float minVerticalLookAngle = -80;
    [SerializeField] private float maxVerticalLookAngle = 80;

    private float xRotation;

    private InputSystem_Actions input;

    public static float sensitivityMultiplyer = 1;

    public bool locked;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        sensitivityMultiplyer = PlayerPrefs.GetFloat("sensitivity", 1f);

        input = new();
        input.Player.Look.Enable();

        if (GameManager.Instance)
            GameManager.Instance.Respawned += Respawn;
    }

    void Update()
    {
        if (Time.timeScale <= 0 || locked) return;

        // Get Look Input
        Vector2 lookInput = input.Player.Look.ReadValue<Vector2>() * mouseSensitivity;

        // Check whether to apply keyboard or controller sensitivity
        bool usingController = input.Player.Look.activeControl?.device is Gamepad;
        float sensitivity = usingController
            ? gamepadSensitivity * sensitivityMultiplyer
            : mouseSensitivity * sensitivityMultiplyer;
        lookInput *= sensitivity;

        // Applying Vertical Camera Rotation - Max and Min are inverted because in euler, rotating upwards is negative.
        xRotation = Mathf.Clamp(xRotation - lookInput.y, -maxVerticalLookAngle, -minVerticalLookAngle);
        transform.localEulerAngles = new Vector3(xRotation, 0, 0);
        // Applying Horizontal Character Rotation
        playerTransform.Rotate(Vector3.up * lookInput.x);
    }

    private void Respawn(Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        xRotation = 0;
    }

    private void OnDestroy()
    {
        if (input != null) input.Player.Look.Disable();
        if (GameManager.Instance)
            GameManager.Instance.Respawned -= Respawn;
    }
}