using UnityEngine;
using System;
public enum ColorTypes
{
    First,
    Second
}

public static class GameColorsExtensions
{
    public static ColorTypes Opposite(this ColorTypes color)
    {
        return color switch
        {
            ColorTypes.First => ColorTypes.Second,
            ColorTypes.Second => ColorTypes.First,
            _ => throw new ArgumentOutOfRangeException(nameof(color), $"No opposite defined for {color}")
        };
    }
}


public static class GameColors
{
    public static readonly Color Blue      = new Color32(0, 35, 195, 255);
    public static readonly Color Red       = new Color32(255, 12, 12, 255);
    public static readonly Color Purple    = new Color32(60, 0, 185, 255);
    public static readonly Color Yellow    = new Color32(255, 210, 0, 255);
    public static readonly Color Orange    = new Color32(255, 75, 0, 255);
    public static readonly Color Green     = new Color32(15, 235, 35, 255);
    public static readonly Color Pink      = new Color32(255, 75, 145, 255);
    public static readonly Color Turquoise = new Color32(0, 235, 195, 255);
    public static readonly Color White     = new Color32(190, 195, 210, 255);
    
    public static Color[] colors = new Color[]
    {
        Blue, Red, Purple, Yellow, Orange, Green, Pink, Turquoise, White
    };
    
    public static string[] colorNames = new string[]
    {
        "Blue", "Red", "Purple", "Yellow", "Orange", "Green", "Pink", "Turquoise", "White"
    };

    public static string[] difficulties = new string[]
    {
        "Easy", "Normal", "Hard"
    };
    
    public static int currentDifficultyIndex = PlayerPrefs.GetInt("CurrentDifficultyIndex", 0);
    public static int firstColorIndex = PlayerPrefs.GetInt("FirstColorIndex", 1);
    public static int secondColorIndex = PlayerPrefs.GetInt("SecondColorIndex", 0);
    
    public static Color firstColor = GameColors.colors[GameColors.firstColorIndex];
    public static Color secondColor = GameColors.colors[GameColors.secondColorIndex];
    
}
