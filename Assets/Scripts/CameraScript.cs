using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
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

    private GameObject prism;

    private static bool isPaused = false;
    public GameObject pauseButton;
    public GameObject pauseText;
    public Sprite pausedSprite;
    public Sprite unpausedSprite;
    public Sprite lockedSprite;

    private Image buttonImage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        originalPos = transform.localPosition;
        
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = ambience;
        audioSource.loop = true;
        
        buttonImage = pauseButton.GetComponent<Image>();
    }

    void Start()
    {
        prism = GameObject.Find("Prism");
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

        if (prism == null)
        {
            buttonImage.sprite = lockedSprite;
        }
        else
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                ButtonManager.Instance.Click();
                PauseGame();
            }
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

    public void PauseGame()
    {
        if (prism != null)
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                buttonImage.sprite = pausedSprite;
                Time.timeScale = 0f;
                audioSource.Pause();
                shakeTimer = 0f;
                pauseText.SetActive(true);
            }
            else
            {
                buttonImage.sprite = unpausedSprite;
                Time.timeScale = 1f;
                audioSource.UnPause();
                pauseText.SetActive(false);
            }
        }
        else
        {
            buttonImage.sprite = lockedSprite;
            Time.timeScale = 1f;
            audioSource.UnPause();
            pauseText.SetActive(false);
        }
    }
}
