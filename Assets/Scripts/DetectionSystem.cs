using System.Collections;
using UnityEngine;

public class DetectionSystem : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip explosionSFX;
    public AudioClip deathSFX;

    public GameObject prism;
    public GameObject faintPrism;
    
    public GameObject deathExplosion;
    public GameObject obstacleExplosionRed;
    public GameObject obstacleExplosionBlue;
    
    public ColorTypes color;
    
    private PlayerController playerController;
    private CameraScript cameraScript;
    
    public float cornerThreshold = 0.7f;
    private Vector2[] corners;
    
    public Material firstTint;
    public Material secondTint;

    private float novaTimer;
    
    private void Start()
    {
        corners = GetComponent<PolygonCollider2D>().points;
        
        GameObject.Find("Main Camera").GetComponent<BackgroundColorCycler>().UpdateMaterials();
        
        cameraScript = GameObject.Find("Main Camera").GetComponent<CameraScript>();

        if (prism != null)
        {
            playerController = prism.GetComponent<PlayerController>();
        }
        
        audioSource = GetComponent<AudioSource>();
        
        var mainRed = obstacleExplosionRed.GetComponent<ParticleSystem>().main;
        Color glowColorRed = mainRed.startColor.color * 3.5f;
        glowColorRed.a = 1f;
        mainRed.startColor = glowColorRed;
        
        var mainBlue = obstacleExplosionBlue.GetComponent<ParticleSystem>().main;
        Color glowColorBlue = mainBlue.startColor.color * 3.5f;
        glowColorBlue.a = 1f;
        mainBlue.startColor = glowColorBlue;

        if (PlayerPrefs.GetInt("CurrentDifficultyIndex", 0) == 0)
        {
            novaTimer = 2.5f;
        }
        else if (PlayerPrefs.GetInt("CurrentDifficultyIndex", 0) == 1)
        {
            novaTimer = 2f;
        }
        else
        {
            novaTimer = 1.75f;
        }
    }
    
    void PlayExplosion()
    {
        audioSource.clip = explosionSFX;
        audioSource.Play();
    }

    public void Death()
    {
        Vector2 pos = new Vector2(0, 0);
        deathExplosion.GetComponent<AudioSource>().clip = deathSFX;
        Instantiate(deathExplosion, pos, Quaternion.identity);
        ObstacleManager.Instance.CancelInvoke();
        cameraScript.Shake(0.3f, 0.3f);
        cameraScript.GameOver();
        ScoreSystemScript.Instance.death = true;
        Destroy(prism);
        StartCoroutine(ReturnFaintPrismToOriginalRotation());
    }

    void Update()
    {
        audioSource.volume = PlayerPrefs.GetFloat("SFX", 0.5f);
        
        if (playerController != null)
        {
            if (playerController.novaCounter > 15 && !playerController.nova)
            {
                cameraScript.Shake(0.2f, 0.2f);
                StartCoroutine(NovaPrism());
                playerController.novaCounter = 0;
            }

            if (playerController.nova)
            {
                firstTint.color = Color.white * 1.75f;
                secondTint.color = Color.white * 1.75f;
            }
        }
    }

    void UpdatePlayerScale(float multiplier)
    {
        if (playerController != null)
        {
            if (playerController.novaCounter < 15 && !playerController.nova)
            {
                playerController.originalScale +=  new Vector3(0.012f * multiplier, 0.012f * multiplier, 0f);
            }
        }
    }

    IEnumerator NovaPrism()
    {
        cameraScript.Shake(0.25f, 0.25f);
        playerController.Punch(1.75f);
        playerController.nova = true;
        yield return new WaitForSeconds(novaTimer);
        while (GameObject.FindGameObjectsWithTag("Obstacle").Length != 0)
        {
            yield return new WaitForSeconds(0.1f);
        }
        playerController.nova = false;
        playerController.originalScale = new Vector3(0.95f, 0.95f, 1f);
        GameObject.Find("Main Camera").GetComponent<BackgroundColorCycler>().UpdateMaterials();
    }
    
    private void SpawnParticles(GameObject collision)
    {
        Vector2 positon = collision.transform.position;
        ObstacleMovement obstacleMovement = collision.GetComponent<ObstacleMovement>();
        
        if (obstacleMovement.colorType == ColorTypes.First)
        {
            Instantiate(obstacleExplosionRed, positon, Quaternion.identity);
        }
        else if (obstacleMovement.colorType == ColorTypes.Second)
        {
            Instantiate(obstacleExplosionBlue, positon, Quaternion.identity);
        }
    }
    
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            ObstacleMovement obstacleMovement = collision.gameObject.GetComponent<ObstacleMovement>();
            if (obstacleMovement.colorType == color && !playerController.nova)
            {
                Vector2 touchPoint = collision.ClosestPoint(transform.position);
                Vector2 localHitPos = transform.InverseTransformPoint(touchPoint);
                
                foreach (Vector2 corner in corners)
                {
                    if (Vector2.Distance(localHitPos, corner) <= cornerThreshold)
                    {
                        UpdatePlayerScale(2);
                        playerController.novaCounter += 2;
                        ScoreSystemScript.Instance.AddScore(2);
                        cameraScript.Shake(0.14f, 0.14f);
                        playerController.Punch(1.31f);
                        PlayExplosion();
                        
                        SpawnParticles(collision.gameObject);
                        Destroy(collision.gameObject);
                        
                        return;
                    }
                }
                
                UpdatePlayerScale(1);
                playerController.novaCounter++;
                ScoreSystemScript.Instance.AddScore(1);
                cameraScript.Shake(0.1f, 0.1f);
                playerController.Punch(1.15f);
                PlayExplosion();
                
                SpawnParticles(collision.gameObject);
                Destroy(collision.gameObject);
            }
            else if (playerController.nova)
            {
                
                ScoreSystemScript.Instance.AddScore(1);
                cameraScript.Shake(0.16f, 0.16f);
                playerController.Punch(1.35f);
                PlayExplosion();
                
                SpawnParticles(collision.gameObject);
                Destroy(collision.gameObject);
            }
            else
            {
                Death();
            }
            
        }
    }

    IEnumerator ReturnFaintPrismToOriginalRotation()
    {
        float elapsed = 0f;

        while (elapsed < 0.5f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / 0.5f;
            
            faintPrism.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.MoveTowards(faintPrism.transform.rotation.z, 0f, t));
            
            yield return null;
        }
    }

}
