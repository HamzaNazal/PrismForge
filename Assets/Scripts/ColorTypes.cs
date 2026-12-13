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

    public static Color firstColor = Purple;
    public static Color secondColor = Yellow;
}