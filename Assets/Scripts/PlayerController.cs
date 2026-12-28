using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip electricHumSFX;
    
    private float currentSpeed;
    private float maxSpeed = 455f;
    private float targetSpeed = 450f;
    private float acceleration = 0.045f;
    private float velocity = 0f;
    
    public Vector3 originalScale;

    public GameObject faintPrism;
    public GameObject deathParticles;

    private float halfScreenWidth;
    
    public int novaCounter = 0;
    public bool nova = false;

    void Start()
    {
        halfScreenWidth = Screen.width / 2;
        audioSource = GetComponent<AudioSource>();
        
        if (electricHumSFX != null && audioSource != null)
        {
            audioSource.clip = electricHumSFX;
            audioSource.loop = true;
            audioSource.Play();
        }
        originalScale = gameObject.transform.localScale;
        
        var deathParticlesMain = deathParticles.GetComponent<ParticleSystem>().main;
        deathParticlesMain.startColor = new ParticleSystem.MinMaxGradient(GameColors.firstColor, GameColors.secondColor);
    }
    
    void LateUpdate()
    {
        float inputDir = 0f;
        float halfScreen = Screen.width * 0.5f;
        
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            float touchX = Touchscreen.current.primaryTouch.position.ReadValue().x;
            inputDir = touchX < halfScreen ? 1f : -1f;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            float mouseX = Mouse.current.position.ReadValue().x;
            inputDir = mouseX < halfScreen ? 1f : -1f;
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                inputDir = 1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                inputDir = -1f;
        }

        targetSpeed = inputDir * maxSpeed;
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref velocity, acceleration);

        transform.Rotate(Vector3.back, currentSpeed * Time.deltaTime);
        faintPrism.transform.Rotate(Vector3.forward, (currentSpeed / 80f) * Time.deltaTime);

        if (electricHumSFX != null && audioSource != null)
        {
            audioSource.volume = Mathf.Lerp(0f, 0.3f, Mathf.Abs(currentSpeed) / maxSpeed);
        }

        if (Time.timeScale == 0)
        {
            audioSource.volume = 0f;
        }

        transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 12f);
    }


    public void Punch(float multiplier = 1.2f)
    {
        transform.localScale = originalScale * multiplier;
    }
}
