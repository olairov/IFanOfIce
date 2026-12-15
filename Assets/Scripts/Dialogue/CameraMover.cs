using UnityEngine;

public class CameraMover : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float movementDuration = 1.5f;
    [SerializeField] private bool disabledInStart = true;
    [SerializeField] private bool replacePlayerCamera = true;
    [SerializeField] private bool usePlayerCameraAsOrigin = true;

    private Transform playerCam;
    private PlayerManager playerManager;
    private Vector3 originalCamPos;
    private Quaternion originalCamRotation;

    private bool movementEnabled;
    private bool movementInProgress;
    private float movementLerpProgress;

    private void Awake()
    {
        if (disabledInStart && cameraTransform)
            cameraTransform.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (!cameraTransform || !targetTransform)
        {
            Debug.LogWarning("Camera Mover: References not set. Destroying GameObject.");
            Destroy(gameObject);
        }

        if (GameManager.Instance)
        {
            playerCam = GameManager.Instance.playerCamera.transform;
            playerManager = GameManager.Instance.playerManagerScript;
        }

        if (!usePlayerCameraAsOrigin)
        {
            originalCamPos = transform.position;
            originalCamRotation = transform.rotation;
        }
    }

    public void StartMovingCamera()
    {
        cameraTransform.gameObject.SetActive(true);
        if (playerManager && replacePlayerCamera)
            playerManager.DisableCamera();

        if (usePlayerCameraAsOrigin && playerCam)
        {
            originalCamPos = playerCam.position;
            originalCamRotation = playerCam.rotation;
        }
        else
        {
            originalCamPos = transform.position;
            originalCamRotation = transform.rotation;
        }

        movementEnabled = movementInProgress = true;
    }

    public void ReturnCamera()
    {
        movementEnabled = false;
    }

    private void Update()
    {
        if (!movementInProgress)
            return;

        movementLerpProgress += (movementEnabled ?
            Time.unscaledDeltaTime : -Time.unscaledDeltaTime)
            / movementDuration;
        movementLerpProgress = Mathf.Clamp01(movementLerpProgress);

        // Paste the next formula into this webpage to understand how it works (No es IA alberto):
        // https://www.geogebra.org/classic
        float smoothedLerp = (-Mathf.Cos(movementLerpProgress * Mathf.PI) + 1) * 0.5f;

        cameraTransform.position = Vector3.Lerp(
            originalCamPos, targetTransform.position, smoothedLerp);
        cameraTransform.rotation = Quaternion.Lerp(
            originalCamRotation, targetTransform.rotation, smoothedLerp);

        if (movementLerpProgress <= 0 && !movementEnabled)
        {
            if (playerManager && replacePlayerCamera)
                playerManager.EnableCamera();
            cameraTransform.gameObject.SetActive(false);

            movementInProgress = false;
        }
    }
}
