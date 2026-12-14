using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip music;
    
    public static BackgroundMusic Instance;

    private float timer = 0f;
    private float fadeDuration = 5f;
    
    void Awake()
    {
        Instance = this;
        
        audioSource = GetComponent<AudioSource>();
        
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = music;
        audioSource.loop = true;
        
        // DontDestroyOnLoad(gameObject);
    }
    
    void Start() => audioSource.Play();
    
    void Update()
    {
        if (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(0f, 0.3f, timer / fadeDuration);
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
