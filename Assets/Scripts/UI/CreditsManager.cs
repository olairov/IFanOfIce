using UnityEngine;

public class CreditsManager : MonoBehaviour
{
    [SerializeField] private RectTransform textTransform;
    [SerializeField] private float Speed = 50f;

    float originalYPos = 0;

    void Start()
    {
        if (textTransform)
            originalYPos = textTransform.anchoredPosition.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (!textTransform) return;

        textTransform.anchoredPosition += new Vector2(0,
            Speed * Time.deltaTime);
    }

    public void ResetText()
    {
        if (!textTransform) return;
        textTransform.anchoredPosition =
            new Vector2(0, originalYPos);
    }
}
