using UnityEngine;
public sealed class ScreenManager : MonoBehaviour
{
    [SerializeField] private Levels _level;
    [SerializeField] private LevelSettings _settings;

    [Header("Camera")]
    [SerializeField] private GameObject _gameCamera;
    [SerializeField] private GameObject _editorCamera;
    [SerializeField] private GameObject _menuCamera;

    [Header("Screens")]
    [SerializeField] private GameObject _mainMenuScreen;
    [SerializeField] private GameObject _settingsScreen;
    [SerializeField] private GameObject _levelScreen;
    [SerializeField] private GameObject _levelSettingsScreen;
    [SerializeField] private GameObject _editorLevelScreen;
    [SerializeField] private GameObject _playLevelScreen;

    private ScreenPanel _currentScreen = ScreenPanel.None;
    private ScreenPanel _lastSpecificScreen;
    private void Awake()
    {
        GameEventBus.Subscribe<OnTryOpenScreen>(OnTryOpenScreen);
    }
    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnTryOpenScreen>(OnTryOpenScreen);
    }
    private void Start() => GoTo(ScreenPanel.MainMenu);
    private void GoTo(ScreenPanel screen)
    {
        if (_currentScreen == screen)
            return;

        _currentScreen = screen;
        _mainMenuScreen.SetActive(screen == ScreenPanel.MainMenu);
        _settingsScreen.SetActive(screen == ScreenPanel.Settings);
        _levelScreen.SetActive(screen == ScreenPanel.Campaign || screen == ScreenPanel.MyLevels);
        _levelSettingsScreen.SetActive(screen == ScreenPanel.LevelSettings);
        _editorLevelScreen.SetActive(screen == ScreenPanel.LevelEditor);
        _playLevelScreen.SetActive(screen == ScreenPanel.LevelGame);

        _gameCamera.SetActive(screen == ScreenPanel.LevelGame);
        _editorCamera.SetActive(screen == ScreenPanel.LevelEditor);
        _menuCamera.SetActive(screen != ScreenPanel.LevelGame && screen != ScreenPanel.LevelEditor);
    }
    private void OnTryOpenScreen(OnTryOpenScreen e)
    {
        switch (e.Screen)
        {
            case ScreenPanel.MainMenu:
                GoTo(ScreenPanel.MainMenu);
                break;
            case ScreenPanel.Settings:
                GoTo(ScreenPanel.Settings);
                break;
            case ScreenPanel.Campaign:
                _lastSpecificScreen = ScreenPanel.Campaign;
                GoTo(ScreenPanel.Campaign);
                _level.Setup(_currentScreen);
                break;
            case ScreenPanel.MyLevels:
                _lastSpecificScreen = ScreenPanel.MyLevels;
                GoTo(ScreenPanel.MyLevels);
                _level.Setup(_currentScreen);
                break;
            case ScreenPanel.LevelSettings:
                GoTo(ScreenPanel.LevelSettings);
                _settings.Setup(e.Level, _lastSpecificScreen);
                break;
            case ScreenPanel.LevelEditor:
                GoTo(ScreenPanel.LevelEditor);
                break;
            case ScreenPanel.LevelGame:
                GoTo(ScreenPanel.LevelGame);
                break;
        }
    }
}