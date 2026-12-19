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
    
    private void Start()
    {
        corners = GetComponent<PolygonCollider2D>().points;
        
        GameObject.Find("Main Camera").GetComponent<BackgroundColorCycler>().UpdateMaterials();
        
        cameraScript = GameObject.Find("Main Camera").GetComponent<CameraScript>();
        playerController = GameObject.Find("Prism").GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        
        var mainRed = obstacleExplosionRed.GetComponent<ParticleSystem>().main;
        Color glowColorRed = mainRed.startColor.color * 3.5f;
        glowColorRed.a = 1f;
        mainRed.startColor = glowColorRed;
        
        var mainBlue = obstacleExplosionBlue.GetComponent<ParticleSystem>().main;
        Color glowColorBlue = mainBlue.startColor.color * 3.5f;
        glowColorBlue.a = 1f;
        mainBlue.startColor = glowColorBlue;
    }
    
    void PlayExplosion()
    {
        audioSource.clip = explosionSFX;
        audioSource.Play();
    }

    private void Death()
    {
        Vector2 pos = new Vector2(0, 0);
        deathExplosion.GetComponent<AudioSource>().clip = deathSFX;
        Instantiate(deathExplosion, pos, Quaternion.identity);
        ObstacleManager.Instance.CancelInvoke();
        cameraScript.Shake(0.3f, 0.3f);
        cameraScript.GameOver();
        Destroy(prism);
        Destroy(faintPrism);
    }

    void Update()
    {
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

    IEnumerator NovaPrism()
    {
        cameraScript.Shake(0.2f, 0.2f);
        playerController.Punch(1.5f);
        playerController.nova = true;
        yield return new WaitForSeconds(5f);
        playerController.nova = false;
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
                ScoreSystemScript.Instance.AddScore(2);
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

}
