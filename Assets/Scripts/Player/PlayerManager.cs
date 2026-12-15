using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float yDiePosition = -10;
    [SerializeField] private CharacterController Controller;
    [SerializeField] private PlayerMovementController movementScript;
    [SerializeField] private PlayerLook cameraScript;
    private FanSystem fanScript;

    void Start()
    {
        if (!Controller)
            Controller = GetComponent<CharacterController>();
        if (!movementScript)
            movementScript = GetComponent<PlayerMovementController>();
        if (!Controller)
        {
            Debug.LogWarning("Character Component not found! Destroying Player Manager.");
            Destroy(this);
        }

        if (GameManager.Instance)
        {
            GameManager.Instance.Respawned += Respawn;
            fanScript = GameManager.Instance.fanScript;
        }
    }

    void Update()
    {
        if (transform.position.y < yDiePosition && GameManager.Instance)
            GameManager.Instance.Lose(GameManager.DeathReason.PlayerDie);
    }

    private void Respawn(Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        Controller.enabled = false;
        transform.position = playerRespawnPos;

        // Making the player look at the ice at respawn
        Vector3 dirToIce = new Vector3(iceRespawnPos.x, 0, iceRespawnPos.z)
            - new Vector3(playerRespawnPos.x, 0, playerRespawnPos.z);
        float respawnYawAngle = Vector3.SignedAngle(Vector3.forward, dirToIce, Vector3.up);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x,
            respawnYawAngle, transform.eulerAngles.z);

        movementScript.SetVelocity(Vector3.zero);
        movementScript.BrakeMovement();
        UnlockPlayer();

        Controller.enabled = true;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance)
            GameManager.Instance.Respawned -= Respawn;
    }

    public void LockPlayer()
    {
        if (movementScript) movementScript.SetCanMove(false);
        if (cameraScript) cameraScript.locked = true;
        if (fanScript) fanScript.CanUseFan = false;
    }

    public void UnlockPlayer()
    {
        if (movementScript) movementScript.SetCanMove(true);
        if (cameraScript) cameraScript.locked = false;
        if (fanScript) fanScript.CanUseFan = true;
    }

    public void DisableCamera()
    {
        cameraScript.gameObject.SetActive(false);
    }

    public void EnableCamera()
    {
        cameraScript.gameObject.SetActive(true);
    }
}
