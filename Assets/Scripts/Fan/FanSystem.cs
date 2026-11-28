using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FanSystem : MonoBehaviour
{
    public float windPower = 5f;

    [Header("Visuals")]
    [SerializeField] private Animator fanAnimator;
    [SerializeField] private ParticlesContainer windParticles;
    [SerializeField] private ParticlesContainer reverseWindParticles;

    [Header("Detection")]
    [SerializeField] private float detectionLength = 5;
    [SerializeField] private float detectionRadius = 0.5f;

    [Header("Helper for moving the object")]
    [SerializeField] private float slopeForceMultiplier;
    [SerializeField] private float forceMultiplierWhenSlowSpeed = 1;
    [SerializeField] private float slowSpeedHelperMaxSpeed = 2;
    [SerializeField] private LayerMask ignoredMasks;

    private Transform iceTransform;
    private Rigidbody iceRb;
    private IceBlock iceScript;

    private InputSystem_Actions input;

    public bool detectingIce;
    public static bool toggleMode;
    private FanState fanState;
    public enum FanState { Disabled, Enabled, Reverse }
    public event Action<FanState, FanState> FanToggled;

    public event Action StartCoolingIce, StopCoolingIce;
    [Header("SaveFanSystem")]
    [SerializeField] private bool forceCanUseFan = false;
    private const string CAN_USE_FAN = "CanUseFan";
    private bool canUseFan;
    private int canUseFanSave;

    private void Start()
    {
        input = new();
        input.Player.Enable();
        ToggleFan(FanState.Disabled);

        if (forceCanUseFan)
        {
            canUseFan = true;
            return;
        }
        canUseFanSave = PlayerPrefs.GetInt(CAN_USE_FAN, 0);
        if (canUseFanSave == 1)
            canUseFan = true;
        else if (canUseFanSave == 0)
            canUseFan = false;
    }

    void Update()
    {
        if (!canUseFan) return;
        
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
        if (fanState != FanState.Disabled) DetectIce();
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
            if (detectingIce) StopCoolingIce?.Invoke();
            detectingIce = false;

            if (windParticles != null) windParticles.DisableParticles();
            if (reverseWindParticles != null) reverseWindParticles.DisableParticles();
        }
        if (fanAnimator != null) fanAnimator.SetBool("enabled", fanState != FanState.Disabled);
    }

    void DetectIce()
    {
        Vector3 direction = transform.forward;
        bool objectDetected = Physics.SphereCast(transform.position, detectionRadius, direction * detectionLength,
            out RaycastHit hit, detectionLength, ~ignoredMasks);

        Transform detectedTransform = null;
        Rigidbody detectedRb = null;
        float objHeight = 0;
        if (objectDetected)
        {
            detectedTransform = hit.transform;
            detectedRb = hit.rigidbody;
            // Getting the total size magnitude of the object
            objHeight = (new Vector3(
                hit.collider.bounds.size.x * detectedTransform.localScale.x,
                hit.collider.bounds.size.y * detectedTransform.localScale.y,
                hit.collider.bounds.size.z * detectedTransform.localScale.z)
                ).magnitude;
        }

        // The raycast may be starting inside the ice cube, so it might not be detected.
        // This way we ensure the center of the fan is also checked.
        if (!objectDetected)
        {
            foreach (Collider col in Physics.OverlapSphere(transform.position, 0.1f))
            {
                if (col.transform == iceTransform)
                {
                    objectDetected = true;
                    detectedTransform = col.transform;
                    objHeight = (new Vector3(
                        col.bounds.size.x * detectedTransform.localScale.x,
                        col.bounds.size.y * detectedTransform.localScale.y,
                        col.bounds.size.z * detectedTransform.localScale.z)
                        ).magnitude;
                    break;
                }
            }
        }
        Debug.Log(objHeight);

        // Stopped detecting the ice
        if ((!objectDetected || !detectedTransform.CompareTag("IceBlock")) && detectingIce)
        {
            StopCoolingIce?.Invoke();
            detectingIce = false;
        }

        // If nothing was detected, we'll do nothing more.
        if (!objectDetected) return;
        
        // The detected object is the ice
        if (detectedTransform.CompareTag("IceBlock"))
        {
            // Started detecting the ice
            if (!detectingIce)
            {
                StartCoolingIce?.Invoke();
                detectingIce = true;

                if (!iceTransform)
                    iceTransform = detectedTransform;
                if (!iceRb && detectedTransform.transform.TryGetComponent<Rigidbody>(out Rigidbody rb))
                    iceRb = rb;
                if (!iceScript && detectedTransform.transform.TryGetComponent<IceBlock>(out IceBlock script))
                    iceScript = script;
            }
        }
        // The detected object is NOT the ice
        else
        {
            if (!detectedRb && detectedTransform.transform.TryGetComponent<Rigidbody>(out Rigidbody rb))
                detectedRb = rb;
        }

        if (!detectedRb) return;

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

        addedForce *= SlowSpeedHelperForce(detectedRb.linearVelocity.magnitude, addedForce, detectedRb.linearVelocity);
        addedForce += SlopeHelperForce(addedForce, objHeight);

        detectedRb.AddForce(addedForce * windPower, ForceMode.Force);
    }

    // Helps the object start moving in the beginning
    private float SlowSpeedHelperForce(float objectSpeed, Vector3 desiredDirection, Vector3 currentVelocity)
    {
        float speedHelperLerp = Mathf.Clamp01(objectSpeed / slowSpeedHelperMaxSpeed);
        // The faster the object is going, the less speedHelperMultiplier will boost it:
        float speedHelperMultiplier = Mathf.Lerp(forceMultiplierWhenSlowSpeed, 1, speedHelperLerp);

        // How much the ice ice is moving towards the moving direction.
        float vectorsDot = Vector3.Dot(desiredDirection, currentVelocity);
        // Ranging the dot product from 0 to 1.
        float directionHelperLerp = Mathf.Clamp01(vectorsDot + 1f / 2f);
        // Deciding how much of the helper force is applied based on direction.
        float directionHelperMultiplier = Mathf.Lerp(forceMultiplierWhenSlowSpeed, 1, directionHelperLerp);
        
        return Mathf.Max(speedHelperMultiplier, directionHelperMultiplier);
    }

    // Helps the object move in steep slopes
    private Vector3 SlopeHelperForce(Vector3 originalForce, float objectHeight)
    {
        // Raycasting the ground to find the normal
        Vector3 direction = Vector3.down * objectHeight;
        bool groundDetected = Physics.Raycast(iceTransform.position, direction, out RaycastHit hit);
        // If no ground is found we do nothing here.
        if (!groundDetected) return Vector3.zero;

        // Processing the normal to obtain a directon without verticality pointing uphill.
        Vector3 uphillDirection = -hit.normal;
        uphillDirection.y = 0;
        uphillDirection.Normalize();

        Vector3 helperForce = originalForce * slopeForceMultiplier;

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
            input.Player.Disable();
        }
    }
}
