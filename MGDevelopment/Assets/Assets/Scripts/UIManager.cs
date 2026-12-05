using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static bool isGameActive = false;
    public static bool isPaused = false;
    public AudioManager audioManager;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject hudPanel;
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject playerCar;

    [Header("Score Manager")]
    public ScoreManager scoreManager;

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        isGameActive = false;
        isPaused = false;
        mainMenuPanel.SetActive(true);
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);

        if (playerCar != null)
        {
            playerCar.SetActive(false);
        }
    }

    public void StartGame()
    {
        isGameActive = true;
        isPaused = false;
        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);

        if (playerCar != null)
        {
            playerCar.transform.position = new Vector3(0f, -3.5f, 0f);
            playerCar.SetActive(true);
        }

        if (scoreManager != null) {
            scoreManager.ResetScore();
        }

        audioManager.PlayButtonClick();
    }

    public void ShowGameOver()
    {
        isGameActive = false;
        isPaused = false;

        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        pausePanel.SetActive(false);

        if (playerCar != null)
        {
            playerCar.SetActive(false);
        }

        if (scoreManager != null) {
            scoreManager.OnGameOver();
        }
    }

    public void RestartGame()
    {
        isGameActive = true;
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        audioManager.PlayButtonClick();
    }

    public void PauseGame() {
        if (!isGameActive || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        pausePanel.SetActive(true);
        audioManager.PlayButtonClick();
    }

    public void ResumeGame() {
        isPaused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        audioManager.PlayButtonClick();
    }

    private void OnApplicationPause(bool pauseStatus) {
        if (pauseStatus && isGameActive) {
            PauseGame();
        }
    }

    private void OnApplicationFocus(bool hasFocus) {
        if (!hasFocus && isGameActive) {
            PauseGame();
        }
    }
}
