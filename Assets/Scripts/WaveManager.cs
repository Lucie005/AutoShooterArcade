using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("Spawn")]
    public float spawnZ = 120f;
    public float spawnXRange = 13f;

    [Header("Équilibrage")]
    public int baseWavesPerLevel = 3;   // niveau 1 = 3 vagues
    public int baseEnemiesPerWave = 5;  // vague 1 = 5 ennemis
    public float timeBetweenEnemies = 0.5f;
    public float timeBetweenWaves = 4f;
    public float timeBetweenLevels = 6f;

    private int currentLevel = 1;

    private void Start()
    {
        StartCoroutine(GameLoop());
    }

    private IEnumerator GameLoop()
    {
        yield return new WaitUntil(() => Time.timeScale > 0);

        while (true)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SetLevel(currentLevel);
            GameManager.Instance.ResetPlayer();

            int wavesThisLevel = baseWavesPerLevel + (currentLevel - 1);

            for (int wave = 1; wave <= wavesThisLevel; wave++)
            {
                if (UIManager.Instance != null)
                {
                    if (wave == wavesThisLevel)
                        UIManager.Instance.ShowWaveAnnouncement("DERNIÈRE VAGUE !");
                    else
                        UIManager.Instance.ShowWaveAnnouncement($"VAGUE {wave}");
                }

                yield return StartCoroutine(SpawnWave(currentLevel, wave));

                yield return new WaitUntil(() =>
                    GameObject.FindGameObjectsWithTag("Enemy").Length == 0);

                if (wave < wavesThisLevel)
                    yield return new WaitForSeconds(timeBetweenWaves);
            }

            if (GameManager.Instance != null)
                GameManager.Instance.LevelComplete();

            yield return new WaitUntil(() => !UIManager.Instance.levelClearPanel.activeSelf);

            currentLevel++;
        }
    }

    private IEnumerator SpawnWave(int level, int waveNumber)
    {
        // DIFFICULTÉ : +5 ennemis par niveau, +3 par vague
        int count = baseEnemiesPerWave + ((level - 1) * 5) + ((waveNumber - 1) * 3);

        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(level);

            float currentSpawnRate = Mathf.Max(0.15f, timeBetweenEnemies - (level * 0.03f));
            yield return new WaitForSeconds(currentSpawnRate);
        }
    }

    private void SpawnEnemy(int level)
    {
        // On ajoute un décalage aléatoire sur l'axe Z pour la profondeur
        float randomX = Random.Range(-spawnXRange, spawnXRange);
        float randomZOffset = Random.Range(-3f, 3f);

        Vector3 spawnPos = new Vector3(randomX, 1f, spawnZ + randomZOffset);

        GameObject go = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        Enemy enemy = go.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.speed = Mathf.Min(12f, 2f + (level - 1) * 1.5f);
            enemy.health = 1 + (level - 1) * 2;

            // LOGIQUE DE DROP : Beaucoup plus punitif
            if (level == 1)
            {
                enemy.dropChance = 0f; // Tuto : 0%
            }
            else
            {
                // Niveau 2 commence à 10%. Augmente de 5% par niveau. Max 35% de chance.
                enemy.dropChance = Mathf.Min(0.35f, 0.10f + ((level - 2) * 0.05f));
            }
        }
    }
}