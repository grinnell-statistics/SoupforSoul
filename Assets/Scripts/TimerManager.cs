using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    public static TimerManager Instance;

    private float timeRemaining;
    private bool isRunning = false;
    private int lastCountdownSecond = -1;

    private void Awake()
    {
        Instance = this;
    }

    public void StartTimer(float duration)
    {
        timeRemaining = duration;
        isRunning = true;
        lastCountdownSecond = -1;

        timerText.text = "TIMER: " +
            Mathf.CeilToInt(timeRemaining);
    }

    private void Update()
    {
        if (!isRunning)
            return;

        timeRemaining -= Time.deltaTime;

        timeRemaining = Mathf.Max(0f, timeRemaining);

        int seconds = Mathf.CeilToInt(timeRemaining);

        // Play countdown sound once per second
        if (seconds <= 5 && seconds > 0 &&
            seconds != lastCountdownSecond)
        {
            SoundManager.Instance.PlayCountdownSound();
            lastCountdownSecond = seconds;
        }

        timerText.text = "TIMER: " + seconds;

        // End the level when time runs out
        if (timeRemaining <= 0)
        {
            isRunning = false;

            Debug.Log("End level is being called rn...");

            LevelManager.Instance.EndLevel();
        }
    }
}