using UnityEngine;

public class RaycastPusher : MonoBehaviour
{
    private ParticlesContainer particles;
    public float rayDistance = 10f;
    public string targetTag = "IceBlock";
    public float pushForce = 15f;
    public ForceMode forceMode = ForceMode.Force;
    public bool isHot;
    public bool showDebugRay = true;
    public Vector3 pushOrigin = Vector3.zero;
    [SerializeField] private Rigidbody iceRb;

    [Header("Modo intermitente")]
    public bool intermitente = false;
    public float tiempoEncendido = 1f;
    public float tiempoApagado = 1f;

    [Header("Indicador visual")]
    public GameObject airIndicator; // <-- Asigna el objeto en el inspector

    private float timer = 0f;
    private bool activo = true;

    void Start()
    {
        pushOrigin = transform.position;
        particles = GetComponent<ParticlesContainer>();

        // Estado inicial del indicador
        if (airIndicator != null)
            airIndicator.SetActive(activo);
    }

    void FixedUpdate()
    {
        bool nuevoEstado = activo;

        if (intermitente)
        {
            timer += Time.fixedDeltaTime;
            if (activo && timer >= tiempoEncendido)
            {
                nuevoEstado = false;
                timer = 0f;
            }
            else if (!activo && timer >= tiempoApagado)
            {
                nuevoEstado = true;
                timer = 0f;
            }
        }
        else
        {
            nuevoEstado = true;
        }

        if (nuevoEstado != activo)
        {
            activo = nuevoEstado;
            if (activo) particles.EnableParticles();
            else particles.DisableParticles();

            // Activa o desactiva el indicador visual
            if (airIndicator != null)
                airIndicator.SetActive(activo);
        }

        if (!activo) return;

        Vector3 direction = transform.right;
        Vector3 origin = pushOrigin;
        Ray ray = new Ray(origin, direction);
        RaycastHit hit;

        if (showDebugRay)
        {
            Debug.DrawRay(origin, direction * rayDistance, Color.red);
        }

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            if (!hit.collider.CompareTag(targetTag)) return;
            if (iceRb == null) return;

            iceRb.AddForce(direction * pushForce, forceMode);

            if (isHot && GameManager.Instance != null)
            {
                GameManager.Instance.DamageIceBlock(Time.deltaTime * pushForce);
            }
        }
    }
}
