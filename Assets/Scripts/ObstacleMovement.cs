using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public Color amber;
    public Color cyan;

    private float speed = 2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        amber.a = 1f;
        cyan.a = 1f;
        
        if (Random.Range(0, 2) == 0)
        {
            gameObject.GetComponent<Renderer>().material.color = amber;
        }
        else
        {
            gameObject.GetComponent<Renderer>().material.color = cyan;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, speed * Time.deltaTime);

        if (transform.position.x == 0 && transform.position.y == 0)
        {
            Destroy(gameObject);
        }
    }
}
