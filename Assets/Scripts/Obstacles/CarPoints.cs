using System.Collections;
using UnityEngine;

public class CarPoints : MonoBehaviour
{
    [SerializeField] private float velocidadMovimiento = 5f;
    [SerializeField] private float timeWaitingForTurn = 1f;
    [SerializeField] private Transform[] puntosMovimiento;
    [SerializeField] private float distanciaMinima = 0.1f;
    [SerializeField] private float distanciaFrenado = 2f; 

    public bool willDisapear = false;
    private int nextTarget;
    private bool canMove = true;

    private void Start()
    {
        if (puntosMovimiento.Length < 2)
        {
            Debug.LogWarning("Not enough movement points assigned to Moving Platform!");
        }
        FaceTarget();
    }

    private void FixedUpdate()
    {
        if (canMove) Move();
    }

    void Move()
    {
        float distancia = Vector3.Distance(transform.position, puntosMovimiento[nextTarget].position);

        float factorFrenado = 1f;
        if (distancia < distanciaFrenado)
        {
            factorFrenado = Mathf.Lerp(0.2f, 1f, distancia / distanciaFrenado);
        }
        float velocidadActual = velocidadMovimiento * factorFrenado;
        transform.position = Vector3.MoveTowards(transform.position, puntosMovimiento[nextTarget].position, velocidadActual * Time.deltaTime);
        if (distancia < distanciaMinima)
        {
            StartCoroutine(WaitToTurn());
        }
    }

    IEnumerator WaitToTurn()
    {
        canMove = false;
        yield return new WaitForSeconds(timeWaitingForTurn);
        canMove = true;
        nextTarget += 1;
        if (nextTarget >= puntosMovimiento.Length)
        {
            nextTarget = 0;
            if (willDisapear)
            {
                 Destroy(this.gameObject);

            }
        }
        FaceTarget();
    }

    private void FaceTarget()
    {
        Vector3 direction = puntosMovimiento[nextTarget].position - transform.position;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = lookRotation;
        }
    }
}
