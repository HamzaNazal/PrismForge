using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public static ButtonManager Instance;
    public AudioClip buttonClick;
    private AudioSource audioSource;
    
    void Awake() => Instance = this;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = buttonClick;
    }

    public void Click()
    {
        audioSource.Play();
    }
}
