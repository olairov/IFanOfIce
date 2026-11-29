using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class IceHealth : MonoBehaviour
{
    private IceBlock iceScript;
    [SerializeField] private Image thermostat;
    [SerializeField] private Image thermostatDot;
    [SerializeField] private TMP_Text healthText;

    [SerializeField] private Color coolColor = Color.blue;
    [SerializeField] private Color hotColor = Color.red;

    private void Start()
    {
        if (GameManager.Instance)
            iceScript = GameManager.Instance.iceScript;
    }

    void Update()
    {
        UpdateText();
        UpdateThermostat();
    }

    void UpdateText()
    {
        if (!GameManager.Instance || !healthText) return;

        float percentage = (GameManager.Instance.GetLife /
            GameManager.Instance.GetMaxLife) * 100f;
        percentage = Mathf.Clamp(percentage, 0f, 100f);
        healthText.text = (int)percentage + "%";
    }

    void UpdateThermostat()
    {
        if (thermostat == null || iceScript == null) return;

        float temperatureLerp = Mathf.Clamp01(iceScript.HeatingProcessLerp);
        Color currentColor = Color.Lerp(coolColor, hotColor, temperatureLerp);

        thermostat.fillAmount = temperatureLerp;
        thermostat.color = currentColor;
        if (thermostatDot) thermostatDot.color = currentColor;
    }
}
