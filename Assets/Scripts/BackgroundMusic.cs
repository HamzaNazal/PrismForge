using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip music;
    
    public static BackgroundMusic Instance;
    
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
        if (playerController != null)
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0.3f, Time.deltaTime / 2.5f);
            
            if (playerController.nova)
            {
                
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, currentPitch * 1.5f, Time.deltaTime / 2f);
            }
            else
            {
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, currentPitch, Time.deltaTime / 2.5f);
            }
        }
        else
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0, Time.deltaTime / 2.5f);
        }
        
        currentPitch = ObstacleManager.Instance.intensity;
    }
}
