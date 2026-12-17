using UnityEngine;

public class Kebab : MonoBehaviour
{
    public float velocity = 300f;
    public GameObject rotatingModel;
    [SerializeField] private GameObject grabParticles;

    [Header("CoinIndex")]
    [SerializeField] private bool autoIndex = true;
    [SerializeField] private int coinIndex = 0;
    [SerializeField] private bool dontDisappearIfGrabbedBefore = false;
    [SerializeField] private float iceLifeRestored = 0.05f;

    private float randomStartDeviation;

    private void Start()
    {
        if (autoIndex)
            coinIndex = transform.GetSiblingIndex();

        if (PlayerPrefs.GetInt("CoinGrabbed:" + GameManager.currentLevelNum
            + ":" + coinIndex, 0) == 1
            && !dontDisappearIfGrabbedBefore)
        {
            Destroy(gameObject);
        }

        randomStartDeviation = Random.value * 1000;
    }

    void Update()
    {
        if (rotatingModel != null)
        {
            float z = Mathf.PingPong(Time.time + randomStartDeviation, 1f);
            Vector3 axis = new Vector3(1, 1, z);
            rotatingModel.transform.Rotate(axis, 0.2f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock"))
            return;

        GameManager.Instance.AddCoins(lifeAdded: iceLifeRestored);
        PlayerPrefs.SetInt("CoinGrabbed:" + GameManager.currentLevelNum
            + ":" + coinIndex, 1);

        if (grabParticles)
            Destroy(Instantiate(grabParticles, transform.position, Quaternion.identity), 5);

        Destroy(gameObject);
    }
}
