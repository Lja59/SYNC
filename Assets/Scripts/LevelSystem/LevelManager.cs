using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Responsible for loading and unloading level data into the scene.
/// It is the single authority on the current level state.
/// </summary>
public sealed class LevelManager : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────

    [Header("Scene Containers")]
    [SerializeField] private Transform _blocksContainer;
    [SerializeField] private Transform _switchesContainer;
    [SerializeField] private Transform _portalsContainer;

    [Header("Prefabs")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _goalPrefab;
    [SerializeField] private GameObject _blockPrefab;
    [SerializeField] private GameObject _switchPrefab;
    [SerializeField] private GameObject _portalPrefab;

    [Header("Tilemap")]
    [SerializeField] private Tilemap _groundTilemap;
    [SerializeField] private TileBase _groundTile;

    [Header("Settings")]
    [Tooltip("Disable player input while a level is loading.")]
    [SerializeField] private bool _disablePlayerDuringLoad = true;
    [Tooltip("Seconds to wait between unloading the old level and loading the new one.")]
    [SerializeField, Range(0f, 1f)] private float _loadDelay = 0.1f;

    // ── Singleton ─────────────────────────────────────────────────────────────

    public static LevelManager Instance { get; private set; }

    // ── Runtime state ─────────────────────────────────────────────────────────

    private LevelData _currentLevel;
    private GameObject _currentPlayer;
    private GameObject _currentGoal;
    private readonly List<GameObject> _spawnedObjects = new();
    private readonly Dictionary<Vector2Int, OnOffPortal> _spawnedPortals = new();
    private bool _isLoading;

    // ── Public API ────────────────────────────────────────────────────────────

    public LevelData CurrentLevel => _currentLevel;
    public GameObject CurrentPlayer => _currentPlayer;
    public bool IsLoading => _isLoading;

    // Exposed for editor tooling only (SceneExtractor / LevelEditor).
    public GameObject PlayerPrefab => _playerPrefab;
    public GameObject GoalPrefab => _goalPrefab;
    public GameObject BlockPrefab => _blockPrefab;
    public GameObject SwitchPrefab => _switchPrefab;
    public GameObject PortalPrefab => _portalPrefab;
    public TileBase GroundTile => _groundTile;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // ── Level loading ─────────────────────────────────────────────────────────

    /// <summary>
    /// Starts loading <paramref name="levelData"/> asynchronously.
    /// The previous level is unloaded first.
    /// </summary>
    public void LoadLevel(LevelData levelData)
    {
        if (_isLoading)
        {
            Debug.LogWarning("[LevelManager] A level is already loading — ignoring request.");
            return;
        }

        if (levelData == null)
        {
            Debug.LogError("[LevelManager] Cannot load a null LevelData.");
            return;
        }

        if (!levelData.Validate(out string error))
        {
            Debug.LogError($"[LevelManager] Invalid level data: {error}");
            return;
        }

        StartCoroutine(LoadLevelCoroutine(levelData));
    }

    /// <summary>Reloads the currently active level from scratch.</summary>
    public void ReloadCurrentLevel()
    {
        if (_currentLevel != null)
            LoadLevel(_currentLevel);
    }

    /// <summary>
    /// Destroys all objects belonging to the current level and resets internal state.
    /// </summary>
    public void UnloadCurrentLevel()
    {
        if (_currentLevel != null)
            GameEventBus.Publish(new OnLevelUnloaded(_currentLevel));

        foreach (var obj in _spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        _spawnedObjects.Clear();
        _spawnedPortals.Clear();

        if (_currentPlayer != null)
        {
            Destroy(_currentPlayer);
            _currentPlayer = null;
        }

        if (_currentGoal != null)
        {
            Destroy(_currentGoal);
            _currentGoal = null;
        }

        _groundTilemap?.ClearAllTiles();
        _currentLevel = null;
    }

    // ── Private loading pipeline ──────────────────────────────────────────────

    private IEnumerator LoadLevelCoroutine(LevelData levelData)
    {
        _isLoading = true;

        if (_disablePlayerDuringLoad)
            GameEventBus.Publish(new OnDisabledPlayerMovement());

        GameEventBus.Publish(new OnLoadLevel(levelData));

        UnloadCurrentLevel();

        if (_loadDelay > 0f)
            yield return new WaitForSeconds(_loadDelay);

        _currentLevel = levelData;

        LoadTilemap(levelData.tilemapData);
        LoadBlocks(levelData.blocks);
        LoadSwitches(levelData.switches);
        LoadPortals(levelData.portals);
        SpawnGoal(levelData.goalPosition);
        SpawnPlayer(levelData.playerSpawnPosition);

        PublishInitialSwitchStates(levelData.switches);

        GameEventBus.Publish(new OnLevelLoaded(levelData));

        if (_disablePlayerDuringLoad)
            GameEventBus.Publish(new OnEnabledPlayerMovement());

        _isLoading = false;

        Debug.Log($"[LevelManager] Loaded '{levelData.levelName}' ({levelData.GetTotalObjectCount()} objects).");
    }

    private void LoadTilemap(TilemapData tilemapData)
    {
        if (_groundTilemap == null || tilemapData == null) return;

        if (_groundTile == null)
        {
            Debug.LogError("[LevelManager] Ground Tile is not assigned.");
            return;
        }

        _groundTilemap.ClearAllTiles();

        foreach (Vector2Int pos in tilemapData.TilePositions)
            _groundTilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), _groundTile);

        Debug.Log($"[LevelManager] Loaded {tilemapData.TileCount} tiles.");
    }

    private void LoadBlocks(List<BlockData> blocks)
    {
        if (_blockPrefab == null || blocks == null) return;

        foreach (var data in blocks)
        {
            var obj = Instantiate(_blockPrefab, ToWorld(data.position), Quaternion.identity, _blocksContainer);

            if (obj.TryGetComponent<OnOffBlock>(out var block))
                block.Initialize(data);

            _spawnedObjects.Add(obj);
        }
    }

    private void LoadSwitches(List<SwitchData> switches)
    {
        if (_switchPrefab == null || switches == null) return;

        foreach (var data in switches)
        {
            var obj = Instantiate(_switchPrefab, ToWorld(data.position), Quaternion.identity, _switchesContainer);

            if (obj.TryGetComponent<OnOffSwitch>(out var sw))
                sw.Initialize(data);

            _spawnedObjects.Add(obj);
        }
    }

    private void LoadPortals(List<PortalData> portals)
    {
        if (_portalPrefab == null || portals == null) return;

        // First pass: spawn all portals.
        foreach (var data in portals)
        {
            var obj = Instantiate(_portalPrefab, ToWorld(data.position), Quaternion.identity, _portalsContainer);

            if (obj.TryGetComponent<OnOffPortal>(out var portal))
            {
                portal.Initialize(data);
                _spawnedPortals[data.position] = portal;
            }

            _spawnedObjects.Add(obj);
        }

        // Second pass: link paired portals.
        foreach (var data in portals)
        {
            if (_spawnedPortals.TryGetValue(data.position, out var portal) &&
                _spawnedPortals.TryGetValue(data.linkedPosition, out var linked))
            {
                portal.SetLinkedPortal(linked);
            }
        }
    }

    private void SpawnPlayer(Vector2 spawnPosition)
    {
        if (_playerPrefab == null)
        {
            Debug.LogError("[LevelManager] Player Prefab is not assigned.");
            return;
        }

        _currentPlayer = Instantiate(_playerPrefab, new Vector3(spawnPosition.x, spawnPosition.y, 0f), Quaternion.identity);
    }

    private void SpawnGoal(Vector2 goalPosition)
    {
        if (_goalPrefab == null)
        {
            Debug.LogWarning("[LevelManager] Goal Prefab is not assigned.");
            return;
        }

        _currentGoal = Instantiate(_goalPrefab, new Vector3(goalPosition.x, goalPosition.y, 0f), Quaternion.identity);
        _spawnedObjects.Add(_currentGoal);
    }

    /// <summary>
    /// Publishes the initial OnOff state for every unique colour found in the switch list.
    /// This ensures blocks and portals reach their correct visual state on spawn.
    /// </summary>
    private void PublishInitialSwitchStates(List<SwitchData> switches)
    {
        // Use the last-encountered state per colour (matches level designer intent).
        var states = new Dictionary<OnOffColor, bool>();
        foreach (var sw in switches)
            states[sw.color] = sw.startActive;

        foreach (var kvp in states)
            GameEventBus.Publish(new OnOffStateChanged(kvp.Key, kvp.Value));
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Vector3 ToWorld(Vector2Int gridPos) =>
        new(gridPos.x, gridPos.y, 0f);
}