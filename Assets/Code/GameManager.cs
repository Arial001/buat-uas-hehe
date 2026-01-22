using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Boss Settings")]
    public int killsToSpawnBoss = 20;
    public GameObject bossPrefab;
    public Vector3 bossSpawnPosition = new Vector3(0, 4f, 0);

    int enemyKillCount = 0;
    bool bossSpawned = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void OnEnemyKilled()
    {
        if (bossSpawned) return;

        enemyKillCount++;

        Debug.Log("Enemies defeated: " + enemyKillCount);

        if (enemyKillCount >= killsToSpawnBoss)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;

        // Stop enemy spawning
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
            spawner.enabled = false;

        Instantiate(bossPrefab, bossSpawnPosition, Quaternion.identity);

        Debug.Log("BOSS SPAWNED!");
    }
}
