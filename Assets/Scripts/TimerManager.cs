using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimerManager : MonoBehaviour
{
    [Header("Time Limit")]
    [SerializeField] float timeLimit = 300f;        
    float remainingTime;
    bool stopped = false;
    [Header("UI")]
    [SerializeField] TextMeshProUGUI timerText;    

    void Start()
    {
        remainingTime = timeLimit;
        UpdateTimerUI();
    }

    void Update()
    {
        if (stopped) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            stopped = true;
            SceneManager.LoadScene("GameOver");     
        }
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (!timerText) return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StopTimer()
    {
        stopped = true;
    }
}
