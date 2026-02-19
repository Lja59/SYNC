#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Editor window that bidirectionally synchronises a full scene layout with a
/// <see cref="LevelData"/> asset.
///
/// <list type="bullet">
///   <item><b>Extract</b> — reads the scene (Tilemap, Blocks, Switches, Portals, Player,
///   Goal) and writes everything into a LevelData asset.</item>
///   <item><b>Inject</b> — reads a LevelData asset and rebuilds the scene layout,
///   replacing all existing objects.</item>
/// </list>
///
/// Open via <b>Tools → Level Editor → Scene Extractor</b>.
/// </summary>
public sealed class SceneExtractor : EditorWindow
{
    // ── Window state ──────────────────────────────────────────────────────────

    private LevelData _targetLevelData;
    private TileBase _tileToUse;

    private Tilemap _tilemap;
    private Transform _blocksContainer;
    private Transform _switchesContainer;
    private Transform _portalsContainer;

    private GameObject _playerPrefab;
    private GameObject _goalPrefab;

    private enum Mode { Extract, Inject }
    private Mode _currentMode = Mode.Extract;

    private Vector2 _scrollPosition;

    // ── Menu item ─────────────────────────────────────────────────────────────

    [MenuItem("Tools/Level Editor/Scene Extractor")]
    public static void ShowWindow() => GetWindow<SceneExtractor>("Scene Extractor");

    // ── GUI entry point ───────────────────────────────────────────────────────

    private void OnGUI()
    {
        GUILayout.Label("Scene  ↔  LevelData", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        DrawModeToggle();
        EditorGUILayout.Space(10);

        if (_currentMode == Mode.Extract)
            DrawExtractMode();
        else
            DrawInjectMode();
    }

    private void DrawModeToggle()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Toggle(_currentMode == Mode.Extract, "Extract  (Scene → LevelData)", "Button"))
            _currentMode = Mode.Extract;

        if (GUILayout.Toggle(_currentMode == Mode.Inject, "Inject  (LevelData → Scene)", "Button"))
            _currentMode = Mode.Inject;

        EditorGUILayout.EndHorizontal();
    }

    // ── Extract mode ──────────────────────────────────────────────────────────

    private void DrawExtractMode()
    {
        EditorGUILayout.HelpBox(
            "Extract Mode — saves the full scene into a LevelData asset:\n" +
            "• Tilemap  • Blocks  • Switches  • Portals  • Spawn & Goal",
            MessageType.Info);

        EditorGUILayout.Space(8);

        DrawSceneReferenceFields();

        EditorGUILayout.Space(4);

        _targetLevelData = LevelDataField("Target LevelData", _targetLevelData);

        EditorGUILayout.Space(8);

        DrawExtractSceneStats();

        EditorGUILayout.Space(8);

        var prev = GUI.backgroundColor;
        GUI.backgroundColor = Color.green;

        using (new EditorGUI.DisabledScope(!CanExtract()))
        {
            if (GUILayout.Button("Extract Complete Scene → LevelData", GUILayout.Height(40)))
                ExtractCompleteScene();
        }

        GUI.backgroundColor = prev;

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Create New LevelData", GUILayout.Height(24)))
            CreateNewLevelData();

        if (GUILayout.Button("Auto-Find Scene Objects", GUILayout.Height(24)))
            AutoFindSceneObjects();
    }

    private void DrawSceneReferenceFields()
    {
        EditorGUILayout.LabelField("Scene References", EditorStyles.boldLabel);
        _tilemap = TilemapField("Tilemap", _tilemap);
        _blocksContainer = TransformField("Blocks Container", _blocksContainer);
        _switchesContainer = TransformField("Switches Container", _switchesContainer);
        _portalsContainer = TransformField("Portals Container", _portalsContainer);
    }

    private void DrawExtractSceneStats()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Scene Statistics", EditorStyles.boldLabel);

        if (_tilemap != null)
            EditorGUILayout.LabelField($"Tiles:    {CountTiles(_tilemap)}");
        if (_blocksContainer != null)
            EditorGUILayout.LabelField($"Blocks:   {_blocksContainer.GetComponentsInChildren<OnOffBlock>().Length}");
        if (_switchesContainer != null)
            EditorGUILayout.LabelField($"Switches: {_switchesContainer.GetComponentsInChildren<OnOffSwitch>().Length}");
        if (_portalsContainer != null)
            EditorGUILayout.LabelField($"Portals:  {_portalsContainer.GetComponentsInChildren<OnOffPortal>().Length}");

        EditorGUILayout.EndVertical();
    }

    private bool CanExtract() =>
        _targetLevelData != null &&
        (_tilemap != null || _blocksContainer != null || _switchesContainer != null || _portalsContainer != null);

    private void ExtractCompleteScene()
    {
        if (!EditorUtility.DisplayDialog(
            "Confirm Extraction",
            $"Overwrite all data in '{_targetLevelData.name}'?\nThis cannot be undone.",
            "Yes, extract", "Cancel"))
        {
            return;
        }

        _targetLevelData.tilemapData.Clear();
        _targetLevelData.blocks.Clear();
        _targetLevelData.switches.Clear();
        _targetLevelData.portals.Clear();

        int total = 0;

        if (_tilemap != null) total += ExtractTilemap();
        if (_blocksContainer != null) total += ExtractBlocks();
        if (_switchesContainer != null) total += ExtractSwitches();
        if (_portalsContainer != null) total += ExtractPortals();

        ExtractSpawnAndGoal();

        EditorUtility.SetDirty(_targetLevelData);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Extraction Complete ✅",
            $"{total} objects extracted.\n\n" +
            $"Tiles:    {_targetLevelData.tilemapData.TileCount}\n" +
            $"Blocks:   {_targetLevelData.blocks.Count}\n" +
            $"Switches: {_targetLevelData.switches.Count}\n" +
            $"Portals:  {_targetLevelData.portals.Count}",
            "OK");
    }

    private int ExtractTilemap()
    {
        int count = 0;
        foreach (Vector3Int pos in _tilemap.cellBounds.allPositionsWithin)
        {
            if (_tilemap.GetTile(pos) != null)
            {
                _targetLevelData.tilemapData.AddTile(new Vector2Int(pos.x, pos.y));
                count++;
            }
        }
        return count;
    }

    private int ExtractBlocks()
    {
        var blocks = _blocksContainer.GetComponentsInChildren<OnOffBlock>();
        foreach (var block in blocks)
        {
            var pos = block.transform.position;
            _targetLevelData.blocks.Add(new BlockData
            {
                position = RoundToInt2(pos),
                color = block.Color,
                activeWhenOn = block.ActiveWhenOn
            });
        }
        return blocks.Length;
    }

    private int ExtractSwitches()
    {
        var switches = _switchesContainer.GetComponentsInChildren<OnOffSwitch>();
        foreach (var sw in switches)
        {
            var pos = sw.transform.position;
            _targetLevelData.switches.Add(new SwitchData
            {
                position = RoundToInt2(pos),
                color = sw.Color,
                startActive = sw.StartActive
            });
        }
        return switches.Length;
    }

    private int ExtractPortals()
    {
        var portals = _portalsContainer.GetComponentsInChildren<OnOffPortal>();
        foreach (var portal in portals)
        {
            var pos = portal.transform.position;
            var linkedPos = portal.LinkedPortal != null
                ? RoundToInt2(portal.LinkedPortal.transform.position)
                : Vector2Int.zero;

            _targetLevelData.portals.Add(new PortalData
            {
                position = RoundToInt2(pos),
                linkedPosition = linkedPos,
                color = portal.Color,
                activeWhenOn = portal.ActiveWhenOn
            });
        }
        return portals.Length;
    }

    private void ExtractSpawnAndGoal()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            _targetLevelData.playerSpawnPosition = player.transform.position;
        else
            Debug.LogWarning("[SceneExtractor] No GameObject with tag 'Player' found.");

        var goal = FindAnyObjectByType<LevelGoal>();
        if (goal != null)
            _targetLevelData.goalPosition = goal.transform.position;
        else
            Debug.LogWarning("[SceneExtractor] No LevelGoal found in scene.");
    }

    // ── Inject mode ───────────────────────────────────────────────────────────

    private void DrawInjectMode()
    {
        EditorGUILayout.HelpBox(
            "Inject Mode — rebuilds the scene from a LevelData asset.\n\n" +
            "⚠ ALL existing tiles, blocks, switches, portals, player, and goal will be deleted.",
            MessageType.Warning);

        EditorGUILayout.Space(8);

        _targetLevelData = LevelDataField("Source LevelData", _targetLevelData);

        EditorGUILayout.Space(4);

        DrawInjectReferenceFields();

        EditorGUILayout.Space(8);

        if (_targetLevelData != null)
            DrawLevelDataStats();

        EditorGUILayout.Space(8);

        var prev = GUI.backgroundColor;
        GUI.backgroundColor = Color.yellow;

        using (new EditorGUI.DisabledScope(!CanInject()))
        {
            if (GUILayout.Button("Inject LevelData → Scene", GUILayout.Height(40)))
                InjectCompleteLevel();
        }

        GUI.backgroundColor = prev;

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Auto-Find Scene Objects", GUILayout.Height(24)))
            AutoFindSceneObjects();

        if (GUILayout.Button("Load Prefabs from LevelManager", GUILayout.Height(24)))
            LoadPrefabsFromLevelManager();

        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("Clear All Scene Objects", GUILayout.Height(24)))
            ClearAllSceneObjects();
        GUI.backgroundColor = Color.white;
    }

    private void DrawInjectReferenceFields()
    {
        EditorGUILayout.LabelField("Scene References", EditorStyles.boldLabel);
        _tilemap = TilemapField("Tilemap", _tilemap);
        _tileToUse = (TileBase)EditorGUILayout.ObjectField("Tile To Use", _tileToUse, typeof(TileBase), allowSceneObjects: false);

        EditorGUILayout.Space(4);

        EditorGUILayout.LabelField("Prefabs", EditorStyles.boldLabel);
        _playerPrefab = (GameObject)EditorGUILayout.ObjectField("Player Prefab", _playerPrefab, typeof(GameObject), allowSceneObjects: false);
        _goalPrefab = (GameObject)EditorGUILayout.ObjectField("Goal Prefab", _goalPrefab, typeof(GameObject), allowSceneObjects: false);

        var levelManager = FindAnyObjectByType<LevelManager>();
        EditorGUILayout.HelpBox(
            levelManager != null
                ? "Block / Switch / Portal prefabs will be sourced from the LevelManager in this scene."
                : "⚠ No LevelManager found — add one to the scene before injecting.",
            levelManager != null ? MessageType.Info : MessageType.Error);

        EditorGUILayout.Space(4);

        EditorGUILayout.LabelField("Containers", EditorStyles.boldLabel);
        _blocksContainer = TransformField("Blocks Container", _blocksContainer);
        _switchesContainer = TransformField("Switches Container", _switchesContainer);
        _portalsContainer = TransformField("Portals Container", _portalsContainer);
    }

    private void DrawLevelDataStats()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("LevelData Contents", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Level: {_targetLevelData.levelName}  (#{_targetLevelData.levelNumber})");
        EditorGUILayout.LabelField($"Tiles:    {_targetLevelData.tilemapData?.TileCount ?? 0}");
        EditorGUILayout.LabelField($"Blocks:   {_targetLevelData.blocks.Count}");
        EditorGUILayout.LabelField($"Switches: {_targetLevelData.switches.Count}");
        EditorGUILayout.LabelField($"Portals:  {_targetLevelData.portals.Count}");
        EditorGUILayout.EndVertical();
    }

    private bool CanInject() =>
        _targetLevelData != null &&
        _tilemap != null &&
        _tileToUse != null &&
        _playerPrefab != null &&
        _goalPrefab != null;

    private void InjectCompleteLevel()
    {
        if (!EditorUtility.DisplayDialog(
            "Confirm Injection",
            $"Replace the current scene contents with '{_targetLevelData.levelName}'?\n\n" +
            $"• {_targetLevelData.tilemapData?.TileCount ?? 0} tiles\n" +
            $"• {_targetLevelData.blocks.Count} blocks\n" +
            $"• {_targetLevelData.switches.Count} switches\n" +
            $"• {_targetLevelData.portals.Count} portals\n" +
            "• Player & Goal",
            "Yes, inject", "Cancel"))
        {
            return;
        }

        var levelManager = FindAnyObjectByType<LevelManager>();
        if (levelManager == null)
        {
            EditorUtility.DisplayDialog("Error", "LevelManager not found in the scene.", "OK");
            return;
        }

        ClearAllSceneObjects();

        int total = 0;

        if (_tilemap != null && _tileToUse != null)
            total += InjectTilemap();

        total += InjectBlocks(levelManager);
        total += InjectSwitches(levelManager);
        total += InjectPortals(levelManager);

        InjectPlayerAndGoal();

        MarkSceneDirty();

        EditorUtility.DisplayDialog(
            "Injection Complete ✅",
            $"{total} objects placed.\nYou can now edit the level in the Scene view.",
            "OK");
    }

    private int InjectTilemap()
    {
        _tilemap.ClearAllTiles();
        foreach (var pos in _targetLevelData.tilemapData.TilePositions)
            _tilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), _tileToUse);
        return _targetLevelData.tilemapData.TileCount;
    }

    private int InjectBlocks(LevelManager manager)
    {
        if (manager.BlockPrefab == null)
        {
            Debug.LogError("[SceneExtractor] LevelManager.BlockPrefab is not assigned.");
            return 0;
        }

        foreach (var data in _targetLevelData.blocks)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(manager.BlockPrefab);
            obj.transform.SetPositionAndRotation(new Vector3(data.position.x, data.position.y, 0f), Quaternion.identity);
            obj.transform.SetParent(_blocksContainer);

            if (obj.TryGetComponent<OnOffBlock>(out var block))
                block.Initialize(data);
        }

        return _targetLevelData.blocks.Count;
    }

    private int InjectSwitches(LevelManager manager)
    {
        if (manager.SwitchPrefab == null)
        {
            Debug.LogError("[SceneExtractor] LevelManager.SwitchPrefab is not assigned.");
            return 0;
        }

        foreach (var data in _targetLevelData.switches)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(manager.SwitchPrefab);
            obj.transform.SetPositionAndRotation(new Vector3(data.position.x, data.position.y, 0f), Quaternion.identity);
            obj.transform.SetParent(_switchesContainer);

            if (obj.TryGetComponent<OnOffSwitch>(out var sw))
                sw.Initialize(data);
        }

        return _targetLevelData.switches.Count;
    }

    private int InjectPortals(LevelManager manager)
    {
        if (manager.PortalPrefab == null)
        {
            Debug.LogError("[SceneExtractor] LevelManager.PortalPrefab is not assigned.");
            return 0;
        }

        var spawned = new Dictionary<Vector2Int, OnOffPortal>();

        // First pass: instantiate.
        foreach (var data in _targetLevelData.portals)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(manager.PortalPrefab);
            obj.transform.SetPositionAndRotation(new Vector3(data.position.x, data.position.y, 0f), Quaternion.identity);
            obj.transform.SetParent(_portalsContainer);

            if (obj.TryGetComponent<OnOffPortal>(out var portal))
            {
                portal.Initialize(data);
                spawned[data.position] = portal;
            }
        }

        // Second pass: link pairs.
        foreach (var data in _targetLevelData.portals)
        {
            if (spawned.TryGetValue(data.position, out var portal) &&
                spawned.TryGetValue(data.linkedPosition, out var linked))
            {
                portal.SetLinkedPortal(linked);
            }
        }

        return _targetLevelData.portals.Count;
    }

    private void InjectPlayerAndGoal()
    {
        if (_playerPrefab != null)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(_playerPrefab);
            var sp = _targetLevelData.playerSpawnPosition;
            obj.transform.position = new Vector3(sp.x, sp.y, 0f);
            obj.name = "Player";
        }
        else
        {
            Debug.LogError("[SceneExtractor] Player Prefab is not assigned.");
        }

        if (_goalPrefab != null)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(_goalPrefab);
            var gp = _targetLevelData.goalPosition;
            obj.transform.position = new Vector3(gp.x, gp.y, 0f);
            obj.name = "Goal";
        }
        else
        {
            Debug.LogError("[SceneExtractor] Goal Prefab is not assigned.");
        }
    }

    // ── Clear helpers ─────────────────────────────────────────────────────────

    private void ClearAllSceneObjects()
    {
        _tilemap?.ClearAllTiles();
        ClearContainer(_blocksContainer);
        ClearContainer(_switchesContainer);
        ClearContainer(_portalsContainer);

        foreach (var go in GameObject.FindGameObjectsWithTag("Player"))
            DestroyImmediate(go);

        foreach (var goal in FindObjectsByType<LevelGoal>(FindObjectsSortMode.None))
            DestroyImmediate(goal.gameObject);
    }

    private static void ClearContainer(Transform container)
    {
        if (container == null) return;

        while (container.childCount > 0)
            DestroyImmediate(container.GetChild(0).gameObject);
    }

    // ── Auto-find helpers ─────────────────────────────────────────────────────

    private void AutoFindSceneObjects()
    {
        if (_tilemap == null)
            _tilemap = FindAnyObjectByType<Tilemap>();

        _blocksContainer = FindOrCreateContainer("Blocks", _blocksContainer);
        _switchesContainer = FindOrCreateContainer("Switches", _switchesContainer);
        _portalsContainer = FindOrCreateContainer("Portals", _portalsContainer);

        Repaint();
    }

    private static Transform FindOrCreateContainer(string containerName, Transform existing)
    {
        if (existing != null) return existing;

        var go = GameObject.Find(containerName) ?? new GameObject(containerName);
        return go.transform;
    }

    private void LoadPrefabsFromLevelManager()
    {
        var manager = FindAnyObjectByType<LevelManager>();
        if (manager == null)
        {
            EditorUtility.DisplayDialog("Error", "LevelManager not found in the scene.", "OK");
            return;
        }

        _playerPrefab = manager.PlayerPrefab;
        _goalPrefab = manager.GoalPrefab;

        if (_tileToUse == null)
            _tileToUse = manager.GroundTile;

        Debug.Log($"[SceneExtractor] Loaded prefabs from LevelManager: " +
                  $"Player={_playerPrefab != null}, Goal={_goalPrefab != null}, Tile={_tileToUse != null}");

        Repaint();
    }

    // ── Utility ───────────────────────────────────────────────────────────────

    private void CreateNewLevelData()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/Levels");

        int maxNumber = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:LevelData"))
        {
            var lvl = AssetDatabase.LoadAssetAtPath<LevelData>(AssetDatabase.GUIDToAssetPath(guid));
            if (lvl != null && lvl.levelNumber > maxNumber)
                maxNumber = lvl.levelNumber;
        }

        var newLevel = CreateInstance<LevelData>();
        newLevel.levelNumber = maxNumber + 1;
        newLevel.levelName = $"Level {newLevel.levelNumber}";

        string path = $"Assets/Resources/Levels/Level_{newLevel.levelNumber:D2}.asset";
        AssetDatabase.CreateAsset(newLevel, path);
        AssetDatabase.SaveAssets();

        _targetLevelData = newLevel;
        Selection.activeObject = newLevel;

        Debug.Log($"[SceneExtractor] Created '{path}'.");
    }

    private static int CountTiles(Tilemap tilemap)
    {
        if (tilemap == null) return 0;

        int count = 0;
        foreach (Vector3Int pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.GetTile(pos) != null)
                count++;
        }
        return count;
    }

    private static Vector2Int RoundToInt2(Vector3 v) =>
        new(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path[..slash], path[(slash + 1)..]);
        }
    }

    private static void MarkSceneDirty()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
    }

    // ── ObjectField wrappers ──────────────────────────────────────────────────

    private static Tilemap TilemapField(string label, Tilemap value) =>
        (Tilemap)EditorGUILayout.ObjectField(label, value, typeof(Tilemap), allowSceneObjects: true);

    private static Transform TransformField(string label, Transform value) =>
        (Transform)EditorGUILayout.ObjectField(label, value, typeof(Transform), allowSceneObjects: true);

    private static LevelData LevelDataField(string label, LevelData value) =>
        (LevelData)EditorGUILayout.ObjectField(label, value, typeof(LevelData), allowSceneObjects: false);
}
#endif