using System;
using UnityEngine;

public class DetectionSystem : MonoBehaviour
{

    public GameObject obstacleExplosionRed;
    public GameObject obstacleExplosionBlue;
    public ColorTypes color;
    private Color32 red = new Color32(255, 110, 0, 255);
    private Color32 blue = new Color32(0, 194, 255, 255);
    private Color currentColor;
    
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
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
                Debug.Log("Amazing!");
            }
            else
            {
                int points = Mathf.RoundToInt(10 * obstacleMovement.transform.localScale.x);
                ScoreSystemScript.Instance.LoseScore(points);
                Debug.Log("You lost");
            }

            SpawnParticles(collision.gameObject);
            Destroy(collision.gameObject);
        }
    }

}
