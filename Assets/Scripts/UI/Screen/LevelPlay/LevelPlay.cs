using System;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class LevelPlay : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenAudioManager _audio;
    [SerializeField] private LevelRuntimeManager levelManager;

    [SerializeField] private Texture2D settingsIcon;
    private Button settingsButton;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        settingsButton = root.Q<Button>("LevelSettings");
        if(settingsButton != null )
            settingsButton.style.backgroundImage = new StyleBackground(settingsIcon);

        if (settingsButton != null)
            settingsButton.clicked += OnSettingsClicked;
    }

    private void OnDisable()
    {
        if (settingsButton != null)
            settingsButton.clicked -= OnSettingsClicked;
    }

    private void OnSettingsClicked()
    {
        _audio.PlaySelect();
        levelManager.LevelSettings();
    }
    public void PlayIntro() { }
    public void PlayOutro(Action onComplete) { }
}