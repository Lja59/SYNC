using UnityEngine;

[CreateAssetMenu(menuName = "Game/OnOff Color Palette")]
public class OnOffColorPalette : ScriptableObject
{
    [SerializeField] private OnOffColorData[] _colors = System.Array.Empty<OnOffColorData>();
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
        return Color.magenta; // Error color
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