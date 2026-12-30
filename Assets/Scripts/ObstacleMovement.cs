using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public ObstacleManager.ObstacleTypes obstacleType;
    public GameObject explosionParticlesRed;
    public GameObject explosionParticlesBlue;
    
    public ColorTypes colorType;
    private Color currentColor;
    private Color glowColor;

    private float radius = 7f;
    private float timeDuration = 2.5f;
    private float speed;

    private float size = 0.5f;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer childSpriteRenderer;
    private new Transform transform;
    
    private float lineWidth = 0.03f;
    private LineRenderer lineRenderer;
    
    private LayerMask centerLayer;
    
    private PlayerController playerController;

    private bool hasShifted = false;
    private float pulseTimer = 0f;
    
    private bool isFading = false;
    
    void Start()
    {
        centerLayer = LayerMask.GetMask("Prism");
        transform = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        lineRenderer = GetComponent<LineRenderer>();
        
        if (transform.childCount > 0)
        {
            childSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        }
        
        
        GameObject prismObj = GameObject.FindGameObjectWithTag("Prism");
        if (prismObj != null)
        {
            playerController = prismObj.GetComponent<PlayerController>();
        }

        if (GameColors.currentDifficultyIndex == 0) timeDuration = 2.5f / 0.65f;
        else if (GameColors.currentDifficultyIndex == 2) timeDuration = 2.5f / 1.2f;
        
        transform.localScale = new Vector3(size, size, 1);
        
        ApplyColors(2.1f);
        
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.sharedMaterial = spriteRenderer.sharedMaterial;
    }

    void Update()
    {
        if (isFading) return;
        
        
        if (playerController != null && playerController.nova)
        {
            speed = (radius / timeDuration) * 12.5f * ObstacleManager.Instance.intensity;
        }
        else
        {
            if (obstacleType == ObstacleManager.ObstacleTypes.Duel)
            {
                speed = (radius / timeDuration) * 1.25f * ObstacleManager.Instance.intensity;
            }
            else if (!hasShifted)
            {
                speed = (radius / timeDuration) * ObstacleManager.Instance.intensity;
            }
        }
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.position, radius, centerLayer);

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, hit.collider != null ? hit.point : Vector2.zero);
        
        if (obstacleType != ObstacleManager.ObstacleTypes.Orbiter) { transform.up = -transform.position; }

        if (obstacleType == ObstacleManager.ObstacleTypes.Ghost)
        {
            transform.Rotate(0f, 0f, 45f);
            
            float dist = Vector2.Distance(transform.position, Vector2.zero);
            Color sColor = spriteRenderer.color;
            Color lColor = lineRenderer.startColor;
            
            if (childSpriteRenderer != null)
            {
                childSpriteRenderer.color = sColor;
            }

            if (dist >= 2.7f)
            {
                sColor.a = Mathf.MoveTowards(sColor.a, 0.02f, 4f * Time.deltaTime);
                lColor.a = Mathf.MoveTowards(lColor.a, 0.02f, 4f * Time.deltaTime);
            }
            else
            {
                sColor.a = Mathf.MoveTowards(sColor.a, 1f, 12f * Time.deltaTime);
                lColor.a = Mathf.MoveTowards(lColor.a, 3f, 4f * Time.deltaTime);
            }

            spriteRenderer.color = sColor;
            lineRenderer.startColor = lColor;
            lineRenderer.endColor = lColor;
        }
        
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
        
        if (obstacleType == ObstacleManager.ObstacleTypes.Orbiter) { transform.RotateAround(Vector3.zero, Vector3.forward, Random.Range(75, 150) * Time.deltaTime); }

        if (transform.position.x == 0 && transform.position.y == 0)
        {
            GameObject particles = (colorType == ColorTypes.Second) ? explosionParticlesBlue : explosionParticlesRed;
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
        AudioSource audioSource = GetComponent<AudioSource>();
        
        audioSource.volume = PlayerPrefs.GetFloat("SFX", 0.5f);
        
        if (!hasShifted && Vector2.Distance(transform.position, Vector2.zero) <= 3.1f)
        {
            colorType = (colorType == ColorTypes.First) ? ColorTypes.Second : ColorTypes.First;
            
            if (audioSource != null)
            {
                audioSource.Play();
            }
            
            hasShifted = true;
            
            ApplyColors(3f);

            transform.localScale = new Vector3(size * 1.25f, size * 1.25f, 1f);
        }
    }

    void ApplyColors(float glowMultiplier)
    {
        currentColor = (colorType == ColorTypes.First) ? GameColors.firstColor : GameColors.secondColor;
        
        glowColor = currentColor * glowMultiplier;
        glowColor.a = 1f;
        spriteRenderer.color = glowColor;
        
        Color lineColor = glowColor;
        lineColor.a = 0.5f;

        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
    }

    public void FadeOut(float duration = 0.5f)
    {
        if (!isFading)
        {
            StartCoroutine(FadeOutRoutine(duration));
        }
    }
    
    private System.Collections.IEnumerator FadeOutRoutine(float duration)
    {
        isFading = true;

        Color startSprite = spriteRenderer.color;
        Color startLine = lineRenderer.startColor;
        Color startChild = childSpriteRenderer != null ? childSpriteRenderer.color : Color.clear;

        float elapsed = 0f;

        while (elapsed < (duration + 0.1))
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;

            Color s = startSprite;
            s.a = Mathf.Lerp(startSprite.a, 0f, t);
            spriteRenderer.color = s;

            Color l = startLine;
            l.a = Mathf.Lerp(startLine.a, 0f, t);
            lineRenderer.startColor = l;
            lineRenderer.endColor = l;

            if (childSpriteRenderer != null)
            {
                Color c = startChild;
                c.a = Mathf.Lerp(startChild.a, 0f, t);
                childSpriteRenderer.color = c;
            }

            yield return null;
        }
    }
}
