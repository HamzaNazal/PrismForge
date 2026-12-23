using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip music;
    
    public static BackgroundMusic Instance;

    private float timer = 0f;
    private float fadeDuration = 5f;
    
    private PlayerController playerController;

    private float currentPitch = 1f;
    
    void Awake()
    {
        Instance = this;
        
        audioSource = GetComponent<AudioSource>();
        
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = music;
        audioSource.loop = true;
        
        playerController = GameObject.Find("Prism").GetComponent<PlayerController>();
    }

    void Start()
    {
        audioSource.Play(); currentPitch = ObstacleManager.Instance.intensity;    
    }
    
    void Update()
    {
        if (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(0f, 0.3f, timer / fadeDuration);
        }

        if (playerController != null)
        {
            if (playerController.nova)
            {
                
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, currentPitch * 1.5f, Time.deltaTime);
            }
            else
            {
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, currentPitch, Time.deltaTime);
            }
        }
        
        currentPitch = ObstacleManager.Instance.intensity;
    }

    public void FadeOut()
    {
        timer = 0f;
        while (timer < 0.5f)
        {
            timer += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(0.3f, 0f, timer / 0.5f);
        }
    }
}
