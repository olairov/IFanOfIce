using System;
using UnityEngine;

public class IceBlock : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float timeToStartMelting;
    [SerializeField] private float timeToStopMelting;
    [SerializeField] private float damagePerSecond;
    [SerializeField] private float minSize = 0.15f;
    [SerializeField] private float yDiePosition = -10;
    [SerializeField] private float heightRespawnCorrectionRaycastDistance = 10;

    [Header("Visuals")]
    [SerializeField] private Material iceMat;
    [SerializeField] private Color coolColor, heatedColor, defaultEmission;
    [SerializeField] private ParticlesContainer coolingParticles, meltParticles;
    [SerializeField] private GameObject iceDeathParticles;

    [Header("Sounds")]
    [SerializeField] private AudioSource myBreakingSound;

    [Header("References")]
    [SerializeField] private GameObject myMesh;
    [SerializeField] private Collider myCollider;
    [SerializeField] private Rigidbody myRb;
    [SerializeField] private LayerMask ignoredMasksForGround;

    private int coolingSources = 0;
    private float heatingProcessLerp;
    public float HeatingProcessLerp { get { return heatingProcessLerp; } }
    public float TotalTimeToStartMelting { get { return timeToStartMelting; } }

    private Vector3 originalSize;
    private FanSystem fanScript;

    void Start()
    {
        if (!myCollider) myCollider = GetComponent<Collider>();
        if (!myRb) myRb = GetComponent<Rigidbody>();

        originalSize = transform.localScale;
        if (coolingParticles) coolingParticles.DisableParticles();

        if (!GameManager.Instance) return;
        
        GameManager.Instance.GameLost += Lost;
        GameManager.Instance.GameWon += Won;
        GameManager.Instance.Respawned += Respawn;
        fanScript = GameManager.Instance.fanScript;
        if (fanScript)
        {
            fanScript.StartCoolingIce += StartedCooling;
            fanScript.StopCoolingIce += StoppedCooling;
        }
    }

    void Update()
    {
        if (!GameManager.Instance || GameManager.Instance.IsDead) return;

        HeatingLerp();
        LoosingLife();
        ChangeSize();

        if (!myRb) return;
        if (myRb.position.y < yDiePosition)
            GameManager.Instance.Lose(GameManager.DeathReason.IceBreak);
        GameManager.Instance.SavedCubePos = myRb.position;
    }

    void HeatingLerp()
    {
        // Handle time until the cube starts loosing life.
        if (coolingSources > 0) heatingProcessLerp -= Time.deltaTime / timeToStopMelting;
        else heatingProcessLerp += Time.deltaTime / timeToStartMelting;
        heatingProcessLerp = Mathf.Clamp01(heatingProcessLerp);

        if (iceMat)
        {
            iceMat.color = Color.Lerp(coolColor, heatedColor, heatingProcessLerp);
            iceMat.SetColor("_EmissionColor", Color.Lerp(defaultEmission, Color.black, heatingProcessLerp));
        }
    }

    void LoosingLife()
    {
        // Damage if not being cooled
        if (coolingSources <= 0 && heatingProcessLerp >= 1)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.DamageIceBlock(Time.deltaTime * damagePerSecond);
            if (meltParticles && !meltParticles.ParticlesEnabled)
                meltParticles.EnableParticles();
            if (myBreakingSound && !myBreakingSound.isPlaying)
                myBreakingSound.Play();
        }
        else if (myBreakingSound && myBreakingSound.isPlaying) myBreakingSound.Stop();
    }

    void ChangeSize()
    {
        if (!GameManager.Instance) return;
        float life = GameManager.Instance.GetLife;


        transform.localScale = Vector3.Lerp(
            Vector3.one * minSize,
            originalSize,
            life
        );

        if (meltParticles)
            meltParticles.ChangeSize(Mathf.Lerp(
                minSize, 1, life));

        if (coolingParticles)
            coolingParticles.ChangeSize(Mathf.Lerp(
                minSize, 1, life));
    }

    public void StartedCooling()
    {
        coolingSources++;
        if (coolingParticles) coolingParticles.EnableParticles();
        if (meltParticles) meltParticles.DisableParticles();
    }

    public void StoppedCooling()
    {
        coolingSources--;
        if (coolingSources < 0) coolingSources = 0;
        if (coolingParticles) coolingParticles.DisableParticles();
    }

    private void Lost(GameManager.DeathReason deathReason)
    {
        // If the player died and not the ice, the ice doesn't have to do anything
        if (deathReason == GameManager.DeathReason.PlayerDie) return;

        if (iceDeathParticles)
            Instantiate(iceDeathParticles, transform.position, Quaternion.identity);

        if (myMesh) myMesh.SetActive(false);
        if (myCollider) myCollider.enabled = false;
        if (myRb) myRb.isKinematic = true;
    }

    private void Won(int tmp)
    {
        // Disable the ice once inside the win zone

        if (myMesh) myMesh.SetActive(false);
        if (myCollider) myCollider.enabled = false;
        if (myRb) myRb.isKinematic = true;
    }

    private void Respawn(Vector3 myRespawnPos, Vector3 playerRespawnPos)
    {
        if (!myRb)
        {
            Debug.LogWarning("Ice Block couldn't respawn because RigidBody is not set!");
            return;
        }

        coolingSources = 0;
        ChangeSize();

        if (Physics.Raycast(myRespawnPos, Vector3.down * heightRespawnCorrectionRaycastDistance,
            out RaycastHit hit, heightRespawnCorrectionRaycastDistance, ~ignoredMasksForGround))
        {
            // Correcting respawn height position
            float halfHeight = transform.localScale.y / 2;
            myRb.position = myRespawnPos + Vector3.down * (hit.distance - halfHeight);
        }
        else
        {
            myRb.position = myRespawnPos;
        }

        myRb.rotation = Quaternion.identity;

        if (myMesh) myMesh.SetActive(true);
        if (myCollider) myCollider.enabled = true;
        
        myRb.isKinematic = false;
        myRb.linearVelocity = Vector3.zero;
        myRb.angularVelocity = Vector3.zero;
    }

    private void OnDestroy()
    {
        if (fanScript)
        {
            fanScript.StartCoolingIce -= StartedCooling;
            fanScript.StopCoolingIce -= StoppedCooling;
        }
        if (GameManager.Instance)
        {
            GameManager.Instance.GameLost -= Lost;
            GameManager.Instance.GameWon -= Won;
            GameManager.Instance.Respawned -= Respawn;
        }
    }
}
