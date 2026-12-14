using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public GameObject explosionParticlesRed;
    public GameObject explosionParticlesBlue;
    
    public ColorTypes colorType;
    private Color currentColor;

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

        if (GameColors.currentDifficultyIndex == 0)
        {
            maxSpeed = Random.Range(7.5f, 12.5f);
            acceleration = Random.Range(1.6f, 2.4f);
            size = Random.Range(0.6f, 0.8f);
        }
        else if (GameColors.currentDifficultyIndex == 1)
        {
            maxSpeed = Random.Range(10f, 15f);
            acceleration = Random.Range(2.1f, 3f);
            size = Random.Range(0.5f, 0.65f);
        }
        else if (GameColors.currentDifficultyIndex == 2)
        {
            maxSpeed = Random.Range(13f, 19f);
            acceleration = Random.Range(2.8f, 3.9f);
            size = Random.Range(0.3f, 0.5f);
        }
        
        transform.localScale = new Vector3(size, size, 1);
        
        colorType = (ColorTypes)Random.Range(0, 2);
        
        if (colorType == ColorTypes.First)
        {
            currentColor = GameColors.firstColor;
        }
        else if (colorType == ColorTypes.Second)
        {
            currentColor = GameColors.secondColor;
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
            if (colorType == ColorTypes.Second)
            {
                particles = explosionParticlesBlue;
            }
            
            Instantiate(particles, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
