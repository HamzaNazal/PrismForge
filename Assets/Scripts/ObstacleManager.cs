using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleManager : MonoBehaviour
{
    private GameObject obstaclePrefab;
    private float spawnInterval = 1.75f;

    private GameObject prism;
    
    public List<GameObject> obstacles;
    
    public static ObstacleManager Instance;

    void Awake() => Instance = this;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", 0, spawnInterval);
        prism = GameObject.Find("Prism");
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
