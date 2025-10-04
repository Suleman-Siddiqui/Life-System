using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Events;

public class LifeSystem : MonoBehaviour
{
    [Header("Life Settings")]
    [SerializeField] private int maxLives = 5;
    [SerializeField] private int currentLives;
    [SerializeField] private int minutesPerLife = 30; // regen interval

    [Header("Infinite Life Settings")]
    [SerializeField] private bool hasInfiniteLife = false;
    private DateTime infiniteLifeEndTime;

    private DateTime nextLifeTime; // when next life will be added

    private const string KEY_LIVES = "CurrentLives";
    private const string KEY_INFINITE_END = "InfiniteLifeEnd";
    private const string KEY_NEXT_LIFE = "NextLifeTime";

    [Header("UI References")]
    public Text[] livesText;
    public Text[] nextLifeTimerText;
    public GameObject[] infiniteIcon;
    
    public UnityEvent lifeAddCallBack;
    public UnityEvent InfiniteLifeAddCallBack;



    #region UNITY LIFE CYCLE

    private void Awake()
    {
        LoadLifeData();
    }

    private void Update()
    {
        CheckInfiniteLifeStatus();
        RegenerateLives();
        UpdateUI();

    }
    

    #endregion
  
    #region USE AND GRANT INFINITE LIFE

    [ContextMenu("UseLife")]
    public bool UseLife()
    {
        if (hasInfiniteLife)
        {
            Debug.Log("Infinite life active → no deduction!");
            return true;
        }

        if (currentLives > 0)
        {
            currentLives--;
            if (currentLives < maxLives && nextLifeTime == DateTime.MinValue)
            {
                nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
            }

            SaveLifeData();
            return true;
        }

        Debug.Log("No lives left!");
        return false;
    }

    public void AddLife(int amount = 1)
    {
        currentLives = Mathf.Min(currentLives + amount, maxLives);

        if (currentLives >= maxLives)
            nextLifeTime = DateTime.MinValue; // stop regen

        SaveLifeData();
        lifeAddCallBack?.Invoke();
    }

    public void GrantInfiniteLifeInMinutes(int minutes)
    {
        hasInfiniteLife = true;
        infiniteLifeEndTime = DateTime.Now.AddMinutes(minutes);
        SaveLifeData();
        lifeAddCallBack?.Invoke();
    }
  
    public void GrantInfiniteLifeInHour(double hour)
    {
        hasInfiniteLife = true;
        infiniteLifeEndTime = DateTime.Now.AddHours(hour);
        SaveLifeData();
        lifeAddCallBack?.Invoke();
    }
    

    #endregion
   
    #region INTERNAL -REGENRATE LIVES

    private void CheckInfiniteLifeStatus()
    {
        if (hasInfiniteLife && DateTime.Now >= infiniteLifeEndTime)
        {
            hasInfiniteLife = false;
            SaveLifeData();
            Debug.Log("Infinite life expired!");
        }
    }

    private void RegenerateLives()
    {
        if (currentLives >= maxLives || hasInfiniteLife) return;

        if (nextLifeTime != DateTime.MinValue && DateTime.Now >= nextLifeTime)
        {
            currentLives++;
            if (currentLives < maxLives)
            {
                nextLifeTime = DateTime.Now.AddMinutes(minutesPerLife);
            }
            else
            {
                nextLifeTime = DateTime.MinValue;
            }

            SaveLifeData();
        }
    }

    #endregion

    #region SAVE AND LOAD

    private void SaveLifeData()
    {
        PlayerPrefs.SetInt(KEY_LIVES, currentLives);
        PlayerPrefs.SetString(KEY_INFINITE_END, infiniteLifeEndTime.ToBinary().ToString());
        PlayerPrefs.SetString(KEY_NEXT_LIFE, nextLifeTime.ToBinary().ToString());
        PlayerPrefs.Save();
    }

    private void LoadLifeData()
    {
        currentLives = PlayerPrefs.GetInt(KEY_LIVES, maxLives);

        // Infinite Life
        string endTimeString = PlayerPrefs.GetString(KEY_INFINITE_END, "");
        if (!string.IsNullOrEmpty(endTimeString))
        {
            long binary = Convert.ToInt64(endTimeString);
            infiniteLifeEndTime = DateTime.FromBinary(binary);
            hasInfiniteLife = DateTime.Now < infiniteLifeEndTime;
        }

        // Next Life Regen
        string nextLifeString = PlayerPrefs.GetString(KEY_NEXT_LIFE, "");
        if (!string.IsNullOrEmpty(nextLifeString))
        {
            long binary = Convert.ToInt64(nextLifeString);
            nextLifeTime = DateTime.FromBinary(binary);

            // check if offline time gave extra lives
            while (currentLives < maxLives && DateTime.Now >= nextLifeTime)
            {
                currentLives++;
                if (currentLives < maxLives)
                    nextLifeTime = nextLifeTime.AddMinutes(minutesPerLife);
                else
                    nextLifeTime = DateTime.MinValue;
            }
        }
    }

    #endregion
    
    #region UI TEXT UPDATE

    private void UpdateUI()
    {
        LifeCountShowOnText();
        if (hasInfiniteLife)
        {
            TimeSpan remaining = infiniteLifeEndTime - DateTime.Now;
            // infiniteLifeText.text = $"Infinite: {remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
            var timerText = $"{remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
            NextTimerShowOnText(timerText);
            ActiveInfiniteIcon(true);
        }
        else
        {
            ActiveInfiniteIcon(false);
            if (currentLives < maxLives && nextLifeTime != DateTime.MinValue)
            {
                TimeSpan remaining = nextLifeTime - DateTime.Now;
                if (remaining.TotalSeconds < 0) remaining = TimeSpan.Zero;

                // nextLifeTimerText.text = $"Next Life: {remaining.Minutes:D2}:{remaining.Seconds:D2}";
                var timerText= $"{remaining.Minutes:D2}:{remaining.Seconds:D2}";
                NextTimerShowOnText(timerText);
            }
            else
            {
                NextTimerShowOnText("Life Full");
            } 
        }
    }

    private void LifeCountShowOnText()
    {
        if (livesText.Length <= 0) return;
        foreach (var lifeText in livesText)
        {
            lifeText.text=  $"{currentLives}/{maxLives}";
        }
    }
  
    private void NextTimerShowOnText(string timer)
    {
        if (nextLifeTimerText.Length <= 0) return;
        foreach (var timerText in nextLifeTimerText)
        {
            timerText.text = timer;
            timerText.gameObject.SetActive(!IsInfiniteLifeActive());
        }
    }

    private void ActiveInfiniteIcon(bool state)
    {
        if (infiniteIcon.Length <= 0) return;
        foreach (var icon in infiniteIcon)
        {
            icon.gameObject.SetActive(state);
        }
    }

    #endregion

    // Public Getters (if needed by other scripts)
    public int GetCurrentLives() => currentLives;
    public bool IsInfiniteLifeActive() => hasInfiniteLife;
    public TimeSpan GetInfiniteLifeRemaining() => hasInfiniteLife ? infiniteLifeEndTime - DateTime.Now : TimeSpan.Zero;
}
