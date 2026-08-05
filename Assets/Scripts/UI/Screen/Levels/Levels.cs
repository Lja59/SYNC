using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class Levels : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenAudioManager _audio;
    [SerializeField] private VisualTreeAsset levelCardAsset;

    private Button backBtn;
    private Button newLevelBtn;
    private Label title;

    private VisualElement levelsContent;
    private VisualElement levelsBody;
    private ScrollView scroll;
    private VisualElement root;
    private Label emptyMessage;

    private ScreenPanel screen;
    private bool isClosing;

    // Drag-to-scroll state
    private const float DragThreshold = 5f;
    private const float VelocitySmoothing = 0.3f;
    private const float MomentumFriction = 4f;
    private const float MomentumMinSpeed = 20f;

    private bool isPointerDown;
    private bool isDragging;
    private bool isMomentumScrolling;
    private int dragPointerId;
    private Vector2 dragStartMousePos;
    private Vector2 dragStartScrollOffset;
    private Vector2 lastMousePos;
    private Vector2 dragVelocity;
    private LevelRuntimeData pressedLevel;
    private VisualElement pressedCardElement;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        backBtn = root.Q<Button>("Back");
        newLevelBtn = root.Q<Button>("NewLevel");
        title = root.Q<Label>("Title");

        levelsContent = root.Q<VisualElement>("LevelsContent");
        levelsBody = root.Q<VisualElement>(className: "levels-body");
        scroll = root.Q<ScrollView>("LevelsScroll");
        emptyMessage = root.Q<Label>("EmptyMessage");

        isClosing = false;

        backBtn.clicked += OnBack;
        newLevelBtn.clicked += OnNewLevel;

        // Registered with TrickleDown so we see the pointer events during the
        // capture phase, before a card's Button/Clickable manipulator gets a
        // chance to capture the pointer itself and swallow the drag.
        scroll.RegisterCallback<PointerDownEvent>(OnScrollPointerDown, TrickleDown.TrickleDown);
        scroll.RegisterCallback<PointerMoveEvent>(OnScrollPointerMove, TrickleDown.TrickleDown);
        scroll.RegisterCallback<PointerUpEvent>(OnScrollPointerUp, TrickleDown.TrickleDown);
        scroll.RegisterCallback<PointerCaptureOutEvent>(OnScrollPointerCaptureOut);

        Theme.Instance.ApplyTheme(root);

        root.schedule.Execute(PlayIntro);
    }

    private void OnDisable()
    {
        backBtn.clicked -= OnBack;
        newLevelBtn.clicked -= OnNewLevel;

        scroll.UnregisterCallback<PointerDownEvent>(OnScrollPointerDown, TrickleDown.TrickleDown);
        scroll.UnregisterCallback<PointerMoveEvent>(OnScrollPointerMove, TrickleDown.TrickleDown);
        scroll.UnregisterCallback<PointerUpEvent>(OnScrollPointerUp, TrickleDown.TrickleDown);
        scroll.UnregisterCallback<PointerCaptureOutEvent>(OnScrollPointerCaptureOut);
    }

    private void Update()
    {
        if (!isMomentumScrolling) return;

        float dt = Time.unscaledDeltaTime;

        scroll.scrollOffset = ClampToBounds(scroll.scrollOffset - dragVelocity * dt);
        dragVelocity = Vector2.MoveTowards(dragVelocity, Vector2.zero, MomentumFriction * dragVelocity.magnitude * dt + 40f * dt);

        bool hitBounds = scroll.scrollOffset.x <= scroll.horizontalScroller.lowValue || scroll.scrollOffset.x >= scroll.horizontalScroller.highValue;
        if (dragVelocity.magnitude < MomentumMinSpeed || hitBounds)
        {
            isMomentumScrolling = false;
            dragVelocity = Vector2.zero;
        }
    }

    private Vector2 ClampToBounds(Vector2 offset)
    {
        return new Vector2(Mathf.Clamp(offset.x, scroll.horizontalScroller.lowValue, scroll.horizontalScroller.highValue), offset.y);
    }

    private void OnScrollPointerDown(PointerDownEvent evt)
    {
        isMomentumScrolling = false;
        dragVelocity = Vector2.zero;

        isPointerDown = true;
        isDragging = false;
        dragPointerId = evt.pointerId;
        dragStartMousePos = evt.position;
        dragStartScrollOffset = scroll.scrollOffset;
        lastMousePos = evt.position;

        FindPressedCard(evt.target as VisualElement, out pressedLevel, out pressedCardElement);
        pressedCardElement?.AddToClassList("level-card--pressed");

        // Capture the pointer on the scroll view right away and stop this
        // event here, in the TrickleDown (capture) phase, BEFORE it reaches
        // the card's Button. Pointer capture in UI Toolkit bypasses normal
        // propagation entirely: whoever captures first gets ALL subsequent
        // Move/Up events directly, with no bubbling to ancestors. If we let
        // the Button capture first (its default behavior on PointerDown),
        // the ScrollView would never see another pointer event for the rest
        // of the gesture - which is exactly why dragging from on top of a
        // card previously did nothing.
        scroll.CapturePointer(dragPointerId);
        evt.StopPropagation();
    }

    private void OnScrollPointerMove(PointerMoveEvent evt)
    {
        if (!isPointerDown || evt.pointerId != dragPointerId) return;

        Vector2 mousePos = evt.position;
        Vector2 delta = mousePos - dragStartMousePos;

        if (!isDragging && delta.sqrMagnitude >= DragThreshold * DragThreshold)
        {
            isDragging = true;
            pressedCardElement?.RemoveFromClassList("level-card--pressed");
        }

        // Track instantaneous velocity, smoothed so momentum doesn't inherit
        // a single jittery frame.
        float dt = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        Vector2 instantVelocity = (mousePos - lastMousePos) / dt;
        dragVelocity = Vector2.Lerp(dragVelocity, instantVelocity, VelocitySmoothing);
        lastMousePos = mousePos;

        if (isDragging)
            scroll.scrollOffset = ClampToBounds(new Vector2(dragStartScrollOffset.x - delta.x, dragStartScrollOffset.y));
    }

    private void OnScrollPointerUp(PointerUpEvent evt)
    {
        if (evt.pointerId != dragPointerId) return;

        scroll.ReleasePointer(dragPointerId);

        pressedCardElement?.RemoveFromClassList("level-card--pressed");
        if (isDragging)
            isMomentumScrolling = dragVelocity.magnitude >= MomentumMinSpeed;
        else if (pressedLevel != null)
            OpenLevel(pressedLevel);

        isPointerDown = false;
        isDragging = false;
        pressedLevel = null;
        pressedCardElement = null;
    }

    private void OnScrollPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        pressedCardElement?.RemoveFromClassList("level-card--pressed");

        isPointerDown = false;
        isDragging = false;
        pressedLevel = null;
        pressedCardElement = null;
    }

    // Walks up from the element that was actually hit by the pointer to
    // find the card Button that owns it (identified by the LevelRuntimeData
    // stashed in its userData when the card was created).
    private void FindPressedCard(VisualElement element, out LevelRuntimeData level, out VisualElement cardElement)
    {
        level = null;
        cardElement = null;

        while (element != null && element != scroll)
        {
            if (element.userData is LevelRuntimeData data)
            {
                level = data;
                cardElement = element;
                return;
            }

            element = element.parent;
        }
    }

    public void Setup(ScreenPanel screen)
    {
        this.screen = screen;
        title.text = Space(screen.ToString());
        newLevelBtn.style.display = screen == ScreenPanel.MyLevels ? DisplayStyle.Flex : DisplayStyle.None;
        RefreshList();
    }

    private void RefreshList()
    {
        levelsContent.Clear();
        LevelRepository.LoadAll();
        var levels = LevelRepository.LoadedLevels.Where(level => level.officialLevel == (screen == ScreenPanel.Campaign)).OrderBy(level => level.levelName).ToList();
        foreach (var level in levels)
            CreateEntry(level);

        bool hasLevels = levels.Count > 0;
        scroll.style.display = hasLevels ? DisplayStyle.Flex : DisplayStyle.None;
        emptyMessage.style.display = hasLevels ? DisplayStyle.None : DisplayStyle.Flex;

        isMomentumScrolling = false;
        isDragging = false;
        isPointerDown = false;
        dragVelocity = Vector2.zero;
        pressedLevel = null;
        pressedCardElement = null;

        scroll.scrollOffset = Vector2.zero;
    }


    private void CreateEntry(LevelRuntimeData level)
    {
        VisualElement card = levelCardAsset.Instantiate();

        Button cardRoot = card.Q<Button>("Root");
        Label levelName = card.Q<Label>("LevelName");
        Label complete = card.Q<Label>("Complete");

        levelName.text = level.levelName;

        if (level.thumbnail != null)
            cardRoot.style.backgroundImage = new StyleBackground(level.thumbnail);
        complete.style.display = level.complete ? DisplayStyle.Flex : DisplayStyle.None;

        // Stashed so OnScrollPointerDown can identify which card was hit,
        // since mouse clicks no longer reach the Button directly (see
        // OnScrollPointerDown). Keyboard/gamepad "submit" still goes
        // through clicked below, bypassing pointer events entirely.
        cardRoot.userData = level;
        cardRoot.clicked += () => OpenLevel(level);
        Theme.Instance.ApplyTheme(card);
        levelsContent.Add(card);
    }

    private void OpenLevel(LevelRuntimeData level)
    {
        _audio.PlayNext();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.LevelSettings, level)); });
    }
    private void OnBack()
    {
        if (isClosing) 
            return;
        isClosing = true;
        _audio.PlayBack();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.MainMenu)); });
    }
    private void OnNewLevel()
    {
        if (isClosing) 
            return;
        isClosing = true;
        _audio.PlayNext();
        PlayOutro(() => { GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.LevelSettings, new())); });
    }
    public void PlayIntro()
    {
        _audio.PlayIntro();
        title.FadeTranslateIn(new Translate(0, -50), 100);
        levelsBody.FadeTranslateIn(new Translate(0, 50), 250);
    }
    public void PlayOutro(Action onComplete)
    {
        _audio.PlayOutro();
        title.FadeTranslateOut(new Translate(0, -50));
        levelsBody.FadeTranslateOut(new Translate(0, 50));

        root.ScheduleAfter(350, onComplete);
    }
    private string Space(string text)
    {
        return Regex.Replace(text, @"(?<!^)([A-Z])", " $1");
    }
}