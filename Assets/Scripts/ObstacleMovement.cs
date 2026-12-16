using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public GameObject explosionParticlesRed;
    public GameObject explosionParticlesBlue;
    
    public ColorTypes colorType;
    private Color currentColor;

    private float radius = 7f;
    private float timeDuration = 1.8f;
    private float speed;

    private float size = 0.65f;
    private SpriteRenderer spriteRenderer;
    private new Transform transform;
    
    private float lineWidth = 0.03f;
    private LineRenderer lineRenderer;
    
    public LayerMask centerLayer;
    
    private PlayerController playerController;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GameObject.Find("Prism").GetComponent<PlayerController>();
        transform = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        speed = radius / timeDuration;

        if (GameColors.currentDifficultyIndex == 0) speed = speed * 0.75f;
        else if (GameColors.currentDifficultyIndex == 2) speed = speed * 1.35f;
        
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
        
        lineRenderer = GetComponent<LineRenderer>();
        
        lineRenderer.useWorldSpace = true;
        
        lineRenderer.positionCount = 2;
        
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        
        Renderer objectRenderer = GetComponent<Renderer>();
        lineRenderer.sharedMaterial = objectRenderer.sharedMaterial;

        Color lineColor = glowColor;
        lineColor.a = 0.15f;

        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
    }

    void Update()
    {
        if (playerController.nova)
        {
            speed = 20f;
        }
        else
        {
            speed = radius / timeDuration;
        }
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.position, radius, centerLayer);

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, hit.collider != null ? hit.point : Vector2.zero);
        
        transform.up = -transform.position;
        
        transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, speed * Time.deltaTime);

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
