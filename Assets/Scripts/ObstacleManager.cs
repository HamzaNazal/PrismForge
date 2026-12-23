using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public enum ObstacleTypes
    {
        PhaseShifter,
        Orbiter,
        Stutter,
        Ghost,
        Duel,
        Normal
    }

    private float beatInterval = 0.8f;
    private float currentInterval;
    private float radius = 7f;

    private GameObject prism;
    private PlayerController playerController;
    
    public GameObject phaseShifterPrefab;
    public GameObject ghostPrefab;
    public GameObject orbiterPrefab;
    public GameObject duelPrefab;
    public GameObject normalPrefab;
    public GameObject stutterPrefab;

    private List<GameObject> obstacles;
    
    public static ObstacleManager Instance;
    private bool isSpawning = false;
    
    private float survivalTime;
    public float maxIntensity = 1.6f;
    public float intensity = 1f;
    
    void Awake()
    {
        Instance = this;
        
        obstacles = new List<GameObject>()
        {
            phaseShifterPrefab,
            orbiterPrefab,
            stutterPrefab,
            ghostPrefab,
            duelPrefab,
            normalPrefab
        };
    }

    void Start()
    {
        prism = GameObject.Find("Prism");
        playerController = prism.GetComponent<PlayerController>();

        if (GameColors.currentDifficultyIndex == 0)
        {
            beatInterval = 1.1f;
            maxIntensity = 1.25f;
        }
        else if (GameColors.currentDifficultyIndex == 1)
        {
            beatInterval = 0.85f;
            maxIntensity = 1.5f;
        }
        else
        {
            beatInterval = 0.75f;
            maxIntensity = 1.7f;
        }
        
        currentInterval = beatInterval;
        
        StartCoroutine(Directory());
    }

    void Update()
    {
        if (prism == null)
        {
            if (isSpawning)
            {
                isSpawning = false;
                StopAllCoroutines();
            }
            return;
        }
        
        survivalTime += Time.deltaTime;
        // Reaches max intensity after ~90 seconds
        intensity = Mathf.Lerp(1f, maxIntensity, survivalTime / 90f);

        if (playerController.nova)
        {
            currentInterval = 0.2f;
        }
        else
        {
            // Spawn gaps shrink as intensity climbs
            currentInterval = beatInterval / intensity;
        }
    }
    
    void SpawnAtAngle(GameObject obstacle, float angle, ColorTypes colorType)
    {
        ObstacleTypes type = ConfigureObstacleType(obstacle);
        float rad = angle * Mathf.Deg2Rad;
        Vector3 pos = new Vector3(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius, 0f);

        if (type == ObstacleTypes.Duel)
        {
            float rad2 = (angle + 180) * Mathf.Deg2Rad;
            Vector3 pos2 = new Vector3(Mathf.Cos(rad2) * radius, Mathf.Sin(rad2) * radius, 0f);
            
            GameObject obj1 = Instantiate(obstacle, pos, Quaternion.identity);
            GameObject obj2 = Instantiate(obstacle, pos2, Quaternion.identity);
            
            obj1.GetComponent<ObstacleMovement>().obstacleType = type;
            obj1.GetComponent<ObstacleMovement>().colorType = colorType;
            obj2.GetComponent<ObstacleMovement>().obstacleType = type;
            obj2.GetComponent<ObstacleMovement>().colorType = colorType.Opposite();
        }
        else
        {
            GameObject obj = Instantiate(obstacle, pos, Quaternion.identity);
            obj.GetComponent<ObstacleMovement>().obstacleType = type;
            obj.GetComponent<ObstacleMovement>().colorType = colorType;
        }
    }

    IEnumerator SpiralConfiguration(int count)
    {
        float angleSteepness = Random.Range(60f, 120f);
        GameObject obstacle = normalPrefab;
        ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
        int rand = Random.Range(2, 10);
        int sign = Random.Range(0, 2);
        
        for (int i = rand; i <= count + rand; i++)
        {
            if (sign == 0) {SpawnAtAngle(obstacle, i * angleSteepness, colorType); }
            else { SpawnAtAngle(obstacle, -i * angleSteepness, colorType); }
            yield return new WaitForSeconds(currentInterval * 0.65f);
        }
    }

    ObstacleTypes ConfigureObstacleType(GameObject obstacle)
    {
        int index = obstacles.IndexOf(obstacle);
        return (ObstacleTypes)index;
    }
    
    IEnumerator FakeOutWave()
    {
        float angle = Random.Range(0f, 360f);
        ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
        
        // Spawn a Ghost or PhaseShifter first
        GameObject trickPrefab = (Random.value > 0.5f) ? ghostPrefab : phaseShifterPrefab;
        
        SpawnAtAngle(trickPrefab, angle, colorType);
        yield return new WaitForSeconds(currentInterval * 1.1f);
        
        SpawnAtAngle(normalPrefab, angle + 180f, colorType);
    }
    
    IEnumerator ChaosWave()
    {
        ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
        float angle = Random.Range(0f, 360f);
        SpawnAtAngle(orbiterPrefab, angle, colorType);
        yield return new WaitForSeconds(currentInterval * 1.5f);
        
        SpawnAtAngle(duelPrefab, angle + 90f, colorType);
    }

    IEnumerator SlowRandom(int number)
    {
        for (int i = 0; i < number; i++)
        {
            ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
            float angle = Random.Range(0f, 360f);
            SpawnAtAngle(obstacles[Random.Range(0, obstacles.Count)], angle, colorType);
            yield return new WaitForSeconds(currentInterval * 1.25f);
        }
    }

    IEnumerator ShiftAndMirror(int number)
    {
        for (int i = 0; i < number; i++)
        {
            ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
            float angle = Random.Range(0f, 360f);
            SpawnAtAngle(phaseShifterPrefab, angle, colorType);
            yield return new WaitForSeconds(currentInterval * 0.6f);
            SpawnAtAngle(normalPrefab, angle + 120f, colorType.Opposite());
            yield return new WaitForSeconds(currentInterval * 1.1f);
        }
    }

    IEnumerator GhostMayhem(int number)
    {
        for (int i = 0; i < number; i++)
        {
            ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
            float angle = Random.Range(0f, 360f);
            SpawnAtAngle(ghostPrefab, angle, colorType);
            yield return new WaitForSeconds(currentInterval);
        }
    }

    IEnumerator OrbiterCrossfire()
    {
        ColorTypes colorType = (ColorTypes)Random.Range(0, 2);
        float angle = Random.Range(0f, 360f);
        SpawnAtAngle(orbiterPrefab, angle, colorType);
        yield return new WaitForSeconds(currentInterval * 0.3f);
        SpawnAtAngle(orbiterPrefab, angle + 180f, colorType.Opposite());
    }

    IEnumerator Directory()
    {
        List<System.Func<IEnumerator>> wavePool = new List<System.Func<IEnumerator>>()
        {
            () => FakeOutWave(),
            () => ChaosWave(),
            () => SpiralConfiguration(5),
            () => GhostMayhem(5),
            () => SlowRandom(1),
            () => ShiftAndMirror(Random.Range(1, 4)),
            () => OrbiterCrossfire()
        };

        while (GameObject.FindGameObjectWithTag("Prism") != null)
        {
            for (int i = wavePool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                var temp = wavePool[i];
                wavePool[i] = wavePool[j];
                wavePool[j] = temp;
            }

            foreach (var wave in wavePool)
            {
                yield return wave();
                yield return new WaitForSeconds(currentInterval);
            }
        }
    }

}
