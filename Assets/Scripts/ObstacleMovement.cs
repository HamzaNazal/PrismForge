using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public ColorTypes colorType;
    private Color32 currentColor;
    private Color32 red = new Color32(255, 110, 0, 255);
    private Color32 blue = new Color32(0, 194, 255, 255);

    private float speed = 2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        colorType = (ColorTypes)Random.Range(0, 2);;
        
        if (colorType == ColorTypes.Red)
        {
            currentColor = red;
        }
        else if (colorType == ColorTypes.Blue)
        {
            currentColor = blue;
        }
        
        gameObject.GetComponent<Renderer>().material.color = currentColor;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, speed * Time.deltaTime);

        //if (transform.position.x == 0 && transform.position.y == 0)
        //{
        //    Destroy(gameObject);
        //}
    }
}
