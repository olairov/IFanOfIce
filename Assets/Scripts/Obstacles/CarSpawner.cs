using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarSpawner : MonoBehaviour
{
    bool spawnCar = true;
    [Header("Prefabs de coches")]
    [SerializeField] private GameObject carA;
    [SerializeField] private GameObject carB;
    [SerializeField] private float tiempoVidaCoche = 8f;
    [SerializeField] private float velocidadCoche = 7f;
    [SerializeField] private float InitialCooldown = 1.5f;
    [SerializeField] private float SpanwCooldown = 3f;

    private List<GameObject> activeCars = new List<GameObject>();

    void Start()
    {
        StartCoroutine(CarCooldownRoutine());
    }

    void Update()
    {
        for (int i = activeCars.Count - 1; i >= 0; i--)
        {
            GameObject coche = activeCars[i];
            if (coche != null)
            {
                coche.transform.position += coche.transform.forward * velocidadCoche * Time.deltaTime;
            }
            else
            {
                activeCars.RemoveAt(i);
                if (i == activeCars.Count - 1) break;
                i--;
            }
        }
    }

    IEnumerator CarCooldownRoutine()
    {
        yield return new WaitForSeconds(InitialCooldown);

        while (spawnCar)
        {
            GameObject prefabElegido = (Random.value < 0.5f) ? carA : carB;

            GameObject coche = Instantiate(prefabElegido, transform.position, transform.rotation);
            activeCars.Add(coche);
            Destroy(coche, tiempoVidaCoche);

            yield return new WaitForSeconds(SpanwCooldown);
        }
    }
}
