using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarSpawner : MonoBehaviour
{
    bool spawnCar = true;
    [Header("Prefabs de coches")]
    public GameObject carA;
    public GameObject carB;
    public float tiempoVidaCoche = 8f;
    public float velocidadCoche = 7f;
    public float SpanwCooldown = 4f;

    private List<GameObject> cochesActivos = new List<GameObject>();

    void Start()
    {
        StartCoroutine(CarCooldownRoutine());
    }

    void Update()
    {
        for (int i = cochesActivos.Count - 1; i >= 0; i--)
        {
            GameObject coche = cochesActivos[i];
            if (coche != null)
            {
                coche.transform.position += coche.transform.forward * velocidadCoche * Time.deltaTime;
            }
            else
            {
                cochesActivos.RemoveAt(i);
            }
        }
    }

    IEnumerator CarCooldownRoutine()
    {
        while (spawnCar)
        {
            yield return new WaitForSeconds(SpanwCooldown);

            GameObject prefabElegido = (Random.value < 0.5f) ? carA : carB;

            GameObject coche = Instantiate(prefabElegido, transform.position, transform.rotation);
            cochesActivos.Add(coche);
            Destroy(coche, tiempoVidaCoche);
        }
    }
}
