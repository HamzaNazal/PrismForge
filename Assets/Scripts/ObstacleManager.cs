using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleManager : MonoBehaviour
{
    private float minSpawnRate = 1.13f;
    private float maxSpawnRate = 2f;
    private float rampUpSpeed = 0.003f;
    
    private float currentSpawnRate;
    private float spawnTimer;

    private GameObject prism;
    
    private GameObject obstaclePrefab;
    public List<GameObject> obstacles;
    
    public static ObstacleManager Instance;

    void Awake() => Instance = this;

    void Start()
    {
        prism = GameObject.Find("Prism");

        if (GameColors.currentDifficultyIndex == 0)
        {
            maxSpawnRate = 3f;
            minSpawnRate = 2f;
            rampUpSpeed = 0.003f;
        }
        else if (GameColors.currentDifficultyIndex == 1)
        {
            maxSpawnRate = 2f;
            minSpawnRate = 1.5f;
            rampUpSpeed = 0.004f;
        }
        else
        {
            maxSpawnRate = 1.5f;
            minSpawnRate = 0.9f;
            rampUpSpeed = 0.006f;
        }
        
        currentSpawnRate = maxSpawnRate;
    }

    void Update()
    {
        currentSpawnRate = Mathf.Max(minSpawnRate, currentSpawnRate - (rampUpSpeed * Time.deltaTime));
        
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && prism != null)
        {
            SpawnObstacle();
            spawnTimer = currentSpawnRate;
        }
    }
    void SpawnObstacle()
    {
        obstaclePrefab = obstacles[Random.Range(0, obstacles.Count)];
        
        float x = Random.Range(-3.5f, 3.5f);
        float y = Random.Range(-5.5f, 5.5f);
        float state = Random.Range(0, 4);
        if (state == 0)
        {
            y = 5.2f;
        } else if (state == 1)
        {
            y = -5.2f;
        } else if (state == 2)
        {
            x = 3.12f;
        } else if (state == 3)
        {
            x = -3.12f;
        }

        Vector2 position = new Vector2(x, y);
        Instantiate(obstaclePrefab, position, Quaternion.identity);
    }

}
