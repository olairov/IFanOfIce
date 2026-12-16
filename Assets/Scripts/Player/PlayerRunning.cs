using UnityEngine;
using System;

public class PlayerRunning : MonoBehaviour
{
    [Header("General Stats")]
    [SerializeField] private float stamina = 1f;
    [SerializeField] private bool infiniteStamina = false;
    [SerializeField] private float secondsToLoseStamina = 3f;
    [SerializeField] private float secondsToWinStamina = 5f;
    [SerializeField] private float secondsToStartRecoveringStamina = 1f;

    [Header("Slide Stamina")]
    [SerializeField] private float staminaLostPerSpeed = 1f;
    [SerializeField] private float maxStaminaLostPerSpeed = 0.3f;
    [SerializeField] private float SlideStaminaLoseSpeed = 1f;
    [SerializeField] private float SlideStaminaDrainCooldown = 1f;
    private float slideStaminaLeftToLose;

    [SerializeField] private MonoBehaviour playerScript;
    private IPlayer playerInterface;

    private InputSystem_Actions input;

    private float momentWhenStoppedRunning;
    private float momentWhenStartedSliding;
    private bool running = false, tired = false;

    public float Stamina { get { return stamina; } }
    public bool Tired { get { return tired; } }
    public bool Running { get { return running; } }

    public event Action StartedWastingStamina;
    public event Action StoppedWastingStamina;
    public event Action GotTired;

    private void Start()
    {
        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);
        if (playerInterface != null) playerInterface.StartedSliding += Slide;
        if (GameManager.Instance) GameManager.Instance.Respawned += Respawn;

        input = InputManager.inputSystem;
    }

    void Update()
    {
        HandleSlideStaminaLoss();
        HandleStamina();
        SetMovementType();
    }

    private void HandleStamina()
    {
        if (input.Player.Sprint.IsPressed() && !tired
            && !playerInterface.GetCrouched() && playerInterface.IsMoving())
        {
            if (!running) StartedWastingStamina?.Invoke();
            running = true;
            if (!infiniteStamina) stamina -= Time.deltaTime / secondsToLoseStamina;
        }
        // If the player is sliding, stamina won't recover
        else if (!playerInterface.GetSliding())
        {
            if (running)
            {
                momentWhenStoppedRunning = Time.time;
                StoppedWastingStamina?.Invoke();
            }
            running = false;

            if (Time.time - secondsToStartRecoveringStamina > momentWhenStoppedRunning)
                stamina += Time.deltaTime / secondsToWinStamina;
        }
        stamina = Mathf.Clamp01(stamina);

        if (stamina <= 0 && !tired)
        {
            tired = true;
            GotTired?.Invoke();
        }

        if (stamina >= 1) tired = false;
    }

    private void SetMovementType()
    {
        if (running)
            playerInterface.SetMovementType(MovementType.Running);
        else if (tired)
            playerInterface.SetMovementType(MovementType.Tired);
        else
            playerInterface.SetMovementType(MovementType.Walking);
    }

    private void HandleSlideStaminaLoss()
    {
        if (slideStaminaLeftToLose < 0.01f)
        {
            // If just stopped substracting slide stamina, call stopped wasting stamina:
            if (!running && slideStaminaLeftToLose > 0)
                StoppedWastingStamina?.Invoke();

            slideStaminaLeftToLose = 0;
            return;
        }

        // For a framerate independant lerp:
        float t = 1f - Mathf.Exp(-SlideStaminaLoseSpeed * Time.deltaTime);
        float newStaminaLeft = Mathf.Lerp(slideStaminaLeftToLose, 0f, t);
        float staminaDifference = slideStaminaLeftToLose - newStaminaLeft;
        slideStaminaLeftToLose = newStaminaLeft;

        stamina -= staminaDifference;
    }

    private void Slide(float startSlideSpeed)
    {
        if (Time.time < momentWhenStartedSliding + SlideStaminaDrainCooldown)
            return;

        slideStaminaLeftToLose += Mathf.Min(
            startSlideSpeed * staminaLostPerSpeed,
            maxStaminaLostPerSpeed);

        StartedWastingStamina?.Invoke();

        momentWhenStartedSliding = Time.time;
    }

    public void RechargeStamina()
    {
        stamina = 1;
    }

    private void Respawn(Vector3 tmp1,  Vector3 tmp2)
    {
        RechargeStamina();
    }

    private void OnDestroy()
    {
        if (playerInterface != null) playerInterface.StartedSliding -= Slide;
        if (GameManager.Instance) GameManager.Instance.Respawned -= Respawn;
    }
}
