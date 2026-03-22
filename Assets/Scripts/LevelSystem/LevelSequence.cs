using UnityEngine;

public sealed class LevelSequence : MonoBehaviour
{
    [Header("Level Progression")]
    [SerializeField] private LevelData[] _levels = System.Array.Empty<LevelData>();
    [SerializeField] private bool _loadFirstLevelOnStart = true;

    public static LevelSequence Instance { get; private set; }

    private int _currentIndex = -1;

    public int CurrentLevelIndex => _currentIndex;
    public int TotalLevels => _levels.Length;
    public bool HasNextLevel => _currentIndex + 1 < _levels.Length;
    public bool HasPreviousLevel => _currentIndex > 0;

    public LevelData CurrentLevel => _currentIndex >= 0 && _currentIndex < _levels.Length ? _levels[_currentIndex] : null;
    public float ProgressPercentage => _levels.Length == 0 ? 0f : (float)_currentIndex / _levels.Length * 100f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        if (_loadFirstLevelOnStart && _levels.Length > 0)
            LoadLevel(0);
    }
    public void LoadLevel(int index)
    {
        if (index < 0 || index >= _levels.Length)
        {
            Debug.LogError($"[LevelSequence] Invalid level index {index}.");
            return;
        }

        var levelData = _levels[index];
        if (levelData == null)
        {
            Debug.LogError($"[LevelSequence] Level at index {index} is null.");
            return;
        }

        _currentIndex = index;

        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadLevel(levelData);
        else
            Debug.LogError("[LevelSequence] LevelManager.Instance is null.");
    }
    public void LoadNextLevel()
    {
        int next = _currentIndex + 1;

        if (next < _levels.Length)
            LoadLevel(next);
        else
            OnAllLevelsComplete();
    }
    public void RestartCurrentLevel()
    {
        if (_currentIndex >= 0 && _currentIndex < _levels.Length)
            LoadLevel(_currentIndex);
    }
    public void LoadPreviousLevel()
    {
        if (HasPreviousLevel)
            LoadLevel(_currentIndex - 1);
        else
            Debug.Log("[LevelSequence] Already at the first level.");
    }
    public void LoadLevelByNumber(int levelNumber)
    {
        for (int i = 0; i < _levels.Length; i++)
        {
            if (_levels[i] != null && _levels[i].levelNumber == levelNumber)
            {
                LoadLevel(i);
                return;
            }
        }

        Debug.LogWarning($"[LevelSequence] No level with levelNumber {levelNumber} found.");
    }
    private void OnAllLevelsComplete()
    {
        Debug.Log("[LevelSequence] All levels completed!");
        GameEventBus.Publish(new OnAllLevelsCompleted());
    }
}