using UnityEngine;
using System;

public class PlayerRunning : MonoBehaviour
{
    [SerializeField] private bool infiniteStamina = false;
    [SerializeField] private float secondsToLoseStamina = 3;
    [SerializeField] private float secondsToWinStamina = 5;
    [SerializeField] private float secondsToStartRecoveringStamina = 1;

    [SerializeField] private MonoBehaviour playerScript;
    private IPlayer playerInterface;

    private InputSystem_Actions input;

    [SerializeField] private float stamina = 1;
    private float momentWhenStoppedRunning;
    private bool running = false, tired = false;

    public float Stamina { get { return stamina; } }
    public bool Tired { get { return tired; } }
    public bool Running { get { return running; } }

    public event Action StartedRunning;
    public event Action StoppedRunning;
    public event Action GotTired;

    private void Start()
    {
        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);

        input = new();
        input.Player.Sprint.Enable();
    }

    void Update()
    {
        if (input.Player.Sprint.IsPressed() && !tired
            && !playerInterface.GetCrouched())
        {
            if (!running) StartedRunning?.Invoke();
            running = true;
            if (!infiniteStamina) stamina -= Time.deltaTime / secondsToLoseStamina;
            if (stamina <= 0)
            {
                tired = true;
                GotTired?.Invoke();
            }
        }
        else
        {
            if (running)
            {
                momentWhenStoppedRunning = Time.time;
                StoppedRunning?.Invoke();
            }
            running = false;

            if (Time.time - secondsToStartRecoveringStamina > momentWhenStoppedRunning)
                stamina += Time.deltaTime / secondsToWinStamina;
        }
        stamina = Mathf.Clamp01(stamina);
        if (stamina >= 1) tired = false;

        if (running)
            playerInterface.SetMovementType(MovementType.Running);
        else if (tired)
            playerInterface.SetMovementType(MovementType.Tired);
        else
            playerInterface.SetMovementType(MovementType.Walking);
    }

    public void RechargeStamina()
    {
        stamina = 1;
    }

    private void OnDestroy()
    {
        if (input != null) input.Player.Sprint.Disable();
    }
}
