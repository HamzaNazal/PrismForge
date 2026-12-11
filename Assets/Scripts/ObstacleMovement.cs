using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public GameObject explosionParticlesRed;
    public GameObject explosionParticlesBlue;
    
    public ColorTypes colorType;
    private Color currentColor;
    private Color32 red = new Color32(255, 110, 0, 255);
    private Color32 blue = new Color32(0, 194, 255, 255);

    private float currentSpeed = 1;
    private float maxSpeed = 7;
    private float acceleration = 2;
    private float velocity = 0f;

    private float size = 0.65f;
    private SpriteRenderer spriteRenderer;
    private new Transform transform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        maxSpeed = Random.Range(11, 15);
        acceleration = Random.Range(2.5f, 4.1f);
        
        size = Random.Range(0.4f, 0.63f);
        transform.localScale = new Vector3(size, size, 1);
        
        colorType = (ColorTypes)Random.Range(0, 2);
        
        if (colorType == ColorTypes.Red)
        {
            currentColor = red;
        }
        else if (colorType == ColorTypes.Blue)
        {
            currentColor = blue;
        }
        
        Color glowColor = currentColor * 2.1f;
        glowColor.a = 1f;
        spriteRenderer.color = glowColor;
    }

    // Update is called once per frame
    void Update()
    {
        transform.up = -transform.position;
        
        currentSpeed = Mathf.SmoothDamp(currentSpeed, maxSpeed, ref velocity, acceleration);
        transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, currentSpeed * Time.deltaTime);

        if (transform.position.x == 0 && transform.position.y == 0)
        {
            GameObject particles = explosionParticlesRed;
            if (colorType == ColorTypes.Blue)
            {
                particles = explosionParticlesBlue;
            }
            
            Instantiate(particles, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
