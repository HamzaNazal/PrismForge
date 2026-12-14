using UnityEngine;

public enum ColorTypes
{
    First,
    Second
}

public static class GameColors
{
    public static readonly Color Blue = new Color32(0, 194, 255, 255);
    public static readonly Color Red = new Color32(255, 65, 0, 255);
    public static readonly Color Purple = new Color32(100, 0, 235, 255);
    public static readonly Color Yellow = new Color32(255, 215, 0, 255);
    public static readonly Color Orange =  new Color32(255, 100, 0, 255);
    public static readonly Color Green =  new Color32(0, 205, 0, 255);
    
    public static Color[] colors = new Color[]
    {
        Blue, Red, Purple, Yellow, Orange, Green
    };
    
    public static string[] colorNames = new string[]
    {
        "Blue", "Red", "Purple", "Yellow", "Orange", "Green"
    };

    public static string[] difficulties = new string[]
    {
        "Easy", "Normal", "Hard"
    };
    
    public static int currentDifficultyIndex = PlayerPrefs.GetInt("CurrentDifficultyIndex", 0);
    public static int firstColorIndex = PlayerPrefs.GetInt("FirstColorIndex", 0);
    public static int secondColorIndex = PlayerPrefs.GetInt("SecondColorIndex", 0);
    
    public static Color firstColor = GameColors.colors[GameColors.firstColorIndex];
    public static Color secondColor = GameColors.colors[GameColors.secondColorIndex];
}