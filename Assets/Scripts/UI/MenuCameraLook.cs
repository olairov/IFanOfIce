using UnityEngine;

public class MenuCameraLook : MonoBehaviour
{
    [Header("Rotation")]
    public float maxRotation = 15f; 
    public float smoothSpeed = 5f;

    private float targetY;
    private float originalY;

    private void Start()
    {
        originalY = transform.localRotation.eulerAngles.y;
    }

    void Update()
    {
        float mouseX = (Input.mousePosition.x / Screen.width) * 2f - 1f;

        targetY = originalY + mouseX * maxRotation * PlayerLook.sensitivityMultiplyer;

        Quaternion targetRotation = Quaternion.Euler(0f, targetY, 0f);
        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * smoothSpeed
        );
    }
}