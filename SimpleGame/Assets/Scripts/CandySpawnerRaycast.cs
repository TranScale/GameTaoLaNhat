using UnityEngine;

public class CandySpawnerRaycast : MonoBehaviour
{
    [Header("Cài đặt Kẹo")]
    public GameObject candyPrefab; 
    public float heightOffset = 0.5f; 

    [Header("Cài đặt Spawn")]
    public LayerMask groundLayer; 
    public float minTime = 2f;    
    public float maxTime = 5f;   

    [Header("Phạm vi phía trước")]
    public float minX = 10f; 
    public float maxX = 20f; 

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
            TrySpawnCandy();

            timer = 0;
            timeToSpawn = Random.Range(minTime, maxTime);
        }
    }

    void TrySpawnCandy()
    {
        float randomDist = Random.Range(minX, maxX);
        float spawnX = transform.position.x + randomDist;

        Vector2 rayOrigin = new Vector2(spawnX, transform.position.y + 10f);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, 20f, groundLayer);

        if (hit.collider != null)
        {
            Vector3 spawnPos = new Vector3(hit.point.x, hit.point.y + heightOffset, 0);
            Instantiate(candyPrefab, spawnPos, Quaternion.identity);
            Debug.DrawLine(rayOrigin, hit.point, Color.red, 2f);
        }
    }
}