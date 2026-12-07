using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleManager : MonoBehaviour
{
    public GameObject obstaclePrefab;
    private float spawnInterval = 2.5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", 0, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObstacle()
    {
        float x = Random.Range(-3.12f, 3.12f);
        float y = Random.Range(-5.2f, 5.2f);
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
