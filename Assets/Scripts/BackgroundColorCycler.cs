using UnityEngine;

public class BackgroundColorCycler : MonoBehaviour
{
    public Color[] colors;
    public float colorChangeSpeed = 0.02f;

    private Camera mainCam;
    private int currentColorIndex = 0;
    private int nextColorIndex = 1;
    private float transitionProgress = 0f;

    public Material firstTint;
    public Material secondTint;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (colors.Length < 2) return;
        
        transitionProgress += Time.deltaTime * colorChangeSpeed;
        
        mainCam.backgroundColor = Color.Lerp(colors[currentColorIndex], colors[nextColorIndex], transitionProgress);
        
        if (transitionProgress >= 1f)
        {
            transitionProgress = 0f;
            currentColorIndex = nextColorIndex;
            nextColorIndex = (nextColorIndex + 1) % colors.Length;
        }
        
        firstTint.color = GameColors.firstColor;
        secondTint.color = GameColors.secondColor;
    }
}