using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class LevelEditor : MonoBehaviour, IScreen
{
    private static WaitForSeconds _waitForSeconds2 = new(2f);
    [SerializeField] private ScreenAudioManager _audio;
    [SerializeField] private LevelRuntimeEditor _editor;
    [SerializeField] private LevelRuntimeManager _levelManager;

    [Header("Icons")]
    [SerializeField] private List<EditColorUI> colorIcons;

    [SerializeField] private Texture2D activeSelected;
    [SerializeField] private Texture2D activeUnselected;

    private VisualElement root;

    [Header("Brush Icons")]
    [SerializeField] private List<EditObjectUI> objectsIcons;
    [SerializeField] private Texture2D linkIcon;
    [SerializeField] private Texture2D settingsIcon;
    // Brush
    private readonly Dictionary<ObjectType, Button> brushButtons = new();
    private readonly Dictionary<ObjectType, Action> brushHandlers = new();
    // Tools
    private Button linkPortalsBtn;
    private Label editorInfo;
    private Button settingsLevelBtn;
    // Edit panel
    private VisualElement editPanel;
    private readonly Dictionary<OnOffColor, Button> colorButtons = new();
    private readonly Dictionary<OnOffColor, Action> colorHandlers = new();
    private Button activeBtn;

    private Camera editorCamera;

    private ObjectType selectedType = ObjectType.Ground;

    private TilePosition editPosition;
    private OnOffColor editColor = OnOffColor.Blue;
    private bool editActive = true;

    private Action onActiveClicked;
    private Action onLinkClicked;
    private Action onSettingsClicked;
    public static bool IsMouseOverUI { get; private set; }

    // Astuces génériques affichées dans le label PortalInfo selon l'outil sélectionné.
    // Le mode "liaison de portails" a toujours priorité sur ces astuces.
    private static readonly Dictionary<ObjectType, string> ToolHints = new()
    {
        { ObjectType.Ground, "Clic gauche : placer  •  Clic droit : effacer" },
        { ObjectType.Block, "Clic gauche : placer  •  Clic droit : effacer  •  Double-clic : propriétés" },
        { ObjectType.Switch, "Clic gauche : placer  •  Clic droit : effacer  •  Double-clic : propriétés" },
        { ObjectType.Portal, "Clic sur case vide : placer  •  Clic sur portail : lier  •  Double-clic : propriétés" },
        { ObjectType.Player, "Maintenir clic gauche : déplacer  •  Clic droit : supprimer" },
        { ObjectType.Goal, "Maintenir clic gauche : déplacer  •  Clic droit : supprimer" },
    };

    private bool _linkModeActive;

    [Serializable]
    public struct EditColorUI
    {
        public OnOffColor Color;
        public Texture2D Selected;
        public Texture2D Unselected;
    }

    [Serializable]
    public struct EditObjectUI
    {
        public ObjectType Object;
        public Texture2D Selected;
        public Texture2D Unselected;
    }
    private void Awake()
    {
        GameEventBus.Subscribe<OnOpenEditingPanel>(OnOpenEditingPanel);
        GameEventBus.Subscribe<OnPortalHintChanged>(OnPortalHintChanged);
    }
    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnOpenEditingPanel>(OnOpenEditingPanel);
        GameEventBus.Unsubscribe<OnPortalHintChanged>(OnPortalHintChanged);
    }
    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        editorCamera = Camera.main;

        BindUI();
        RegisterEvents();

        Theme.Instance.ApplyTheme(root);

        root.schedule.Execute(PlayIntro);
        RefreshObjectIcons();
        RefreshToolHint();
    }
    private void OnDisable()
    {
        UnregisterEvents();

        IsMouseOverUI = false;
    }
    private void BindUI()
    {
        // Tools
        editorInfo = root.Q<Label>("EditorInfo");
        linkPortalsBtn = root.Q<Button>("LinkPortals");
        settingsLevelBtn = root.Q<Button>("LevelSettings");

        // Edit panel
        editPanel = root.Q<VisualElement>("EditPanel");
        if (editPanel != null)
        {
            editPanel.RegisterCallback<MouseEnterEvent>(_ => IsMouseOverUI = true);
            editPanel.RegisterCallback<MouseLeaveEvent>(_ => IsMouseOverUI = false);
        }
        // Colors
        foreach (var icon in colorIcons)
        {
            var button = root.Q<Button>(icon.Color.ToString());
            if (button != null)
                colorButtons.Add(icon.Color, button);
        }
        // Objects
        foreach (var obj in objectsIcons)
        {
            var button = root.Q<Button>(obj.Object.ToString());
            if (button != null)
                brushButtons.Add(obj.Object, button);
        }
        activeBtn = root.Q<Button>("Active");
    }
    private void RegisterEvents()
    {
        foreach (var pair in brushButtons)
        {
            ObjectType type = pair.Key;
            Button button = pair.Value;

            Action handler = () =>
            {
                selectedType = type;
                RefreshObjectIcons();
                _audio.PlaySelect();
                _editor.ObjectSelected(type);

                _linkModeActive = false;
                RefreshToolHint();
            };
            brushHandlers[type] = handler;
            button.clicked += handler;
        }
        foreach (var pair in colorButtons)
        {
            OnOffColor color = pair.Key;
            Button button = pair.Value;

            Action handler = () =>
            {
                editColor = color;
                _audio.PlaySelect();
                _editor.ObjectEdited(editPosition, selectedType, editColor, editActive);
                RefreshToolHint();
                HideEditPanel();
            };
            colorHandlers[color] = handler;
            button.clicked += handler;
        }
        if (activeBtn != null)
        {
            onActiveClicked = () =>
            {
                editActive = !editActive;
                _audio.PlaySelect();
                _editor.ObjectEdited(editPosition, selectedType, editColor, editActive);
                RefreshToolHint();
                HideEditPanel();
            };
            activeBtn.clicked += onActiveClicked;
        }
        if (linkPortalsBtn != null)
        {
            onLinkClicked = () =>
            {
                selectedType = ObjectType.Portal;
                RefreshObjectIcons();
                _audio.PlaySelect();
                _editor.EnabledLinkMode();
            };
            linkPortalsBtn.clicked += onLinkClicked;
        }
        if (settingsLevelBtn != null)
        {
            onSettingsClicked = () => { _audio.PlaySelect(); PlayOutro(_levelManager.LevelSettings); };
            settingsLevelBtn.clicked += onSettingsClicked;
        }
    }
    private void UnregisterEvents()
    {
        foreach (var pair in brushButtons)
        {
            if (brushHandlers.TryGetValue(pair.Key, out var handler))
                pair.Value.clicked -= handler;
        }
        brushButtons.Clear();
        brushHandlers.Clear();

        foreach (var pair in colorButtons)
        {
            if (colorHandlers.TryGetValue(pair.Key, out var handler))
                pair.Value.clicked -= handler;
        }
        colorButtons.Clear();
        colorHandlers.Clear();

        if (activeBtn != null && onActiveClicked != null)
            activeBtn.clicked -= onActiveClicked;

        if (linkPortalsBtn != null && onLinkClicked != null)
            linkPortalsBtn.clicked -= onLinkClicked;

        if (settingsLevelBtn != null && onSettingsClicked != null)
            settingsLevelBtn.clicked -= onSettingsClicked;
    }
    private void OnOpenEditingPanel(OnOpenEditingPanel e)
    {
        selectedType = e.ObjectType;
        editPosition = e.Position;
        editColor = e.Color;
        editActive = e.Active;

        if (e.LinkedPortalUpdated)
            SetHint("Les portails liées seront mis a jour.");

        RefreshEditPanel();
    }
    private void ShowEditPanel()
    {
        editPanel.style.display = DisplayStyle.Flex;
        editPanel.style.opacity = 0;
        editPanel.style.scale = new Scale(new Vector3(0.9f, 0.9f, 1));

        editPanel.schedule.Execute(() =>
        {
            editPanel.style.opacity = 1;
            editPanel.style.scale = new Scale(Vector3.one);
        }).StartingIn(0);
    }
    private void HideEditPanel()
    {
        editPanel.style.opacity = 0;
        editPanel.style.scale = new Scale(new Vector3(0.9f, 0.9f, 1));

        editPanel.schedule.Execute(() =>
        {
            editPanel.style.display = DisplayStyle.None;
        }).StartingIn(180);
    }
    private void RefreshEditPanel()
    {
        if (editPanel == null)
            return;

        RefreshEditIcons();
        ShowEditPanel();
        if (editPanel.resolvedStyle.width <= 0)
            editPanel.RegisterCallback<GeometryChangedEvent>(OnEditPanelGeometryChanged);
        else
            PositionEditPanel();
    }
    private void RefreshEditIcons()
    {
        foreach (var icon in colorIcons)
        {
            if (!colorButtons.TryGetValue(icon.Color, out Button button))
                continue;
            button.style.backgroundImage = new StyleBackground(icon.Color == editColor ? icon.Selected : icon.Unselected);
        }
        if (activeBtn != null)
            activeBtn.style.backgroundImage = new StyleBackground(editActive ? activeUnselected : activeSelected);
    }
    private void RefreshObjectIcons()
    {
        foreach (var obj in objectsIcons)
        {
            if (!brushButtons.TryGetValue(obj.Object, out Button button))
                continue;
            button.style.backgroundImage = new StyleBackground(obj.Object == selectedType ? obj.Selected : obj.Unselected);
        }
        if (linkPortalsBtn != null)
            linkPortalsBtn.style.backgroundImage = new StyleBackground(linkIcon);
        if (settingsLevelBtn != null)
            settingsLevelBtn.style.backgroundImage = new StyleBackground(settingsIcon);
    }
    private void OnEditPanelGeometryChanged(GeometryChangedEvent evt)
    {
        editPanel.UnregisterCallback<GeometryChangedEvent>(OnEditPanelGeometryChanged);
        PositionEditPanel();
    }
    private void PositionEditPanel()
    {
        Camera cam = Camera.main;

        float width = editPanel.resolvedStyle.width;
        float height = editPanel.resolvedStyle.height;

        const float margin = 10f;
        const float offset = 20f;

        Vector2 screenTop = cam.WorldToScreenPoint(new Vector3(editPosition.X, editPosition.Y + 0.5f));
        Vector2 screenRight = cam.WorldToScreenPoint(new Vector3(editPosition.X + 0.5f, editPosition.Y));
        Vector2 screenLeft = cam.WorldToScreenPoint(new Vector3(editPosition.X - 0.5f, editPosition.Y));
        Vector2 screenBottom = cam.WorldToScreenPoint(new Vector3(editPosition.X, editPosition.Y - 0.5f));

        float left;
        float top;

        // Au-dessus
        left = screenTop.x - width * 0.5f;
        top = root.layout.height - screenTop.y - height - offset;

        if (top >= margin)
        {
            editPanel.style.left = Mathf.Clamp(left, margin, root.layout.width - width - margin);
            editPanel.style.top = top;
            return;
        }

        // Droite
        left = screenRight.x + offset;
        top = root.layout.height - screenRight.y - height * 0.5f;

        if (left + width <= root.layout.width - margin)
        {
            editPanel.style.left = left;
            editPanel.style.top = Mathf.Clamp(top, margin, root.layout.height - height - margin);
            return;
        }

        // Gauche
        left = screenLeft.x - width - offset;
        top = root.layout.height - screenLeft.y - height * 0.5f;

        if (left >= margin)
        {
            editPanel.style.left = left;
            editPanel.style.top = Mathf.Clamp(top, margin, root.layout.height - height - margin);
            return;
        }

        // Dessous
        left = screenBottom.x - width * 0.5f;
        top = root.layout.height - screenBottom.y + offset;

        editPanel.style.left = Mathf.Clamp(left, margin, root.layout.width - width - margin);
        editPanel.style.top = Mathf.Clamp(top, margin, root.layout.height - height - margin);
    }
    private void OnPortalHintChanged(OnPortalHintChanged e)
    {
        StartCoroutine(PortalHintChanged(e.State));
    }
    private IEnumerator PortalHintChanged(PortalHint portalHint)
    {
        switch (portalHint)
        {
            case PortalHint.None:
                _linkModeActive = false;
                SetHint("Portails liés avec succès.");
                yield return _waitForSeconds2;
                RefreshToolHint();
                break;

            case PortalHint.SelectFirstPortal:
                _linkModeActive = true;
                SetHint("Sélectionnez le premier portail.");
                break;

            case PortalHint.SelectSecondPortal:
                _linkModeActive = true;
                SetHint("Sélectionnez le second portail.");
                break;

            case PortalHint.Unlinked:
                _linkModeActive = false;
                SetHint("Les portails ont été déliées avec succes.");
                yield return _waitForSeconds2;
                RefreshToolHint();
                break;

            case PortalHint.Error:
                _linkModeActive = false;
                SetHint("Impossible de lier ces portails. Ils doivent avoir la même couleur et le même état.");
                yield return _waitForSeconds2;
                RefreshToolHint();
                break;

            case PortalHint.ErrorStateMismatch:
                _linkModeActive = false;
                SetHint("Impossible de lier ces portails. Ils doivent avoir le même état.");
                yield return _waitForSeconds2;
                RefreshToolHint();
                break;

            case PortalHint.ErrorColorMismatch:
                _linkModeActive = false;
                SetHint("Impossible de lier ces portails. Ils doivent avoir la même couleur.");
                yield return _waitForSeconds2;
                RefreshToolHint();
                break;
        }
    }

    /// <summary>Affiche/masque le label PortalInfo avec un message générique.</summary>
    private void SetHint(string text)
    {
        if (editorInfo == null)
            return;

        if (string.IsNullOrEmpty(text))
        {
            HideHint();
            return;
        }

        bool alreadyVisible = editorInfo.style.display == DisplayStyle.Flex;
        editorInfo.text = text;

        if (!alreadyVisible)
            ShowHint();
    }

    private void ShowHint()
    {
        editorInfo.style.display = DisplayStyle.Flex;

        // État de départ (invisible, légèrement au-dessus, réduit)
        editorInfo.style.opacity = 0;
        editorInfo.style.scale = new Scale(new Vector3(0.9f, 0.9f, 1));
        editorInfo.style.translate = new Translate(0, -20);

        editorInfo.schedule.Execute(() =>
        {
            // État final : la transition USS anime jusqu'ici
            editorInfo.style.opacity = 1;
            editorInfo.style.scale = new Scale(Vector3.one);
            editorInfo.style.translate = new Translate(0, 0);
        }).StartingIn(0);
    }

    private void HideHint()
    {
        if (editorInfo.style.display != DisplayStyle.Flex)
            return;

        editorInfo.style.opacity = 0;
        editorInfo.style.scale = new Scale(new Vector3(0.9f, 0.9f, 1));
        editorInfo.style.translate = new Translate(0, -20);

        editorInfo.schedule.Execute(() =>
        {
            editorInfo.style.display = DisplayStyle.None;
        }).StartingIn(200);
    }

    /// <summary>Réaffiche l'astuce de l'outil courant, sauf si le mode liaison de portails est actif.</summary>
    private void RefreshToolHint()
    {
        if (_linkModeActive)
            return;

        SetHint(ToolHints.TryGetValue(selectedType, out var hint) ? hint : null);
    }
    public void PlayIntro()
    {
        var panel = root.Q<VisualElement>(className: "editor-panel");
        panel.FadeTranslateIn(new Translate(80, Length.Percent(-50)), new Translate(0, Length.Percent(-50)), 100);
    }
    public void PlayOutro(Action onComplete)
    {
        var panel = root.Q<VisualElement>(className: "editor-panel");
        if (panel == null)
        {
            onComplete?.Invoke();
            return;
        }
        panel.FadeTranslateOut(new Translate(80, Length.Percent(-50)));
        root.ScheduleAfter(350, onComplete);
    }
}