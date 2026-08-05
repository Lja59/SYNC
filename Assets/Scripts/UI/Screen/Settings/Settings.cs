using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class Settings : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenAudioManager _audio;
    private VisualElement root;

    private Button backBtn;

    private Slider masterSlider;
    private Slider musicSlider;
    private Slider uiSlider;
    private Slider sfxSlider;

    private Label masterValue;
    private Label musicValue;
    private Label uiValue;
    private Label sfxValue;

    private bool isClosing;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        backBtn = root.Q<Button>("Back");

        masterSlider = root.Q<Slider>("MasterSlider");
        musicSlider = root.Q<Slider>("MusicSlider");
        uiSlider = root.Q<Slider>("UISlider");
        sfxSlider = root.Q<Slider>("SFXSlider");

        masterValue = root.Q<Label>("MasterValue");
        musicValue = root.Q<Label>("MusicValue");
        uiValue = root.Q<Label>("UIValue");
        sfxValue = root.Q<Label>("SFXValue");

        backBtn.clicked += OnBack;

        isClosing = false;

        InitializeSlider(masterSlider, AudioManager.Instance.MasterVolume);
        InitializeSlider(musicSlider, AudioManager.Instance.MusicVolume);
        InitializeSlider(uiSlider, AudioManager.Instance.UIVolume);
        InitializeSlider(sfxSlider, AudioManager.Instance.SfxVolume);

        UpdateLabels();

        masterSlider.RegisterValueChangedCallback(OnMasterChanged);
        musicSlider.RegisterValueChangedCallback(OnMusicChanged);
        uiSlider.RegisterValueChangedCallback(OnUIChanged);
        sfxSlider.RegisterValueChangedCallback(OnSfxChanged);


        Theme.Instance.ApplyTheme(root);

        root.schedule.Execute(PlayIntro);
    }

    private void OnDisable()
    {
        backBtn.clicked -= OnBack;

        masterSlider?.UnregisterValueChangedCallback(OnMasterChanged);
        musicSlider?.UnregisterValueChangedCallback(OnMusicChanged);
        uiSlider?.UnregisterValueChangedCallback(OnUIChanged);
        sfxSlider?.UnregisterValueChangedCallback(OnSfxChanged);
    }
    private static void InitializeSlider(Slider slider, float db)
    {
        if (slider == null)
            return;

        slider.lowValue = 0f;
        slider.highValue = 100f;
        slider.value = DbToPercent(db);
    }
    private void OnMasterChanged(ChangeEvent<float> evt)
    {
        AudioManager.Instance.SetMasterVolume(PercentToDb(evt.newValue));
        UpdateLabels();
    }

    private void OnMusicChanged(ChangeEvent<float> evt)
    {
        AudioManager.Instance.SetMusicVolume(PercentToDb(evt.newValue));
        UpdateLabels();
    }

    private void OnUIChanged(ChangeEvent<float> evt)
    {
        AudioManager.Instance.SetUIVolume(PercentToDb(evt.newValue));
        UpdateLabels();
    }

    private void OnSfxChanged(ChangeEvent<float> evt)
    {
        AudioManager.Instance.SetSfxVolume(PercentToDb(evt.newValue));
        UpdateLabels();
    }
    private static float PercentToDb(float percent)
    {
        return Mathf.Lerp(-80f, 0f, percent / 100f);
    }

    private static int DbToPercent(float db)
    {
        return Mathf.RoundToInt(Mathf.InverseLerp(-80f, 0f, db) * 100f);
    }
    private void UpdateLabels()
    {
        masterValue.text = $"{masterSlider.value:0}%";
        musicValue.text = $"{musicSlider.value:0}%";
        uiValue.text = $"{uiSlider.value:0}%";
        sfxValue.text = $"{sfxSlider.value:0}%";
    }
    private void OnBack()
    {
        if (isClosing)
            return;
        isClosing = true;
        _audio.PlayBack();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.MainMenu)); });
    }
    public void PlayIntro()
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var actions = root.Q<VisualElement>(className: "settings-action");

        _audio.PlayIntro();
        title?.FadeTranslateIn(new Translate(0, -50), 100);
        actions?.FadeTranslateIn(new Translate(0, 50), 250);
    }


    public void PlayOutro(Action onComplete)
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var actions = root.Q<VisualElement>(className: "settings-action");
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