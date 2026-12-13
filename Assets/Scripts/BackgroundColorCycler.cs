using UnityEngine;

public class BackgroundColorCycler : MonoBehaviour
{
    private Color[] colors = new Color[]
    {
        new Color(0.02f, 0.02f, 0.05f),
        new Color(0.04f, 0.07f, 0.16f),
        new Color(0.11f, 0.05f, 0.18f),
        new Color(0.20f, 0.06f, 0.15f),
        new Color(0.04f, 0.14f, 0.18f),
        new Color(0.18f, 0.05f, 0.06f),
        new Color(0.16f, 0.09f, 0.04f),
        new Color(0.04f, 0.13f, 0.09f),
        new Color(0.08f, 0.09f, 0.14f),
        new Color(0.00f, 0.00f, 0.01f)
    };
    
    private float colorChangeSpeed = 0.01f;

    private Camera mainCam;
    private static int currentColorIndex = 0;
    private static int nextColorIndex = 1;
    private static float transitionProgress = 0f;

    public Material firstTint;
    public Material secondTint;

    void Start()
    {
        mainCam = Camera.main;
        UpdateColors();
    }

    void Update()
    {
        if (colors.Length < 2) return;
        
        transitionProgress += Time.deltaTime * colorChangeSpeed;
        
        if (transitionProgress >= 1f)
        {
            transitionProgress = 0f;
            currentColorIndex = nextColorIndex;
            nextColorIndex = (nextColorIndex + 1) % colors.Length;
        }

        UpdateColors();
    }

    private void UpdateColors()
    {
        if (colors.Length >= 2)
        {
            mainCam.backgroundColor = Color.Lerp(colors[currentColorIndex], colors[nextColorIndex], transitionProgress);
        }

        firstTint.color = GameColors.firstColor;
        secondTint.color = GameColors.secondColor;
    }
}