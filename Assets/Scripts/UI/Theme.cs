using UnityEngine;
using UnityEngine.UIElements;

public sealed class Theme : MonoBehaviour
{
    public static Theme Instance { get; private set; }

    [Header("Theme")]
    [SerializeField] private FontDefinition mainFont;
    [SerializeField] private Texture2D background;

    public FontDefinition MainFont => mainFont;
    public Texture2D Background => background;

    private void Awake()
    {
        Instance = this;
    }
    public void ApplyTheme(VisualElement root)
    {
        root.Query<VisualElement>(className: "font-main").ForEach(element => { element.style.unityFontDefinition = mainFont; });
        root.Query<VisualElement>(className: "screen-background").ForEach(element => { element.style.backgroundImage = new StyleBackground(background); });
    }
}