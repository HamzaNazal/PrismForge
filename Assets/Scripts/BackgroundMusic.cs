using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip music;
    
    public static BackgroundMusic Instance;

    private float timer = 0f;
    private float fadeDuration = 5f;
    
    private PlayerController playerController;
    
    void Awake()
    {
        Instance = this;
        
        audioSource = GetComponent<AudioSource>();
        
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = music;
        audioSource.loop = true;
        
        playerController = GameObject.Find("Prism").GetComponent<PlayerController>();
    }
    
    void Start() => audioSource.Play();
    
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
                audioSource.pitch = 1.5f;
            }
            else
            {
                audioSource.pitch = 1f;
            }
        }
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
