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
    [SerializeField] private float disabledAlpha = 0.5f;
    [SerializeField] private bool WIP = false;

    [Header("References")]
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text levelCoinsText;
    [SerializeField] private CanvasGroup completedImage;
    [SerializeField] private CanvasGroup levelGroup;

    bool levelEnabled;

    void Start()
    {
        LoadInfo();

        if (MenuManager.Instance)
            MenuManager.Instance.GameDeleted += LoadInfo;
    }

    private void OnDestroy()
    {
        MenuManager.Instance.GameDeleted -= LoadInfo;
    }

    private void LoadInfo()
    {
        levelEnabled = !WIP &&
            PlayerPrefs.GetInt("LevelCompleted:" + (levelIndex - 1), 0) > 0
            || levelIndex <= 1;

        if (levelNumberText)
        {
            levelNumberText.text = levelIndex.ToString();
        }

        if (levelGroup && !levelEnabled)
        {
            levelGroup.alpha = disabledAlpha;
        }

        if (levelNameText)
        {
            if (levelEnabled)
                levelNameText.text = levelName;
            else
                levelNameText.text = "???";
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
        if (!levelEnabled || !MenuManager.Instance)
            return;

        MenuManager.Instance.LoadGame(levelIndex);
    }
}
