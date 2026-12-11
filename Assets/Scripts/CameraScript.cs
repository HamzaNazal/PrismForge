using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class CameraScript : MonoBehaviour
{
    public Animator animator;
    
    private AudioSource audioSource;
    public AudioClip ambience;

    private Vector3 originalPos;
    private float shakeTimer = 0f;
    private float shakeMagnitude = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        originalPos = transform.localPosition;
        
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = ambience;
        audioSource.loop = true;
    }

    void Start()
    {
        audioSource.Play();
    }

    void Update()
    {
        if (shakeTimer > 0f)
        {
            Vector2 randomOffset = Random.insideUnitCircle * shakeMagnitude;
            transform.localPosition = originalPos + new Vector3(randomOffset.x, randomOffset.y, 0f);
            
            shakeTimer -= Time.deltaTime;
        }
        else if (shakeTimer <= 0f)
        {
            shakeTimer = 0;
            transform.localPosition = originalPos;
        }
    }
    
    public void Shake(float duration, float magnitude)
    {
        shakeTimer = duration;
        shakeMagnitude = magnitude;
    }
    
    public void GameOver()
    {
        animator.SetTrigger("GameOver");
    }
    
    public void ResetCurrentScene()
    {
        // Reloads the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
