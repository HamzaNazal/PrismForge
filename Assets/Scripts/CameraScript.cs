using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using TMPro;

public class CameraScript : MonoBehaviour
{
    public Animator animator;

    private Vector3 originalPos;
    private float shakeTimer = 0f;
    private float shakeMagnitude = 0f;

    private GameObject prism;
    public GameObject helpButton;
    public GameObject instructionsPage;
    private bool isHelp = false;

    public GameObject settingsButton;
    public GameObject settingsPage;
    private bool isSettings = false;

    public TextMeshProUGUI sfxText;
    public TextMeshProUGUI sensitivityText;
    private const string SensitivityPrefKey = "Sensitivity";
    
    private bool isPaused = false;
    public GameObject pauseButton;
    public GameObject pauseText;
    public Sprite pausedSprite;
    public Sprite unpausedSprite;

    private Image buttonImage;

    private float baseOrthoSize;
    private float targetOrthoSize;
    private Camera mainCam;

    private bool isKeyboard;

    void Awake()
    {
        mainCam = Camera.main;
        originalPos = transform.localPosition;
        buttonImage = pauseButton.GetComponent<Image>();

        isHelp = false;
        isSettings = false;
        instructionsPage.SetActive(false);
        settingsPage.SetActive(false);
        settingsButton.SetActive(false);
    }

    void Start()
    {
        if (mainCam != null)
        {
            baseOrthoSize = mainCam.orthographicSize;
            targetOrthoSize = baseOrthoSize;
        }
        
        prism = GameObject.Find("Prism");
        if (helpButton != null){ helpButton.SetActive(false); }
        
        if (Keyboard.current != null) {isKeyboard = true;}
        else {isKeyboard = false;}
    }

    void Update()
    {
        int sensitivity = Mathf.RoundToInt(PlayerPrefs.GetFloat(SensitivityPrefKey) * 100);
        sensitivityText.text = sensitivity + "%";
        
        int sfx = Mathf.RoundToInt(PlayerPrefs.GetFloat("SFX") * 100);
        sfxText.text = sfx + "%";
        
        if (shakeTimer > 0f)
        {
            Vector2 randomOffset = Random.insideUnitCircle * shakeMagnitude;
            transform.localPosition = originalPos + new Vector3(randomOffset.x, randomOffset.y, 0f);
            
            shakeTimer -= Time.deltaTime;
        }
        else if (shakeTimer <= 0f || Time.timeScale == 0f)
        {
            shakeTimer = 0;
            transform.localPosition = originalPos;
        }

        if (isKeyboard)
        {
            if (Keyboard.current.pKey.wasPressedThisFrame && !isHelp)
            {
                PauseGame();
            }
            else if (Keyboard.current.hKey.wasPressedThisFrame && isPaused)
            {
                HelpButton();
            }

            if (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.hKey.wasPressedThisFrame)
            {
                ButtonManager.Instance.Click();
            }
        }
        
        UpdateCameraZoom();
    }
    
    void UpdateCameraZoom()
    {
        if (ObstacleManager.Instance == null) return;
        
        float t = Mathf.InverseLerp(1f, ObstacleManager.Instance.maxIntensity, ObstacleManager.Instance.intensity);
        
        targetOrthoSize = Mathf.Lerp(baseOrthoSize, baseOrthoSize * 0.88f, t);
        
        mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, targetOrthoSize, Time.deltaTime * 8f);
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
        if (isSettings) return;

        isHelp = !isHelp;
        instructionsPage.SetActive(isHelp);
    }


    public void SettingsButton()
    {
        if (isHelp) return;

        isSettings = !isSettings;
        settingsPage.SetActive(isSettings);
    }
    
    public void PauseGame()
    {
        if (prism != null)
        {
            if (isPaused && (isHelp || isSettings)) return;

            isPaused = !isPaused;

            if (isPaused)
            {
                buttonImage.sprite = pausedSprite;
                Time.timeScale = 0f;
                BackgroundMusic.Instance.audioSource.Pause();
                shakeTimer = 0f;
                pauseText.SetActive(true);
                settingsButton.SetActive(true);
                if (helpButton != null) { helpButton.SetActive(true); }
            }
            else
            {
                buttonImage.sprite = unpausedSprite;
                Time.timeScale = 1f;
                BackgroundMusic.Instance.audioSource.UnPause();
                pauseText.SetActive(false);

                isHelp = false;
                isSettings = false;
                instructionsPage.SetActive(false);
                settingsPage.SetActive(false);
                settingsButton.SetActive(false);
                if (helpButton != null) { helpButton.SetActive(false); }
            }
        }
        else
        {
            isPaused = false;
            isHelp = false;
            isSettings = false;
            Time.timeScale = 1f;
            BackgroundMusic.Instance.audioSource.UnPause();
            pauseText.SetActive(false);
            instructionsPage.SetActive(false);
            settingsPage.SetActive(false);
        }
    }

}
