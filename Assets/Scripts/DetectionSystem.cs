using System;
using UnityEngine;

public class DetectionSystem : MonoBehaviour
{
    public ColorTypes color;
    private Color32 red = new Color32(255, 110, 0, 255);
    private Color32 blue = new Color32(0, 194, 255, 255);
    private Color currentColor;
    
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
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

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            ObstacleMovement obstacleMovement = collision.gameObject.GetComponent<ObstacleMovement>();
            if (obstacleMovement.colorType == color)
            {
                Debug.Log("Amazing!");
                Destroy(collision.gameObject);
            }
            else
            {
                Destroy(collision.gameObject);
                // Destroy(gameObject);
                Debug.Log("You lost");
            }
        }
    }

}
