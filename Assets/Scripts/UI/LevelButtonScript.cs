using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonScript : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private string levelName = "LevelName";
    [SerializeField] private int totalCoinsInLevel = 10;

    [Header("References")]
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text levelCoinsText;
    [SerializeField] private CanvasGroup completedImage;

    void Start()
    {
        if (levelNumberText)
        {
            levelNumberText.text = levelIndex.ToString();
        }

        if (levelNameText)
        {
            levelNameText.text = levelName;
        }

        if (levelCoinsText)
        {
            int coins = PlayerPrefs.GetInt("MoneyInLevel:" + levelIndex, 0);
            levelCoinsText.text = coins.ToString() + "/" + totalCoinsInLevel.ToString();
        }

        if (completedImage)
        {
            if (PlayerPrefs.GetInt("LevelCompleted:" + levelIndex, 0) == 1)
                completedImage.alpha = 1;
            else
                completedImage.alpha = 0;
        }
    }

    public void LevelPressed()
    {
        if (!MenuManager.Instance)
            return;

        MenuManager.Instance.LoadGame(levelIndex);
    }
}
