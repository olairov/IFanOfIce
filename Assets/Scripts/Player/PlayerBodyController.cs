using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBodyController : MonoBehaviour
{
    public bool canMove = true;

    private float savedMoment;

    [SerializeField] private float stepMovementSpeed;
    [SerializeField] private Vector2 stepMovementAmplitude;
    [SerializeField] private float tiredStepAmplitudeMultiplier = 2;
    [SerializeField] private float tiredStepTransitionSpeed = 1;

    [SerializeField] private Animator jumpAnimator;

    [SerializeField] private MonoBehaviour playerScript;
    private IPlayer playerInterface;

    private Vector3 offset;
    private float currentStepAmplitudeMultiplier = 1;

    private void Start()
    {
        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);
        offset = transform.localPosition;

        playerInterface.Jumped += PlayerJumped;
    }

    void Update()
    {
        StepMovement();
    }

    private void StepMovement()
    {
        if (!playerInterface.IsMoving() || !playerInterface.IsGrounded() || !canMove)
            return;

        CalculateStepAmplitudeMultiplier();
        Vector2 movementAmplitude = stepMovementAmplitude * currentStepAmplitudeMultiplier;

        savedMoment += Time.deltaTime * stepMovementSpeed * playerInterface.GetTotalSpeed();
        transform.localPosition = offset + new Vector3(
            CalculateStepMovement(savedMoment, false) * movementAmplitude.x,
            CalculateStepMovement(savedMoment, true) * movementAmplitude.y,
            transform.localPosition.z
        );
    }

    float CalculateStepMovement(float second, bool isVerticalMovement)
    {
        float x = 0;

        if (isVerticalMovement) x = Mathf.Sin(second * 2);
        else x = Mathf.Cos(second);

        return x;
    }

    void CalculateStepAmplitudeMultiplier()
    {
        float target =
            playerInterface.GetMovementType() == MovementType.Tired ?
            tiredStepAmplitudeMultiplier : 1;

        currentStepAmplitudeMultiplier = Mathf.Lerp(
            currentStepAmplitudeMultiplier, target,
            1f - Mathf.Clamp01(Mathf.Exp(-tiredStepTransitionSpeed * Time.deltaTime)));
    }

    void PlayerJumped()
    {
        jumpAnimator.SetTrigger("jump");
    }

    private void OnDestroy()
    {
        playerInterface.Jumped -= PlayerJumped;
    }
}
