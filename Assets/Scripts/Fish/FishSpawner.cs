using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [Header("Fish Prefabs")] [SerializeField]
    private GameObject[] fishPrefabs;

    [Header("Spawn Area Settings")] [SerializeField]
    private float spawnAreaWidth = 10f;

    [SerializeField] private float spawnAreaHeight = 5f;
    [SerializeField] private float minDistanceBetweenFishY = 1f;

    [Header("Spawn Settings")] [SerializeField]
    private int fishCount = 10;

    [SerializeField] private float maxSpawnY = -1f;
    [SerializeField] private Transform fishesParent;

    private void Start()
    {
        SpawnFishes();
    }

    private void SpawnFishes()
    {
        float lastSpawnedY = maxSpawnY;

        for (int i = 0; i < fishCount; i++)
        {
            GameObject randomFishPrefab = fishPrefabs[Random.Range(0, fishPrefabs.Length)];

            float randomX = Random.Range(-spawnAreaWidth, spawnAreaWidth);

            float spawnY = lastSpawnedY -
                           Random.Range(minDistanceBetweenFishY, minDistanceBetweenFishY * Random.Range(0.2f, 2.5f));

            if (spawnY < -spawnAreaHeight / 2f)
            {
                break;
            }

            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

            Instantiate(randomFishPrefab, spawnPosition, Quaternion.identity, fishesParent);

            lastSpawnedY = spawnY;
        }
    }
}