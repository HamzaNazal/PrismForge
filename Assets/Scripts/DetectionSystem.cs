using System;
using System.Reflection.Metadata;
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
    
    private SpriteRenderer spriteRenderer;
    private PlayerController playerController;
    private CameraScript cameraScript;
    
    private void Start()
    {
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
        
        spriteRenderer = GetComponent<SpriteRenderer>();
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
            if (obstacleMovement.colorType == color)
            {
                ScoreSystemScript.Instance.AddScore(1);
                
                cameraScript.Shake(0.1f, 0.1f);
                playerController.Punch();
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
