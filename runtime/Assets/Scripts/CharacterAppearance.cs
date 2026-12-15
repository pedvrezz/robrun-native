using System;
using UnityEngine;

public sealed class CharacterAppearance
{
    public Color HairColor { get; private set; }
    public Color EyebrowColor { get; private set; }
    public Color BeardColor { get; private set; }
    public Color SkinColor { get; private set; }
    public Color EyeColor { get; private set; }

    public CharacterAppearance()
    {
        HairColor = new Color(0.16f, 0.10f, 0.07f, 1f);
        EyebrowColor = HairColor;
        BeardColor = HairColor;
        SkinColor = Color.white;
        EyeColor = new Color(0.35f, 0.25f, 0.15f, 1f);
    }

    public static CharacterAppearance FromEnvironment()
    {
        var appearance = new CharacterAppearance();

        appearance.HairColor = ReadColor(
            "CHARACTER_HAIR_COLOR",
            appearance.HairColor);

        appearance.EyebrowColor = ReadColor(
            "CHARACTER_EYEBROW_COLOR",
            appearance.HairColor);

        appearance.BeardColor = ReadColor(
            "CHARACTER_BEARD_COLOR",
            appearance.HairColor);

        appearance.SkinColor = ReadColor(
            "CHARACTER_SKIN_COLOR",
            appearance.SkinColor);

        appearance.EyeColor = ReadColor(
            "CHARACTER_EYE_COLOR",
            appearance.EyeColor);

        return appearance;
    }

    private static Color ReadColor(
        string variable, Color fallback)
    {
        string value =
            Environment.GetEnvironmentVariable(variable);

        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        if (ColorUtility.TryParseHtmlString(value, out var color))
        {
            color.a = 1f;
            return color;
        }

        Debug.LogWarning(
            "APPEARANCE_INVALID_COLOR: " + variable);

        return fallback;
    }

    public void Log()
    {
        Debug.Log("APPEARANCE_HAIR_COLOR: " + HairColor);
        Debug.Log("APPEARANCE_EYEBROW_COLOR: " + EyebrowColor);
        Debug.Log("APPEARANCE_BEARD_COLOR: " + BeardColor);
        Debug.Log("APPEARANCE_SKIN_COLOR: " + SkinColor);
        Debug.Log("APPEARANCE_EYE_COLOR: " + EyeColor);
        Debug.Log("CHARACTER_APPEARANCE_READY");
    }
}
