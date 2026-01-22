using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Cài đặt")]
    [SerializeField] private Transform player; 
    [SerializeField] private float spawnDistance = 50f; 
    [SerializeField] private List<Transform> levelPartPrefabs; 
    [SerializeField] private Transform initialStartPoint; 

    private Vector3 lastEndPosition;

    private void Awake()
    {
        lastEndPosition = initialStartPoint.position;

        SpawnLevelPart();
        SpawnLevelPart();
        SpawnLevelPart();
    }

    private void Update()
    {
        if (Vector3.Distance(player.position, lastEndPosition) < spawnDistance)
        {
            SpawnLevelPart();
        }
    }

    private void SpawnLevelPart()
    {
        Transform chosenLevelPart = levelPartPrefabs[Random.Range(0, levelPartPrefabs.Count)];
        Transform lastLevelPartTransform = Instantiate(chosenLevelPart, lastEndPosition, Quaternion.identity);
        Transform endPositionTransform = lastLevelPartTransform.Find("EndPoint");

        if (endPositionTransform != null)
        {
            lastEndPosition = endPositionTransform.position;
        }
        else
        {
            Debug.LogError("Lỗi: Prefab này chưa có cái 'EndPoint kìa ông ơi!");
        }
    }
}