using UnityEngine;

public class PlayerCrouch : MonoBehaviour
{
    [SerializeField] private Transform HeightChangingTransform;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private CapsuleCollider myCollider;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerMovementController playerScript;
    [SerializeField] private float crouchedHeight = 1.2f;
    [SerializeField] private float crouchAnimSpeed = 50f;

    private IPlayer playerInterface;

    private Vector3 originalCameraPos;
    private float originalCharacterHeight;
    private float originalCharacterVerticalOffset;

    private Vector3 crouchedCameraPos;
    private float crouchedHeightDifference;
    private float crouchedCharacterVerticalOffset;

    private InputSystem_Actions input;

    private bool canCrouch = true;
    private bool CanCrouch
    {
        get { return canCrouch; }
        set
        {
            canCrouch = value;
        }
    }
    private bool crouched = false;
    public bool Crouched
    {
        get { return crouched; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!HeightChangingTransform)
        {
            Debug.LogWarning("Camera Transform not assigned. Anihilating Crouch Script.");
            Destroy(this);
        }
        if (!characterController)
        {
            Debug.LogWarning("Character Controller not assigned. Anihilating Crouch Script.");
            Destroy(this);
        }
        if (!playerStats)
        {
            Debug.LogWarning("Player Stats not assigned. Anihilating Crouch Script.");
            Destroy(this);
        }

        input = new();
        input.Player.Crouch.Enable();

        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);

        if (playerInterface == null)
        {
            Debug.LogWarning("Player Interface not found. Anihilating Crouch Script.");
            Destroy(this);
        }

        // Original values
        originalCameraPos = HeightChangingTransform.localPosition;
        originalCharacterHeight = characterController.height;
        originalCharacterVerticalOffset = characterController.center.y;

        // Precalculating crouched values
        crouchedCameraPos = originalCameraPos + Vector3.down *
            (originalCharacterHeight - crouchedHeight);
        crouchedHeightDifference =
            originalCharacterHeight - crouchedHeight;
        crouchedCharacterVerticalOffset =
            originalCharacterVerticalOffset - crouchedHeightDifference / 2;
    }

    // Update is called once per frame
    void Update()
    {
        bool justCrouched = false;
        bool justUncrouched = false;
        if (input.Player.Crouch.IsPressed()
            && !crouched && canCrouch)
        {
            crouched = true;
            justCrouched = true;
        }
        if ((!input.Player.Crouch.IsPressed() || !canCrouch)
            && crouched && CanUncrouch())
        {
            crouched = false;
            justUncrouched = true;
        }

        if (justCrouched)
        {
            // CharacterController && collider
            characterController.height = crouchedHeight;
            if (myCollider) myCollider.height = crouchedHeight;

            Vector3 offset = new Vector3(
                characterController.center.x,
                crouchedCharacterVerticalOffset,
                characterController.center.z
                );
            characterController.center = offset;
            if (myCollider) myCollider.center = offset;

            playerInterface.SetCrouched(true);
        }

        // Camera Pos Lerping
        Vector3 camPosDestination = crouched ? crouchedCameraPos : originalCameraPos;
        float lerpValue = Mathf.Clamp01(crouchAnimSpeed * Time.deltaTime);
        HeightChangingTransform.localPosition = Vector3.Lerp(
            HeightChangingTransform.localPosition, camPosDestination, lerpValue);

        if (justUncrouched)
        {
            // CharacterController && Collider
            characterController.height = originalCharacterHeight;
            if (myCollider) myCollider.height = originalCharacterHeight;

            Vector3 offset = new Vector3(
                characterController.center.x,
                originalCharacterVerticalOffset,
                characterController.center.z
                );
            characterController.center = offset;
            if (myCollider) myCollider.center = offset;

            playerInterface.SetCrouched(false);
        }
    }

    bool CanUncrouch()
    {
        return !Physics.SphereCast(
            transform.position + transform.up * (crouchedHeight - characterController.radius),
            characterController.radius,
            transform.up,
            out RaycastHit hit,
            crouchedHeightDifference,
            ~playerStats.GroundExclusionLayer
            );
    }

    private void OnDestroy()
    {
        input.Player.Crouch.Disable();
    }
}
