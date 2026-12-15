using TMPro;
using UnityEngine;

public class CoinsCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;

    void Start()
    {
        if (!counterText)
        {
            Debug.LogWarning("Coins Counter: Counter Text Not Assigned");
            Destroy(gameObject);
        }

        if (GameManager.Instance)
        {
            counterText.text = GameManager.Instance.GetCoins().ToString();
            GameManager.Instance.CoinsChanged += UpdateCount;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance)
            GameManager.Instance.CoinsChanged -= UpdateCount;
    }

    void UpdateCount(int currentCoins)
    {
        if (GameManager.Instance)
            counterText.text = GameManager.Instance.GetCoins().ToString();
    }
}
