using System;
using UnityEngine;

public class DetectionSystem : MonoBehaviour
{
    public ColorTypes color;
    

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
