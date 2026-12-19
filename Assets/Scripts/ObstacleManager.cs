using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleManager : MonoBehaviour
{
    public enum ObstacleTypes
    {
        PhaseShifter,
        Orbiter,
        Stutter,
        Ghost,
        Duel
    }
    
    private float minSpawnRate = 1.13f;
    private float maxSpawnRate = 2f;
    private float rampUpSpeed = 0.003f;
    private float radius = 7f;
    
    private float currentSpawnRate;
    private float spawnTimer;

    private GameObject prism;
    private PlayerController playerController;
    
    private GameObject obstaclePrefab;
    public List<GameObject> obstacles;
    
    public static ObstacleManager Instance;

    void Awake() => Instance = this;

    void Start()
    {
        prism = GameObject.Find("Prism");
        playerController = prism.GetComponent<PlayerController>();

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
        if (playerController.nova)
        {
            currentSpawnRate = 0.4f;
        }
        else
        {
            currentSpawnRate = Mathf.Max(minSpawnRate, currentSpawnRate - (rampUpSpeed * Time.deltaTime));
        }
        
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && prism != null)
        {
            SpawnObstacle();
            spawnTimer = currentSpawnRate;
        }
    }
    void SpawnObstacle()
    {
        int obstacleIndex = Random.Range(0, obstacles.Count); 
        obstaclePrefab = obstacles[obstacleIndex];
        ObstacleMovement obstacleMovement = obstaclePrefab.GetComponent<ObstacleMovement>();

        obstacleMovement.obstacleType = (ObstacleTypes)obstacleIndex;
        
        float randomAngle = Random.Range(0f, Mathf.PI * 2f);
        float x = Mathf.Cos(randomAngle) * radius;
        float z = Mathf.Sin(randomAngle) * radius;
        
        Vector3 spawnPosition = Vector3.zero + new Vector3(x, z, 0f);
        
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }

}
