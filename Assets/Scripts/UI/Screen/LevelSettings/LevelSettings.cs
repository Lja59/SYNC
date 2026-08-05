using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class LevelSettings : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenAudioManager _audio;
    [SerializeField] private LevelRuntimeManager levelManager;

    private VisualElement root;

    private Button backBtn;
    private Button playBtn;
    private Button editBtn;
    private Button saveBtn;
    private Button deleteBtn;

    private Button smallBtn;
    private Button mediumBtn;
    private Button largeBtn; 
    private Button customBtn;

    private VisualElement customSizePanel;
    private IntegerField widthField;
    private IntegerField heightField;

    private Label title;
    private Label sizeText;

    private TextField levelName;
    private TextField levelDescription;

    private VisualElement thumbnail;

    private LevelRuntimeData currentLevel;
    private ScreenPanel backScreen;
    private LevelSize size = LevelSize.Small;
    private int width = 0;
    private int height = 0;

    private Dictionary<LevelSize, (int width, int height)> levelDimensions = new()
    {
        { LevelSize.Small, (18, 10) },
        { LevelSize.Medium, (28, 16) },
        { LevelSize.Large, (38, 22) }
    };

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        backBtn = root.Q<Button>("Back");
        playBtn = root.Q<Button>("Play");
        editBtn = root.Q<Button>("Edit");
        saveBtn = root.Q<Button>("Save");
        deleteBtn = root.Q<Button>("Delete");

        smallBtn = root.Q<Button>("Small");
        mediumBtn = root.Q<Button>("Medium");
        largeBtn = root.Q<Button>("Large");
        customBtn = root.Q<Button>("Custom");

        customSizePanel = root.Q<VisualElement>("CustomSizePanel");
        widthField = root.Q<IntegerField>("Width");
        heightField = root.Q<IntegerField>("Height");

        title = root.Q<Label>("Title");
        sizeText = root.Q<Label>("SizeText");

        levelName = root.Q<TextField>("LevelName");
        levelDescription = root.Q<TextField>("LevelDescription");

        thumbnail = root.Q<VisualElement>("Thumbnail");

        backBtn.clicked += OnBack;
        playBtn.clicked += PlayCurrentLevel;
        editBtn.clicked += EditCurrentLevel;
        saveBtn.clicked += SaveCurrentLevel;
        deleteBtn.clicked += DeleteCurrentLevel;

        smallBtn.clicked += SmallLevel;
        mediumBtn.clicked += MediumLevel;
        largeBtn.clicked += LargeLevel; 
        customBtn.clicked += CustomLevel;

        widthField.RegisterValueChangedCallback(evt =>
        {
            widthField.SetValueWithoutNotify(Mathf.Clamp(evt.newValue, 5, levelDimensions[LevelSize.Large].width));
            CheckSize();
        });

        heightField.RegisterValueChangedCallback(evt =>
        {
            heightField.SetValueWithoutNotify(Mathf.Clamp(evt.newValue, 5, levelDimensions[LevelSize.Large].height));
            CheckSize();
        });

        Theme.Instance.ApplyTheme(root);

        root.schedule.Execute(PlayIntro);
    }

    private void OnDisable()
    {
        backBtn.clicked -= OnBack;
        playBtn.clicked -= PlayCurrentLevel;
        editBtn.clicked -= EditCurrentLevel;
        saveBtn.clicked -= SaveCurrentLevel;
        deleteBtn.clicked -= DeleteCurrentLevel;

        smallBtn.clicked -= SmallLevel;
        mediumBtn.clicked -= MediumLevel;
        largeBtn.clicked -= LargeLevel;
        customBtn.clicked -= CustomLevel;
    }

    public void Setup(LevelRuntimeData level, ScreenPanel previousScreen)
    {
        levelManager.ResetLevel();

        backScreen = previousScreen;
        size = LevelSize.Small;

        if (level == null)
        {
            ResetLevel();
            return;
        }

        currentLevel = level;

        levelManager.SetupLevel(level);

        RefreshPanel();
        RefreshActionPanel();
        RefreshSizePanel();
        RefreshEditable();
    }
    private void ResetLevel()
    {
        currentLevel = null;

        levelName.value = "";
        levelDescription.value = "";

        thumbnail.style.backgroundImage = null;
    }

    private void RefreshPanel()
    {
        levelName.value = currentLevel.levelName;
        levelDescription.value = currentLevel.description;

        var sprite = LevelThumbnail.Instance.GenerateThumbnail(currentLevel);

        thumbnail.style.backgroundImage = new StyleBackground(sprite);
    }
    private void RefreshEditable()
    {
        bool editable = !currentLevel.officialLevel;

        levelName.SetEnabled(editable);
        levelDescription.SetEnabled(editable);
    }
    private void RefreshActionPanel()
    {
        bool editable = !currentLevel.officialLevel;

        editBtn.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;
        saveBtn.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;
        deleteBtn.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;
    }
    private void RefreshSizePanel()
    {
        bool isNew = currentLevel.IsNewLevel();

        smallBtn.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;
        mediumBtn.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;
        largeBtn.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;
        customBtn.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;

        sizeText.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;

        customSizePanel.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;

        bool editable = size == LevelSize.Custom;

        widthField.SetEnabled(editable);
        heightField.SetEnabled(editable);

        CheckSize();

        widthField.SetValueWithoutNotify(width);
        heightField.SetValueWithoutNotify(height);

        sizeText.text = $"Level Size : {size}";
    }
    private void CheckSize()
    {
        if (size == LevelSize.Custom)
        {
            width = widthField.value;
            height = heightField.value;

            if (width < height)
            {
                width = height;
                widthField.SetValueWithoutNotify(width);
            }
        }
        else
        {
            if (!levelDimensions.TryGetValue(size, out var dimensions))
                return;
            width = dimensions.width;
            height = dimensions.height;
        }
    }

    private void ApplyModification()
    {
        CheckSize();
        currentLevel.levelName = levelName.value;
        currentLevel.description = levelDescription.value;

        if (currentLevel.IsNewLevel())
            currentLevel.CreateNewLevel(width, height);

        levelManager.SaveLevel();

        RefreshSizePanel();
    }
    private void OnBack()
    {
        _audio.PlayBack();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(backScreen)); });
    }
    private void PlayCurrentLevel()
    {
        if (currentLevel == null)
            return;

        ApplyModification();

        _audio.PlayConfirm();
        PlayOutro(() => { levelManager.LaunchLevel(GameMode.Game); });
    }
    private void EditCurrentLevel()
    {
        if (currentLevel == null)
            return;

        ApplyModification();

        _audio.PlayConfirm();
        PlayOutro(() => { levelManager.LaunchLevel(GameMode.Editor); });
    }
    private void SaveCurrentLevel()
    {
        if (currentLevel == null)
            return;

        ApplyModification();
        _audio.PlaySelect();
    }
    private void DeleteCurrentLevel()
    {
        if (currentLevel == null)
            return;

        _audio.PlaySelect();
        PlayOutro(() => { levelManager.DeleteLevel(); });
    }

    private void SmallLevel()
    {
        size = LevelSize.Small;
        _audio.PlaySelect();
        RefreshSizePanel();
    }
    private void MediumLevel()
    {
        size = LevelSize.Medium;
        _audio.PlaySelect();
        RefreshSizePanel();
    }
    private void LargeLevel()
    {
        size = LevelSize.Large;
        _audio.PlaySelect();
        RefreshSizePanel();
    }
    private void CustomLevel()
    {
        size = LevelSize.Custom;
        _audio.PlaySelect();

        if (widthField.value < 5)
            widthField.value = 20;

        if (heightField.value < 5)
            heightField.value = 12;

        RefreshSizePanel();
    }

    public void PlayIntro()
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var body = root.Q<VisualElement>(className: "level-settings-body");
        var actions = root.Q<VisualElement>(className: "level-actions");

        _audio.PlayIntro();
        title.FadeTranslateIn(new Translate(0, -50), 0);
        body.FadeTranslateIn(new Translate(0, 50), 150);
        actions.FadeTranslateIn(new Translate(0, 50), 300);
    }
    public void PlayOutro(Action onComplete)
    {
        var title = root.Q<VisualElement>(className: "screen-title");
        var body = root.Q<VisualElement>(className: "level-settings-body");
        var actions = root.Q<VisualElement>(className: "level-actions");

        if (title == null || body == null || actions == null)
        {
            onComplete?.Invoke();
            return;
        }

        _audio.PlayOutro();
        title.FadeTranslateOut(new Translate(0, -50));
        body.FadeTranslateOut(new Translate(0, 50));
        actions.FadeTranslateOut(new Translate(0, 50));

        root.ScheduleAfter(500, onComplete);
    }
}