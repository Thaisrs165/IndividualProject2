using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timeLimit = 10f;
    private float timeRemaining;
    private bool running = false;

    public static float finalTime;
    public TextMeshProUGUI timerText;

    void Start()
    {
        GameController.Init();
        timeRemaining = 10f;
        finalTime = 0f;
        running = true;
        UpdateUI();
    }

    void Update()
    {
        if (!running) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateUI();

            if (GameController.gameOver)
            {
                running = false;
                finalTime = 10f - timeRemaining;
                return;
            }
        }
        else
        {
            timeRemaining = 0;
            running = false;
            finalTime = timeLimit - timeRemaining;
            UpdateUI();
            GameController.TimeUp();
        }
    }

    void UpdateUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}