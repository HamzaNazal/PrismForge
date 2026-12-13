using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    public static ButtonManager Instance;
    public AudioClip buttonClick;
    private AudioSource audioSource;

    private Animator animator;
    
    void Awake() => Instance = this;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = buttonClick;
    }

    public void Click()
    {
        audioSource.Play();
    }
    
    public void PlayScene()
    {
        SceneManager.LoadScene(0);
    }

    public void PlayButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("PlayButtonPressed");
        }
    }

    public void ReplayButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("ReplayButtonPressed");
            BackgroundMusic.Instance.FadeOut();
        }
    }
    
    public void HomeButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("HomeButtonPressed");
            BackgroundMusic.Instance.FadeOut();
        }
    }

    public void HomeScene()
    {
        SceneManager.LoadScene(1);
    }

    public void CustomizeScene()
    {
        SceneManager.LoadScene(2);
    }
}
