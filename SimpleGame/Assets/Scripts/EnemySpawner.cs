using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Danh sách Quái/Gai (Prefabs)")]
    public GameObject[] enemyPrefabs;

    [Header("Vị trí sinh quái")]
    public Transform spawnPoint;

    [Header("Thời gian chờ (Giây)")]
    public float minTime = 1.5f; 
    public float maxTime = 4.0f; 

    private float timer;
    private float timeToSpawn;

    void Start()
    {
        timeToSpawn = Random.Range(minTime, maxTime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timeToSpawn)
        {
            SpawnEnemy();
            timer = 0;
            timeToSpawn = Random.Range(minTime, maxTime);
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoint == null) return;
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        Instantiate(enemyPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
    }
}