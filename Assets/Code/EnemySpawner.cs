using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    public int enemiesPerSpawn = 1;

    [Header("Spawn Area")]
    public float spawnXMin = -3f;
    public float spawnXMax = 3f;
    public float spawnY = 6f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemies();
            timer = 0f;
        }
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < enemiesPerSpawn; i++)
        {
            float randomX = Random.Range(spawnXMin, spawnXMax);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
}
