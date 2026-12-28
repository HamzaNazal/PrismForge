using UnityEngine;

public class BackgroundColorCycler : MonoBehaviour
{
    private Color[] colors = new Color[]
    {
        new Color(0.02f, 0.02f, 0.05f),
        new Color(0.04f, 0.07f, 0.16f),
        new Color(0.11f, 0.05f, 0.18f),
        new Color(0.00f, 0.00f, 0.01f),
        new Color(0.16f, 0.09f, 0.04f),
        new Color(0.04f, 0.13f, 0.09f),
        new Color(0.08f, 0.09f, 0.14f),
        new Color(0.00f, 0.00f, 0.01f)
    };
    
    private float colorChangeSpeed = 0.1f;

    private Camera mainCam;
    private static int currentColorIndex = 0;
    private static int nextColorIndex = 1;
    private static float transitionProgress = 0f;

    public Material firstTint;
    public Material secondTint;

    public Material firstTintOriginal;
    public Material secondTintOriginal;
    
    private PlayerController playerController;

    void Start()
    {
        if (GameObject.Find("Prism") != null)
        {
            playerController = GameObject.Find("Prism").GetComponent<PlayerController>();
        }
        mainCam = Camera.main;
        UpdateColors();
        UpdateMaterials();
    }

    void Update()
    {
        if (colors.Length < 2) return;
        
        if (playerController != null)
        {
            if (!playerController.nova)
            {
                if (GameColors.currentDifficultyIndex == 0) { colorChangeSpeed = 0.06f;}
                else if (GameColors.currentDifficultyIndex == 2) { colorChangeSpeed = 0.125f;}
                else { colorChangeSpeed = 0.1f;}
            }
            else
            {
                colorChangeSpeed = 1f;
            }
        }
        else
        {
            if (GameColors.currentDifficultyIndex == 0) { colorChangeSpeed = 0.06f;}
            else if (GameColors.currentDifficultyIndex == 2) { colorChangeSpeed = 0.125f;}
            else { colorChangeSpeed = 0.1f;}
        }

        if (ObstacleManager.Instance != null)
        {
            transitionProgress += Time.deltaTime * colorChangeSpeed * ObstacleManager.Instance.intensity;
        }
        else
        {
            transitionProgress += Time.deltaTime * colorChangeSpeed;
        }
        
        if (transitionProgress >= 1f)
        {
            transitionProgress = 0f;
            currentColorIndex = nextColorIndex;
            nextColorIndex = (nextColorIndex + 1) % colors.Length;
        }

        UpdateColors();
    }

    public void UpdateMaterials()
    {
        if (firstTint != null) firstTint.color = GameColors.firstColor;
        if (secondTint != null) secondTint.color = GameColors.secondColor;

        if (firstTintOriginal != null) firstTint.color = firstTintOriginal.color * 1.75f;
        if (secondTintOriginal != null) secondTint.color = secondTintOriginal.color * 1.75f;
    }

    private void UpdateColors()
    {
        if (colors.Length >= 2)
        {
            mainCam.backgroundColor = Color.Lerp(colors[currentColorIndex], colors[nextColorIndex], transitionProgress);
        }
    }
}