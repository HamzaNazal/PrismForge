using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class CameraScript : MonoBehaviour
{
    public Animator animator;

    private Vector3 originalPos;
    private float shakeTimer = 0f;
    private float shakeMagnitude = 0f;

    private GameObject prism;
    public GameObject helpButton;
    public GameObject instructionsPage;
    private static bool isHelp = false;
    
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
        buttonImage = pauseButton.GetComponent<Image>();
        instructionsPage.SetActive(false);
    }

    void Start()
    {
        prism = GameObject.Find("Prism");
        if (helpButton != null){ helpButton.SetActive(false); }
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
            if (Keyboard.current.pKey.wasPressedThisFrame && !isHelp)
            {
                PauseGame();
            }
            else if (Keyboard.current.hKey.wasPressedThisFrame && isPaused)
            {
                HelpButton();
            }
        }

        if (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.hKey.wasPressedThisFrame)
        {
            ButtonManager.Instance.Click();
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

    public void HelpButton()
    {
        isHelp = !isHelp;

        if (isHelp)
        {
            instructionsPage.SetActive(true);
        }
        else
        {
            instructionsPage.SetActive(false);
        }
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
                BackgroundMusic.Instance.audioSource.Pause();
                shakeTimer = 0f;
                pauseText.SetActive(true);
                
                if (helpButton != null){ helpButton.SetActive(true); }
            }
            else if (!isHelp)
            {
                buttonImage.sprite = unpausedSprite;
                Time.timeScale = 1f;
                BackgroundMusic.Instance.audioSource.UnPause();
                pauseText.SetActive(false);
                if (helpButton != null){ helpButton.SetActive(false); }
            }
        }
        else
        {
            buttonImage.sprite = lockedSprite;
            Time.timeScale = 1f;
            BackgroundMusic.Instance.audioSource.UnPause();
            pauseText.SetActive(false);
        }
    }
}
