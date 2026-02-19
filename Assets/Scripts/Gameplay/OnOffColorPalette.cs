using UnityEngine;

/// <summary>
/// Maps each <see cref="OnOffColor"/> to four tint colours:
/// ON-primary, ON-secondary, OFF-primary, OFF-secondary.
/// </summary>
[CreateAssetMenu(menuName = "Game/OnOff Color Palette")]
public class OnOffColorPalette : ScriptableObject
{
    [SerializeField] private OnOffColorData[] _colors = System.Array.Empty<OnOffColorData>();

    /// <summary>
    /// Returns the tint for the given colour/state combination.
    /// </summary>
    /// <param name="colorName">The logical colour to look up.</param>
    /// <param name="isOn">Whether the switch is in the ON state.</param>
    /// <param name="principal">
    ///   <c>true</c> for the primary (fill) tint; <c>false</c> for the secondary (border) tint.
    /// </param>
    public Color GetColor(OnOffColor colorName, bool isOn, bool principal)
    {
        foreach (var data in _colors)
        {
            if (data.ColorName != colorName) continue;

            if (isOn)
                return principal ? data.ColorOn1 : data.ColorOn2;

            return principal ? data.ColorOff1 : data.ColorOff2;
        }

        Debug.LogError($"[OnOffColorPalette] No entry found for colour '{colorName}'.");
        return Color.magenta; // Obvious error colour.
    }
}

[System.Serializable]
public struct OnOffColorData
{
    public OnOffColor ColorName;

    [Tooltip("Primary (fill) colour when the switch is ON.")]
    public Color ColorOn1;
    [Tooltip("Secondary (border) colour when the switch is ON.")]
    public Color ColorOn2;

    [Tooltip("Primary (fill) colour when the switch is OFF.")]
    public Color ColorOff1;
    [Tooltip("Secondary (border) colour when the switch is OFF.")]
    public Color ColorOff2;
}