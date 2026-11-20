using UnityEngine;

public class IceBlock : MonoBehaviour
{
    [SerializeField] private FanSystem fanScript;

    [SerializeField] private float timeToStartMelting;
    [SerializeField] private float timeToStopMelting;
    [SerializeField] private float damagePerSecond;

    [SerializeField] private Material iceMat;
    [SerializeField] private Color coolColor, heatedColor;
    [SerializeField] private ParticlesContainer iceParticles, meltParticles;

    [SerializeField] private GameObject iceDeathParticles;
    [SerializeField] private float minSize = 0.15f;

    [SerializeField] private AudioSource myBreakingSound;

    private bool beingCooled;
    private float heatingProcessLerp;
    public float CoolingProcessLerp { get { return heatingProcessLerp; } }
    public float TotalTimeToStartMelting { get { return timeToStartMelting; } }

    public GameObject cube;

    private Vector3 originalSize;
    public float ActualHeight => Vector3.Lerp(
                Vector3.one * minSize,
                originalSize,
                GameManager.Instance.GetLife
            ).y;

    public static bool canBreak = true;

    void Start()
    {
        canBreak = true;
        originalSize = transform.localScale;
        if (iceParticles) iceParticles.DisableParticles();

        if(fanScript == null) return;
        fanScript.StartCoolingIce += StartedCooling;
        fanScript.StopCoolingIce += StoppedCooling;
        if (GameManager.Instance != null) GameManager.Instance.IceDestroyed += Destroyed;
    }

    void Update()
    {
        HeatingLerp();
        if (canBreak) LoosingLife();
        ChangeSize();

        if (GameManager.Instance != null)
            GameManager.Instance.SavedCubePos = transform.position;
    }

    void HeatingLerp()
    {
        // Handle time until the cube starts loosing life.
        if (beingCooled) heatingProcessLerp -= Time.deltaTime / timeToStopMelting;
        else heatingProcessLerp += Time.deltaTime / timeToStartMelting;
        heatingProcessLerp = Mathf.Clamp01(heatingProcessLerp);

        if (iceMat) iceMat.color = Color.Lerp(coolColor, heatedColor, heatingProcessLerp);
    }

    void LoosingLife()
    {
        // Damage if not being cooled
        if (!beingCooled && heatingProcessLerp >= 1)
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
        if (GameManager.Instance != null)
        {
            transform.localScale = Vector3.Lerp(
                Vector3.one * minSize,
                originalSize,
                GameManager.Instance.GetLife
            );
            if (GameManager.Instance.GetLife <= 0) MeltCompletely();
        }
    }

    public void StartedCooling()
    {
        beingCooled = true;
        if (iceParticles) iceParticles.EnableParticles();
        if (meltParticles) meltParticles.DisableParticles();
    }

    public void StoppedCooling()
    {
        beingCooled = false;
        if (iceParticles) iceParticles.DisableParticles();
    }

    void MeltCompletely()
    {
        if (GameManager.Instance != null) GameManager.Instance.IceBlockMelted();
        Destroyed();
        gameObject.SetActive(false);
    }

    private void Destroyed()
    {
        if (iceDeathParticles != null)
            Instantiate(iceDeathParticles, transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        if(fanScript != null)
        {
            fanScript.StartCoolingIce -= StartedCooling;
            fanScript.StopCoolingIce -= StoppedCooling;
        }
        if (GameManager.Instance != null) GameManager.Instance.IceDestroyed -= Destroyed;
    }
}
