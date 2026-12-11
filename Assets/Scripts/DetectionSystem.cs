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
    private Color32 red = new Color32(255, 110, 0, 255);
    private Color32 blue = new Color32(0, 194, 255, 255);
    private Color currentColor;
    
    private SpriteRenderer spriteRenderer;
    private PlayerController playerController;
    private CameraScript cameraScript;
    
    private void Start()
    {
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
        
        if (color == ColorTypes.Red)
        {
            currentColor = red;
        }
        else if (color == ColorTypes.Blue)
        {
            currentColor = blue;
        }

        Color glowColor = currentColor * 1.75f;
        glowColor.a = 1f;
        spriteRenderer.color = glowColor;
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
        Destroy(faintPrism);
        Destroy(prism);
    }
    
    private void SpawnParticles(GameObject collision)
    {
        Vector2 positon = collision.transform.position;
        ObstacleMovement obstacleMovement = collision.GetComponent<ObstacleMovement>();
        
        if (obstacleMovement.colorType == ColorTypes.Red)
        {
            Instantiate(obstacleExplosionRed, positon, Quaternion.identity);
        }
        else if (obstacleMovement.colorType == ColorTypes.Blue)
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
                int points = Mathf.RoundToInt(20 * obstacleMovement.transform.localScale.x);
                ScoreSystemScript.Instance.AddScore(points);
                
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
