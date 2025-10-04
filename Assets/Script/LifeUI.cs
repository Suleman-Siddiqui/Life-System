using UnityEngine;
using UnityEngine.UI;
using System;

public class LifeUI : MonoBehaviour
{
    [Header("References")]
    public LifeSystem lifeSystem;

    [Header("UI Texts")]
    public Text livesText;
    public Text infiniteLifeText;

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Show current lives
        livesText.text = $"Lives: {lifeSystem.GetCurrentLives()}/{5}"; // replace 5 with lifeSystem max if public

        // Show infinite life info
        if (lifeSystem.IsInfiniteLifeActive())
        {
            TimeSpan remaining = lifeSystem.GetInfiniteLifeRemaining();
            string timeFormatted = string.Format("{0:D2}:{1:D2}:{2:D2}",
                remaining.Hours, remaining.Minutes, remaining.Seconds);

            infiniteLifeText.text = $"Infinite Life: {timeFormatted}";
        }
        else
        {
            infiniteLifeText.text = "Infinite Life: Inactive";
        }
    }
}