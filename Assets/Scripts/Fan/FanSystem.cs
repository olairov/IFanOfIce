using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FanSystem : MonoBehaviour
{
    public float windPower = 5f;
    [SerializeField] private Transform iceTransform;
    [SerializeField] private Rigidbody iceRb;
    [SerializeField] private IceBlock iceScript;

    [SerializeField] private Animator fanAnimator;
    [SerializeField] private ParticlesContainer windParticles;
    [SerializeField] private ParticlesContainer reverseWindParticles;

    [SerializeField] private float slopeHelpForce;
    [SerializeField] private float raycastLength;

    [Header("Helper for making the fan move faster")]
    [SerializeField] private float forceMultiplierWhenSlowSpeed = 1;
    [SerializeField] private float slowSpeedHelperMaxSpeed = 2;

    private InputSystem_Actions input;

    public bool coolingIce;
    public static bool toggleMode;
    private FanState fanState;
    public enum FanState { Disabled, Enabled, Reverse }
    public event Action<FanState, FanState> FanToggled;

    public event Action StartCoolingIce, StopCoolingIce;
    [Header("SaveFanSystem")]
    private const string CAN_USE_FAN = "CanUseFan";
    public bool canUseFan;
    public int canUseFanSave;

    private void Start()
    {
        input = new();
        input.Player.Attack.Enable();
        input.Player.SecondaryFire.Enable();
        ToggleFan(FanState.Disabled);

        canUseFanSave = PlayerPrefs.GetInt(CAN_USE_FAN, 0);
        if (canUseFanSave == 1)
            canUseFan = true;
        else if (canUseFanSave == 0)
            canUseFan = false;
    }

    void Update()
    {
        //if (!canUseFan) return;

        if (input.Player.Attack.WasPressedThisFrame())
            ToggleFan(FanState.Enabled);
        if (input.Player.SecondaryFire.WasPressedThisFrame())
            ToggleFan(FanState.Reverse);

        if (toggleMode) return;

        if (input.Player.Attack.WasReleasedThisFrame())
        {
            if (input.Player.SecondaryFire.IsPressed())
                ToggleFan(FanState.Reverse);
            else
                ToggleFan(FanState.Disabled);
        }
        if (input.Player.SecondaryFire.WasReleasedThisFrame())
        {
            if (input.Player.Attack.IsPressed())
                ToggleFan(FanState.Enabled);
            else
                ToggleFan(FanState.Disabled);
        }
    }

    private void FixedUpdate()
    {
        if (fanState != FanState.Disabled && iceTransform != null) DetectIce();
    }

    void ToggleFan(FanState state)
    {
        if (state == fanState && !toggleMode) return;
        FanState previousFanState = fanState;
        if (fanState == state) fanState = FanState.Disabled;
        else fanState = state;
        FanToggled?.Invoke(fanState, previousFanState);

        if (fanState == FanState.Enabled)
        {
            if (windParticles != null) windParticles.EnableParticles();
            if (reverseWindParticles != null) reverseWindParticles.DisableParticles();
        }
        else if (fanState == FanState.Reverse)
        {
            if (reverseWindParticles != null) reverseWindParticles.EnableParticles();
            if (windParticles != null) windParticles.DisableParticles();
        }
        else
        {
            if (coolingIce) StopCoolingIce?.Invoke();
            coolingIce = false;

            if (windParticles != null) windParticles.DisableParticles();
            if (reverseWindParticles != null) reverseWindParticles.DisableParticles();
        }
        if (fanAnimator != null) fanAnimator.SetBool("enabled", fanState != FanState.Disabled);
    }

    void DetectIce()
    {
        Vector3 direction = transform.forward;
        bool iceHit = Physics.Raycast(transform.position, direction, out RaycastHit hit);
        Debug.DrawRay(transform.position, direction * raycastLength, Color.red, 0.1f);
        Transform detectedTransform = null;
        if (iceHit) detectedTransform = hit.collider.transform;

        // The raycast may be starting inside the ice cube, so it might not be detected.
        // This way we ensure the center of the fan is also checked.
        if (!iceHit)
        {
            foreach (Collider col in Physics.OverlapSphere(transform.position, 0.1f))
            {
                if (col.transform == iceTransform)
                {
                    iceHit = true;
                    detectedTransform = col.transform;
                    break;
                }
            }
        }

        if (iceHit && Mathf.Abs((transform.position - iceTransform.position).magnitude) > raycastLength)
            iceHit = false;
        Debug.DrawRay(transform.position, direction * raycastLength, Color.red, 0.1f);

        if (!iceHit || !detectedTransform.CompareTag("IceBlock"))
        {
            if (coolingIce) StopCoolingIce?.Invoke();
            coolingIce = false;
            return;
        }

        Vector3 addedForce = direction;
        if (fanState == FanState.Enabled)
        {
            // Making sure downwards force is canceled and projected along the sides.
            if (addedForce.y < 0)
            {
                addedForce.y = 0;
                addedForce.Normalize();
            }
        }
        else
        {
            addedForce *= -1;
        }

        addedForce *= SlowSpeedHelperForce(iceRb.linearVelocity.magnitude, addedForce);
        addedForce += SlopeHelperForce(addedForce);

        iceRb.AddForce(addedForce * windPower, ForceMode.Force);
        if (!coolingIce) StartCoolingIce?.Invoke();
        coolingIce = true;
    }

    private float SlowSpeedHelperForce(float iceSpeed, Vector3 desiredDirection)
    {
        float speedHelperLerp = Mathf.Clamp01(iceSpeed / slowSpeedHelperMaxSpeed);
        float speedHelperMultiplier = Mathf.Lerp(forceMultiplierWhenSlowSpeed, 1, speedHelperLerp);

        float vectorsDot = Vector3.Dot(desiredDirection, iceRb.linearVelocity);
        float directionHelperLerp = Mathf.Clamp01(vectorsDot + 1f / 2f);
        float directionHelperMultiplier = Mathf.Lerp(forceMultiplierWhenSlowSpeed, 1, directionHelperLerp);
        
        return Mathf.Max(speedHelperMultiplier, directionHelperMultiplier);
    }

    private Vector3 SlopeHelperForce(Vector3 originalForce)
    {
        Vector3 helperForce = Vector3.up * slopeHelpForce;

        // Raycasting the ground to find the normal
        Vector3 direction = Vector3.down * iceScript.ActualHeight;
        bool groundDetected = Physics.Raycast(iceTransform.position, direction, out RaycastHit hit);
        // If no ground is found we do nothing here.
        if (!groundDetected) return Vector3.zero;

        // Processing the normal to obtain a directon without verticality pointing uphill.
        Vector3 uphillDirection = -hit.normal;
        uphillDirection.y = 0;
        uphillDirection.Normalize();

        // Proceessing the original force to remove its verticality.
        Vector3 originalFlattenedForce = originalForce;
        originalFlattenedForce.y = 0;
        originalFlattenedForce.Normalize();

        // Comparing botth vectors  to see how close they are from 0 to 1.
        float vectorsDot = Mathf.Clamp01(Vector3.Dot(uphillDirection, originalFlattenedForce));
        helperForce *= vectorsDot;

        return helperForce;
    }

    private void OnDestroy()
    {
        if (input != null)
        {
            input.Player.Attack.Disable();
            input.Player.SecondaryFire.Disable();
        }
    }
}
