using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public GameObject[] itemPrefabs;

    public float obstacleSpawnInterval = 2f;
    public float itemSpawnInterval = 5f;

    public float obstacleMinY = -2f;
    public float obstacleMaxY = -1f;

    public float itemMinY = 0.5f;
    public float itemMaxY = 2f;

    public float spawnX = 12f;
    public float itemSpawnChance = 0.6f;

    private float obstacleTimer = 0f;
    private float itemTimer = 0f;

    void Update()
    {
        if (GameController.instance != null && GameController.instance.gameOver)
            return;

        obstacleTimer += Time.deltaTime;
        itemTimer += Time.deltaTime;

        if (obstacleTimer >= obstacleSpawnInterval)
        {
            obstacleTimer = 0f;
            SpawnObstacle();
        }

        if (itemTimer >= itemSpawnInterval)
        {
            itemTimer = 0f;

            if (Random.value < itemSpawnChance)
            {
                SpawnItem();
            }
        }
    }

    void SpawnObstacle()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
            return;

        int index = Random.Range(0, obstaclePrefabs.Length);
        float y = Random.Range(obstacleMinY, obstacleMaxY);

        Instantiate(obstaclePrefabs[index], new Vector2(spawnX, y), Quaternion.identity);
    }

    void SpawnItem()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0)
            return;

        int index = Random.Range(0, itemPrefabs.Length);
        float y = Random.Range(itemMinY, itemMaxY);

        Instantiate(itemPrefabs[index], new Vector2(spawnX, y), Quaternion.identity);
    }
}