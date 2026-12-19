using Unity.VisualScripting;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public ObstacleManager.ObstacleTypes obstacleType;
    public GameObject explosionParticlesRed;
    public GameObject explosionParticlesBlue;
    
    public ColorTypes colorType;
    private Color currentColor;
    private Color glowColor;
    private Color lineColor;

    private float radius = 7f;
    private float timeDuration = 2.2f;
    private float speed;

    private float size = 0.5f;
    private SpriteRenderer spriteRenderer;
    private new Transform transform;
    
    private float lineWidth = 0.03f;
    private LineRenderer lineRenderer;
    
    public LayerMask centerLayer;
    
    private PlayerController playerController;

    private bool hasShifted = false;
    private float pulseTimer = 0f;

    public GameObject duelObstacle;
    private bool dueled;

    private GameObject child;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform = GetComponent<Transform>();
        
        if (transform.childCount > 0)
        {
            child = transform.GetChild(0).gameObject;
        }
        
        if (duelObstacle != null && !dueled)
        {
            colorType = (ColorTypes)Random.Range(0, 2);
            
            Vector3 oppositePos = -transform.position;
            GameObject clone = Instantiate(duelObstacle, oppositePos, Quaternion.identity);
            ObstacleMovement cloneMovement = clone.GetComponent<ObstacleMovement>();

            if (colorType == ColorTypes.First) { cloneMovement.colorType = ColorTypes.Second; }
            else { cloneMovement.colorType = ColorTypes.First; }
                
            cloneMovement.dueled = true;
            cloneMovement.obstacleType = ObstacleManager.ObstacleTypes.Duel;
        }
        else if (duelObstacle == null)
        {
            colorType = (ColorTypes)Random.Range(0, 2);
        }
        
        if (GameObject.FindGameObjectWithTag("Prism") != null)
        {
            playerController = GameObject.FindGameObjectWithTag("Prism").GetComponent<PlayerController>();
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (GameColors.currentDifficultyIndex == 0) timeDuration = timeDuration / 0.7f;
        else if (GameColors.currentDifficultyIndex == 2) timeDuration = timeDuration / 1.2f;
        
        transform.localScale = new Vector3(size, size, 1);
        
        if (colorType == ColorTypes.First)
        {
            currentColor = GameColors.firstColor;
        }
        else if (colorType == ColorTypes.Second)
        {
            currentColor = GameColors.secondColor;
        }
        
        glowColor = currentColor * 2.1f;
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
        if (obstacleType == ObstacleManager.ObstacleTypes.Ghost)
        {
            transform.Rotate(0f, 0f, 45f);
            
            float dist = Vector2.Distance(transform.position, Vector2.zero);
            Color sColor = spriteRenderer.color;
            Color lColor = lineRenderer.startColor;
            
            child.GetComponent<SpriteRenderer>().color = sColor;

            if (dist >= 2.125f)
            {
                sColor.a = Mathf.MoveTowards(sColor.a, 0.02f, 4f * Time.deltaTime);
                lColor.a = Mathf.MoveTowards(lColor.a, 0.01f, 4f * Time.deltaTime);
            }
            else
            {
                sColor.a = Mathf.MoveTowards(sColor.a, 1f, 12f * Time.deltaTime);
                lColor.a = Mathf.MoveTowards(lColor.a, 0.15f, 4f * Time.deltaTime);
            }

            spriteRenderer.color = sColor;
            lineRenderer.startColor = lColor;
            lineRenderer.endColor = lColor;
        }
        
        if (playerController != null && playerController.nova)
        {
            speed = 25f;
        }
        else
        {
            if (obstacleType == ObstacleManager.ObstacleTypes.Duel)
            {
                speed = (radius / timeDuration) * 1.2f;
            }
            else if (!hasShifted)
            {
                speed = radius / timeDuration;
            }
        }
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.position, radius, centerLayer);

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, hit.collider != null ? hit.point : Vector2.zero);
        
        if (obstacleType != ObstacleManager.ObstacleTypes.Orbiter) {transform.up = -transform.position; }
        
        if (obstacleType == ObstacleManager.ObstacleTypes.Stutter)
        {
            pulseTimer += Time.deltaTime * 10f;
            float beat = (Mathf.Sin(pulseTimer) + 1f) * 0.5f;
            float pulseMultiplier = Mathf.Lerp(0.15f, 2.0f, beat * beat);
            float currentMoveSpeed = speed * pulseMultiplier;
            transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, currentMoveSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, Vector2.zero, speed * Time.deltaTime);
        }
        
        if (obstacleType == ObstacleManager.ObstacleTypes.Orbiter) {transform.RotateAround(Vector3.zero, Vector3.forward, Random.Range(75, 150) * Time.deltaTime);}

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

        if (obstacleType == ObstacleManager.ObstacleTypes.PhaseShifter)
        {
            PhaseShifter();
        }
    }

    void PhaseShifter()
    {
        if (!hasShifted && Vector2.Distance(transform.position, Vector2.zero) <= 2.75f)
        {
            speed = (radius / timeDuration) / 1.2f;
            colorType = (colorType == ColorTypes.First) ? ColorTypes.Second : ColorTypes.First;
            hasShifted = true;
            
            if (colorType == ColorTypes.First)
            {
                currentColor = GameColors.firstColor;
            }
            else if (colorType == ColorTypes.Second)
            {
                currentColor = GameColors.secondColor;
            }
            
            Color glowColor = currentColor * 3f;
            glowColor.a = 1f;
            spriteRenderer.color = glowColor;
            
            Color lineColor = glowColor;
            lineColor.a = 0.15f;

            lineRenderer.startColor = lineColor;
            lineRenderer.endColor = lineColor;

            transform.localScale = new Vector3(size * 1.2f, size * 1.2f, 1f);
            
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }
            
        }
    }
}
