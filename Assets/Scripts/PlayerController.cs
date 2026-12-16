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
    
    private Vector3 originalScale;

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
        if (Pointer.current != null)
        {
            if (Pointer.current.press.isPressed)
            {
                if (Pointer.current.position.ReadValue().x < halfScreenWidth)
                {
                    targetSpeed = maxSpeed;
                }
                else
                {
                    targetSpeed = -maxSpeed;
                }
            }
        }
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                targetSpeed = maxSpeed;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                targetSpeed = -maxSpeed;
            }
            else
            {
                targetSpeed = 0;
            }
        }
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref velocity, acceleration);
        
        gameObject.transform.Rotate(Vector3.back, currentSpeed * Time.deltaTime);
        faintPrism.transform.Rotate(Vector3.forward, currentSpeed/80 * Time.deltaTime);

        if (electricHumSFX != null && audioSource != null)
        {
            audioSource.volume = Mathf.Lerp(0, 0.3f, Mathf.Abs(currentSpeed));
        }
        
        transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 12);
    }

    public void Punch(float multiplier = 1.2f)
    {
        transform.localScale = originalScale * multiplier;
    }
}
