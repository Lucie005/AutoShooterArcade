using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panneaux")]
    public GameObject gameOverPanel;
    public GameObject mainMenuPanel;
    public GameObject levelClearPanel;

    [Header("Textes")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI menuHighScoreText;
    public TextMeshProUGUI gameOverHighScoreText; 
    public TextMeshProUGUI waveAnnouncerText;
    public TextMeshProUGUI starsText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ShowMainMenu();
        if (waveAnnouncerText != null) waveAnnouncerText.gameObject.SetActive(false);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        if (levelClearPanel != null) levelClearPanel.SetActive(false);

        // Affiche le record directement sur le menu principal
        int savedScore = PlayerPrefs.GetInt("HighScore", 0);
        if (menuHighScoreText != null) menuHighScoreText.text = $"Meilleur Score : {savedScore}";

        Time.timeScale = 0f;
    }

    public void ShowWaveAnnouncement(string message)
    {
        StartCoroutine(WaveAnnouncementRoutine(message));
    }

    private IEnumerator WaveAnnouncementRoutine(string message)
    {
        waveAnnouncerText.text = message;
        waveAnnouncerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        waveAnnouncerText.gameObject.SetActive(false);
    }

    public void ShowLevelClear(int stars)
    {
        levelClearPanel.SetActive(true);
        starsText.text = $"PERFORMANCE : {stars} / 3";
        Time.timeScale = 0f;
    }

    public void OnNextLevelButtonPressed()
    {
        levelClearPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowGameOver(int finalScore, int bestScore, bool isNewRecord)
    {
        gameOverPanel.SetActive(true);
        mainMenuPanel.SetActive(false);

        if (finalScoreText != null) finalScoreText.text = $"Score : {finalScore}";

        if (gameOverHighScoreText != null)
        {
            if (isNewRecord)
                gameOverHighScoreText.text = "NOUVEAU RECORD !";
            else
                gameOverHighScoreText.text = $"Meilleur Score : {bestScore}";
        }
    }

    public void OnStartButtonPressed()
    {
        mainMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OnRestartButtonPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}