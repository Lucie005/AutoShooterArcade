using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI bombText;
    public GameObject bombButton;
    private int highScore = 0;

    [Header("Stats")]
    public int maxHealth = 3;

    private int score = 0;
    private int currentHealth;
    private int currentLevel = 1;
    private int bombCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void AddScore(int pts) { score += pts; UpdateUI(); }
    public void SetLevel(int lvl) { currentLevel = lvl; UpdateUI(); }
    public int GetScore() => score;

    public void TakeDamage(int dmg)
    {
        currentHealth = Mathf.Max(0, currentHealth - dmg);
        UpdateUI();
        if (currentHealth <= 0) GameOver();
    }

    public void AddHealth(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateUI();
    }

    public void AddBomb() { bombCount++; UpdateUI(); }

    public bool UseBomb()
    {
        if (bombCount <= 0) return false;
        bombCount--;
        UpdateUI();
        return true;
    }

    public void ResetPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            PlayerShooter ps = player.GetComponent<PlayerShooter>();

            if (pc != null) pc.ResetStats();
            if (ps != null) ps.ResetStats();
        }

        bombCount = 0;
        currentHealth = maxHealth;
        UpdateUI();

        PowerUp[] leftoverPowerUps = FindObjectsOfType<PowerUp>();
        foreach (PowerUp p in leftoverPowerUps)
        {
            Destroy(p.gameObject);
        }

        Bullet[] leftoverBullets = FindObjectsOfType<Bullet>();
        foreach (Bullet b in leftoverBullets)
        {
            Destroy(b.gameObject);
        }
    }

    private void GameOver()
    {
        bool isNewRecord = false;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            isNewRecord = true;
        }

        if (UIManager.Instance != null)
            UIManager.Instance.ShowGameOver(score, highScore, isNewRecord);

        
        Enemy[] tousLesEnnemis = FindObjectsOfType<Enemy>();
        foreach (Enemy ennemi in tousLesEnnemis)
        {
            ennemi.Dance();
        }

        Time.timeScale = 0f;
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = score.ToString();
        if (levelText != null) levelText.text = $"Niveau {currentLevel}";
        if (healthText != null) healthText.text = currentHealth.ToString();

        bool hasBombs = bombCount > 0;
        if (bombText != null)
        {
            bombText.gameObject.SetActive(hasBombs);
            bombText.text = $"Bombes : {bombCount}";
        }
        if (bombButton != null)
            bombButton.SetActive(hasBombs);
    }

    public void LevelComplete()
    {
        int stars = 1;

        if (currentHealth == maxHealth)
            stars = 3;
        else if (currentHealth >= 2)
            stars = 2;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowLevelClear(stars);
    }
}