using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI hudScoreText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI speedText;

    public float scorePerSecond = 10f;

    public static float gameSpeedMultiplier = 1f;
    public float maxSpeedMultiplier = 2.5f;
    public float speedIncreaseRate = 0.02f;

    private float currentScore = 0f;
    private int savedHighScore = 0;

    void Start() {
        savedHighScore = PlayerPrefs.GetInt("ApexWeaver_HighScore", 0);
        gameSpeedMultiplier = 1f;
    }

    void Update() {
        if (UIManager.isGameActive) {
            currentScore += scorePerSecond * Time.deltaTime;

            if (hudScoreText != null) {
                hudScoreText.text = "Score: " + Mathf.FloorToInt(currentScore).ToString();
            }

            if (gameSpeedMultiplier < maxSpeedMultiplier) {
                gameSpeedMultiplier += speedIncreaseRate * Time.deltaTime;
            }

            if (speedText != null) {
                speedText.text = gameSpeedMultiplier.ToString("F1") + "x Speed";
            }
        }
    }

    public void OnGameOver() {
        int finalScore = Mathf.FloorToInt(currentScore);

        if (finalScore > savedHighScore) {
            savedHighScore += finalScore;
            PlayerPrefs.SetInt("ApexWeaver_HighScore", savedHighScore);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null) {
            finalScoreText.text = "Final Score: " + finalScore.ToString();
        }

        if (highScoreText != null) {
            highScoreText.text = "High Score: " + savedHighScore.ToString();
        }
    }

    public void ResetScore() {
        currentScore = 0f;

        if (hudScoreText != null) {
            hudScoreText.text = "Score: 0";
        }
    }
}
