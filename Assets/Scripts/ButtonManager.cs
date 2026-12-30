using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ButtonManager : MonoBehaviour
{
    public static ButtonManager Instance;
    public AudioClip buttonClick;
    private AudioSource audioSource;

    public TextMeshProUGUI firstColorText;
    public TextMeshProUGUI secondColorText;
    public TextMeshProUGUI difficultyText;
    private BackgroundColorCycler backgroundColorCycler;
    
    private Animator animator;
    
    void Awake() => Instance = this;
    
    void Start()
    {
        if (GameObject.Find("Main Camera") != null)
        {
            backgroundColorCycler = GameObject.Find("Main Camera").GetComponent<BackgroundColorCycler>();
        }
        
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = buttonClick;
        
        if (firstColorText != null)
        {
            firstColorText.text = GameColors.colorNames[GameColors.firstColorIndex];
        }
        
        if (secondColorText != null)
        {
            secondColorText.text = GameColors.colorNames[GameColors.secondColorIndex];
        }

        if (difficultyText != null)
        {
            difficultyText.text = GameColors.difficulties[GameColors.currentDifficultyIndex];
        }
    }

    void Update()
    {
        audioSource.volume = PlayerPrefs.GetFloat("SFX", 0.5f);
    }

    public void Click()
    {
        audioSource.Play();
    }
    
    public void PlayScene()
    {
        SceneManager.LoadScene(2);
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
        }
    }
    
    public void HomeButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("HomeButtonPressed");
        }
    }
    
    public void ReturnToHomeButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("ReturnToHomeButtonPressed");
        }
    }

    public void DestroyObstacles()
    {
        foreach (GameObject obstacle in GameObject.FindGameObjectsWithTag("Obstacle"))
        {
            obstacle.GetComponent<ObstacleMovement>().FadeOut();
        }
    }
    
    public void CustomizeButton()
    {
        if (animator != null)
        {
            animator.SetTrigger("CustomizeButtonPressed");
        }
    }

    public void HomeScene()
    {
        SceneManager.LoadScene(0);
    }

    public void CustomizeScene()
    {
        SceneManager.LoadScene(1);
    }

    public void RightUpperColorButton()
    {
        int len = GameColors.colors.Length;
        
        GameColors.firstColorIndex = (GameColors.firstColorIndex + 1) % len;
        
        if (GameColors.firstColorIndex == GameColors.secondColorIndex)
        {
            GameColors.firstColorIndex = (GameColors.firstColorIndex + 1) % len;
        }
        PlayerPrefs.SetInt("FirstColorIndex", GameColors.firstColorIndex);
        GameColors.firstColor = GameColors.colors[GameColors.firstColorIndex];

        if (firstColorText != null)
        {
            firstColorText.text = GameColors.colorNames[GameColors.firstColorIndex];
        }
        
        backgroundColorCycler.UpdateMaterials();
    }
    
    public void LeftUpperColorButton()
    {
        int len = GameColors.colors.Length;
        
        GameColors.firstColorIndex = (GameColors.firstColorIndex - 1 + len) % len;
        
        if (GameColors.firstColorIndex == GameColors.secondColorIndex)
        {
            GameColors.firstColorIndex = (GameColors.firstColorIndex - 1 + len) % len;
        }
        PlayerPrefs.SetInt("FirstColorIndex", GameColors.firstColorIndex);
        GameColors.firstColor = GameColors.colors[GameColors.firstColorIndex];
        
        if (firstColorText != null)
        {
            firstColorText.text = GameColors.colorNames[GameColors.firstColorIndex];
        }
        
        backgroundColorCycler.UpdateMaterials();
    }

    public void RightDifficultyButton()
    {
        if ((GameColors.currentDifficultyIndex + 1) == GameColors.difficulties.Length)
        {
            GameColors.currentDifficultyIndex = 0;
        }
        else
        {
            GameColors.currentDifficultyIndex++;
        }
        
        if (difficultyText != null)
        {
            difficultyText.text = GameColors.difficulties[GameColors.currentDifficultyIndex];
        }
    }
    
    public void LeftDifficultyButton()
    {
        if (GameColors.currentDifficultyIndex == 0)
        {
            GameColors.currentDifficultyIndex = GameColors.difficulties.Length - 1;
        }
        else
        {
            GameColors.currentDifficultyIndex--;
        }
        
        if (difficultyText != null)
        {
            difficultyText.text = GameColors.difficulties[GameColors.currentDifficultyIndex];
        }
    }
    
    public void RightLowerColorButton()
    {
        int len = GameColors.colors.Length;
        
        GameColors.secondColorIndex = (GameColors.secondColorIndex + 1) % len;
        
        if (GameColors.secondColorIndex == GameColors.firstColorIndex)
        {
            GameColors.secondColorIndex = (GameColors.secondColorIndex + 1) % len;
        }
        PlayerPrefs.SetInt("SecondColorIndex", GameColors.secondColorIndex);
        GameColors.secondColor = GameColors.colors[GameColors.secondColorIndex];

        if (secondColorText != null)
        {
            secondColorText.text = GameColors.colorNames[GameColors.secondColorIndex];
        }
        
        backgroundColorCycler.UpdateMaterials();
    }
    
    public void LeftLowerColorButton()
    {
        int len = GameColors.colors.Length;
        
        GameColors.secondColorIndex = (GameColors.secondColorIndex - 1 + len) % len;
        
        if (GameColors.secondColorIndex == GameColors.firstColorIndex)
        {
            GameColors.secondColorIndex = (GameColors.secondColorIndex - 1 + len) % len;
        }
        PlayerPrefs.SetInt("SecondColorIndex", GameColors.secondColorIndex);
        GameColors.secondColor = GameColors.colors[GameColors.secondColorIndex];
        
        if (secondColorText != null)
        {
            secondColorText.text = GameColors.colorNames[GameColors.secondColorIndex];
        }
        
        backgroundColorCycler.UpdateMaterials();
    }
}
