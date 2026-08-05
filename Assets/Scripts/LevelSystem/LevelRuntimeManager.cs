using System;
using UnityEngine;
public class LevelRuntimeManager : MonoBehaviour
{
    [SerializeField] private LevelRuntime _game;
    [SerializeField] private LevelRuntimeEditor _editor;

    private GameMode _currentMode = GameMode.None;
    private LevelRuntimeData _currentLevel;

    private void Awake()
    {
        GameEventBus.Subscribe<OnLevelCompleted>(OnLevelCompleted);
    }
    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnLevelCompleted>(OnLevelCompleted);
    }
    public void SetupLevel(LevelRuntimeData level)
    {
        ResetMode();
        _currentLevel = level;
    }
    public void ResetLevel()
    {
        ResetMode();
        _currentLevel = null;
    }
    public void LaunchLevel(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.Game:
                GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.LevelGame, _currentLevel));
                _game.SetupGame(_currentLevel);
                break;
            case GameMode.Editor:
                GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.LevelEditor, _currentLevel));
                _editor.SetupEditor(_currentLevel);
                break;
            default:
                Debug.LogWarning($"[LevelRuntimeManager] Unhandled GameMode: {mode}");
                break;
        }
        _currentMode = mode;
    }
    public void LevelSettings()
    {
        GameEventBus.Publish(new OnTryOpenScreen(ScreenPanel.LevelSettings, _currentLevel));
    }
    public void SaveLevel()
    {
        if (_currentMode == GameMode.Editor)
            _currentLevel.complete = false;
        LevelRepository.Save(_currentLevel);
    }
    public void DeleteLevel()
    {
        if (_currentLevel.officialLevel)
            return;
        LevelRepository.Delete(_currentLevel);
        BackScreen();
    }
    private void OnLevelCompleted(OnLevelCompleted e)
    {
        if (_currentMode != GameMode.Game)
            return;
        _currentLevel.complete = true;
        LevelRepository.Save(_currentLevel);
        BackScreen();
    }
    private void ResetMode()
    {
        _game.ResetGame();
        _editor.ResetEditor();
    }
    private void BackScreen() => GameEventBus.Publish(new OnTryOpenScreen(_currentLevel.officialLevel ? ScreenPanel.Campaign : ScreenPanel.MyLevels));
}