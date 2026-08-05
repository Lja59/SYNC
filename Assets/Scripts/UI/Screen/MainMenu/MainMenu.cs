using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenAudioManager _audio;
    private Button campaignBtn;
    private Button myLevelBtn;
    private Button settingsBtn;
    private Button quitBtn;

    private VisualElement root;
    private bool isClosing;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        campaignBtn = root.Q<Button>("CampaignButton");
        myLevelBtn = root.Q<Button>("MyLevelsButton");
        settingsBtn = root.Q<Button>("SettingsButton");
        quitBtn = root.Q<Button>("QuitButton");

        isClosing = false;

        campaignBtn.clicked += OnCampaignClicked;
        myLevelBtn.clicked += OnMyLevelsClicked;
        settingsBtn.clicked += OnSettingsClicked;
        quitBtn.clicked += OnQuitClicked;

        Theme.Instance.ApplyTheme(root);

        root.schedule.Execute(PlayIntro);
    }
    private void OnDisable()
    {
        campaignBtn.clicked -= OnCampaignClicked;
        myLevelBtn.clicked -= OnMyLevelsClicked;
        settingsBtn.clicked -= OnSettingsClicked;
        quitBtn.clicked -= OnQuitClicked;
    }

    private void OnCampaignClicked()
    {
        if (isClosing) return;
        isClosing = true;
        _audio.PlayNext();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.Campaign)); });
    }
    private void OnMyLevelsClicked()
    {
        if (isClosing) return;
        isClosing = true;
        _audio.PlayNext();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.MyLevels)); });
    }
    private void OnSettingsClicked()
    {
        if (isClosing) return;
        isClosing = true;
        _audio.PlayNext();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.Settings)); });
    }
    private void OnQuitClicked()
    {
        if (isClosing) return;
        isClosing = true;
        _audio.PlayNext();
        PlayOutro(() => { Application.Quit(); });
    }

    public void PlayIntro()
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var actions = root.Q<VisualElement>(className: "main-menu-action");

        _audio.PlayIntro();
        title.FadeTranslateIn(new Translate(0, -50), 100);
        actions.FadeTranslateIn(new Translate(0, 50), 250);
    }
    public void PlayOutro(Action onComplete)
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var actions = root.Q<VisualElement>(className: "main-menu-action");

        if (title == null || actions == null)
        {
            onComplete?.Invoke();
            return;
        }

        _audio.PlayOutro();
        title.FadeTranslateOut(new Translate(0, -50));
        actions.FadeTranslateOut(new Translate(0, 50));

        root.ScheduleAfter(350, onComplete);
    }
}