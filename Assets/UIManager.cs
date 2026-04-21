using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI finalTimeText;
    public TextMeshProUGUI currentFruitText;
    public TextMeshProUGUI winFruitText;
    public TextMeshProUGUI loseFruitText;

    private bool shown = false;

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    void Update()
    {
        if (GameController.gameOver && !shown)
        {
            shown = true;
            ShowResult();
        }

        if (currentFruitText != null)
        {
            currentFruitText.text = $"{GameController.CollectedCount}/{GameController.TotalCollectables}";
        }

    }

    void ShowResult()
    {
        float time = Timer.finalTime;
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        string fruitText = $"{GameController.CollectedCount}/{GameController.TotalCollectables}";

        if (finalTimeText != null)
            finalTimeText.text = $"Time: {minutes:00}:{seconds:00}";

        if (GameController.playerWon)
        {
            if (winPanel != null) winPanel.SetActive(true);
        }
        else
        {
            if (losePanel != null) losePanel.SetActive(true);
        }

        if (winFruitText != null) winFruitText.text = fruitText;
        if (loseFruitText != null) loseFruitText.text = fruitText;

        Time.timeScale = 0f;
    }
}