using System.Collections;
using UnityEngine;

public class CarPoints : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float timeWaitingForTurn = 1f;
    [SerializeField] private Transform[] movementPoints;
    [SerializeField] private float minimumDistance = 0.1f;
    [SerializeField] private float brakeDistance = 2f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float rotationAcceleration = 10f;

    public bool willDisapear = true;
    private int nextTarget;
    private bool canMove = true;
    private Vector3 currentDir;

    private void Start()
    {
        if (movementPoints.Length < 2)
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
        float distancia = Vector3.Distance(transform.position, movementPoints[nextTarget].position);

        float factorFrenado = 1f;
        if (distancia < brakeDistance)
            factorFrenado = Mathf.Lerp(0.2f, 1f, Mathf.Clamp01(distancia / brakeDistance));
        float currentSpeed = movementSpeed * factorFrenado;

        currentDir = Vector3.MoveTowards(currentDir,
            (movementPoints[nextTarget].position - transform.position).normalized * currentSpeed,
            acceleration * Time.deltaTime);

        transform.position += currentDir * Time.deltaTime;
        if (distancia < minimumDistance)
        {
            StartCoroutine(WaitToTurn());
        }
        FaceTarget();
    }

    IEnumerator WaitToTurn()
    {
        canMove = false;
        yield return new WaitForSeconds(timeWaitingForTurn);
        canMove = true;
        nextTarget += 1;
        if (nextTarget >= movementPoints.Length)
        {
            nextTarget = 0;
            if (willDisapear)
                Destroy(gameObject);
        }
    }

    private void FaceTarget()
    {
        Vector3 direction = (movementPoints[nextTarget].position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation =
                Quaternion.RotateTowards(transform.rotation, targetRotation, rotationAcceleration * Time.deltaTime); ;
        }
    }
}
