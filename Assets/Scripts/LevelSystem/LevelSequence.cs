using UnityEngine;

/// <summary>
/// Owns and drives level progression: first level, next level, restart, etc.
/// Works in concert with <see cref="LevelManager"/> which handles the actual loading.
/// </summary>
public sealed class LevelSequence : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────

    [Header("Level Progression")]
    [SerializeField] private LevelData[] _levels = System.Array.Empty<LevelData>();
    [SerializeField] private bool _loadFirstLevelOnStart = true;

    // ── Singleton ─────────────────────────────────────────────────────────────

    public static LevelSequence Instance { get; private set; }

    // ── Runtime state ─────────────────────────────────────────────────────────

    private int _currentIndex = -1;

    // ── Public API ────────────────────────────────────────────────────────────

    public int CurrentLevelIndex => _currentIndex;
    public int TotalLevels => _levels.Length;
    public bool HasNextLevel => _currentIndex + 1 < _levels.Length;
    public bool HasPreviousLevel => _currentIndex > 0;

    public LevelData CurrentLevel =>
        _currentIndex >= 0 && _currentIndex < _levels.Length
            ? _levels[_currentIndex]
            : null;

    /// <summary>Completion percentage in the range [0, 100].</summary>
    public float ProgressPercentage =>
        _levels.Length == 0 ? 0f : (float)_currentIndex / _levels.Length * 100f;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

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

    // ── Level navigation ──────────────────────────────────────────────────────

    /// <summary>Loads the level at the given <paramref name="index"/> in the sequence array.</summary>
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

    /// <summary>Loads the next level, or calls <see cref="OnAllLevelsComplete"/> if there is none.</summary>
    public void LoadNextLevel()
    {
        int next = _currentIndex + 1;

        if (next < _levels.Length)
            LoadLevel(next);
        else
            OnAllLevelsComplete();
    }

    /// <summary>Reloads the currently active level.</summary>
    public void RestartCurrentLevel()
    {
        if (_currentIndex >= 0 && _currentIndex < _levels.Length)
            LoadLevel(_currentIndex);
    }

    /// <summary>Loads the previous level in the sequence.</summary>
    public void LoadPreviousLevel()
    {
        if (HasPreviousLevel)
            LoadLevel(_currentIndex - 1);
        else
            Debug.Log("[LevelSequence] Already at the first level.");
    }

    /// <summary>Searches for the first level whose <c>levelNumber</c> matches <paramref name="levelNumber"/>.</summary>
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

    // ── Private ───────────────────────────────────────────────────────────────

    private void OnAllLevelsComplete()
    {
        Debug.Log("[LevelSequence] All levels completed!");
        GameEventBus.Publish(new OnAllLevelsCompleted());
    }
}