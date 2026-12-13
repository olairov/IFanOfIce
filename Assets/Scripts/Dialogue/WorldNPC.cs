using UnityEngine;

public class WorldNPC : MonoBehaviour
{
    private Camera cam;

    [Header("Opciones")]
    [Tooltip("Si está activo, solo rota en el eje Y (útil para sprites de personajes/árboles)")]
    [SerializeField] private bool onlyAxisY = true;

    [Tooltip("Invierte la dirección si el sprite se ve al revés")]
    [SerializeField] private bool invert = false;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null) return;
        }

        if (onlyAxisY)
        {
            // Solo rota horizontalmente, mantiene el objeto "de pie"
            Vector3 direccion = cam.transform.position - transform.position;
            direccion.y = 0;

            if (direccion.sqrMagnitude > 0.001f)
            {
                Quaternion rotacion = Quaternion.LookRotation(invert ? -direccion : direccion);
                transform.rotation = rotacion;
            }
        }
        else
        {
            // Mira directamente a la cámara en todos los ejes
            transform.LookAt(transform.position + cam.transform.rotation * (invert ? Vector3.back : Vector3.forward),
                cam.transform.rotation * Vector3.up);
        }
    }
}
