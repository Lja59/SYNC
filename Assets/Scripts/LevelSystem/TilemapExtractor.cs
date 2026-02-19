#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Editor window for transferring tile positions between a scene <see cref="Tilemap"/>
/// and a <see cref="LevelData"/> asset.
/// Open via <b>Tools → Level Editor → Tilemap Extractor</b>.
/// </summary>
public sealed class TilemapExtractor : EditorWindow
{
    // ── Window state ──────────────────────────────────────────────────────────

    private Tilemap _targetTilemap;
    private LevelData _levelData;
    private TileBase _tileToUse;

    private enum Mode { Extract, Inject }
    private Mode _currentMode = Mode.Extract;

    // ── Menu item ─────────────────────────────────────────────────────────────

    [MenuItem("Tools/Level Editor/Tilemap Extractor")]
    public static void ShowWindow() => GetWindow<TilemapExtractor>("Tilemap Extractor");

    // ── GUI ───────────────────────────────────────────────────────────────────

    private void OnGUI()
    {
        GUILayout.Label("Tilemap  ↔  LevelData", EditorStyles.boldLabel);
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

        if (GUILayout.Toggle(_currentMode == Mode.Extract, "Extract  (Tilemap → LevelData)", "Button"))
            _currentMode = Mode.Extract;

        if (GUILayout.Toggle(_currentMode == Mode.Inject, "Inject  (LevelData → Tilemap)", "Button"))
            _currentMode = Mode.Inject;

        EditorGUILayout.EndHorizontal();
    }

    // ── Extract mode ──────────────────────────────────────────────────────────

    private void DrawExtractMode()
    {
        EditorGUILayout.HelpBox(
            "Extract Mode — Tilemap → LevelData\n\n" +
            "1. Paint your level in the Tile Palette.\n" +
            "2. Assign the source Tilemap.\n" +
            "3. Assign or create a LevelData asset.\n" +
            "4. Click Extract.",
            MessageType.Info);

        EditorGUILayout.Space(8);

        _targetTilemap = ObjectField("Source Tilemap", _targetTilemap);

        if (_targetTilemap == null)
            EditorGUILayout.HelpBox("Select a Tilemap from the scene hierarchy.", MessageType.Warning);

        EditorGUILayout.Space(4);

        _levelData = ObjectField("Target LevelData", _levelData);

        EditorGUILayout.Space(10);

        if (_targetTilemap != null)
        {
            int count = CountTiles(_targetTilemap);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Tilemap Info", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Object: {_targetTilemap.gameObject.name}");
            EditorGUILayout.LabelField($"Tiles found: {count}");

            if (count == 0)
                EditorGUILayout.HelpBox("No tiles found — paint the level first.", MessageType.Warning);

            EditorGUILayout.EndVertical();
        }

        if (_levelData != null)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("LevelData Info", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Saved tiles: {_levelData.tilemapData?.TileCount ?? 0}");
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(10);

        using (new EditorGUI.DisabledScope(_targetTilemap == null || _levelData == null))
        {
            if (GUILayout.Button("Extract  →  LevelData", GUILayout.Height(38)))
                ExtractTilemap();
        }

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Create New LevelData", GUILayout.Height(24)))
            CreateNewLevelData();
    }

    private void ExtractTilemap()
    {
        if (_levelData.tilemapData.TileCount > 0)
        {
            if (!EditorUtility.DisplayDialog(
                "Overwrite?",
                $"LevelData already contains {_levelData.tilemapData.TileCount} tiles.\nReplace them?",
                "Yes, replace", "Cancel"))
            {
                return;
            }
        }

        _levelData.tilemapData.Clear();

        int count = 0;
        foreach (Vector3Int pos in _targetTilemap.cellBounds.allPositionsWithin)
        {
            if (_targetTilemap.GetTile(pos) != null)
            {
                _levelData.tilemapData.AddTile(new Vector2Int(pos.x, pos.y));
                count++;
            }
        }

        EditorUtility.SetDirty(_levelData);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Extraction Complete ✅",
            $"{count} tile positions saved.\n\nSource: {_targetTilemap.gameObject.name}\nDestination: {_levelData.name}",
            "OK");

        Debug.Log($"[TilemapExtractor] Extracted {count} tiles from '{_targetTilemap.name}' into '{_levelData.name}'.");
    }

    // ── Inject mode ───────────────────────────────────────────────────────────

    private void DrawInjectMode()
    {
        EditorGUILayout.HelpBox(
            "Inject Mode — LevelData → Tilemap\n\n" +
            "1. Assign the source LevelData.\n" +
            "2. Assign the target Tilemap (will be cleared).\n" +
            "3. Assign the TileBase to place.\n" +
            "4. Click Inject.\n\n" +
            "⚠ All existing tiles in the target Tilemap will be deleted.",
            MessageType.Warning);

        EditorGUILayout.Space(8);

        _levelData = ObjectField("Source LevelData", _levelData);

        if (_levelData == null)
            EditorGUILayout.HelpBox("Select a LevelData asset.", MessageType.Warning);

        EditorGUILayout.Space(4);

        _targetTilemap = ObjectField("Target Tilemap", _targetTilemap);

        if (_targetTilemap == null)
            EditorGUILayout.HelpBox("Select a Tilemap from the scene hierarchy.", MessageType.Warning);

        EditorGUILayout.Space(4);

        _tileToUse = (TileBase)EditorGUILayout.ObjectField("Tile To Use", _tileToUse, typeof(TileBase), allowSceneObjects: false);

        if (_tileToUse == null)
            EditorGUILayout.HelpBox("Assign the TileBase asset to paint with.", MessageType.Warning);

        EditorGUILayout.Space(8);

        if (_levelData != null)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("LevelData Info", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Level: {_levelData.levelName}  (#{_levelData.levelNumber})");
            EditorGUILayout.LabelField($"Tiles to place: {_levelData.tilemapData?.TileCount ?? 0}");

            if ((_levelData.tilemapData?.TileCount ?? 0) == 0)
                EditorGUILayout.HelpBox("No tiles in this LevelData.", MessageType.Warning);

            EditorGUILayout.EndVertical();
        }

        if (_targetTilemap != null)
        {
            int current = CountTiles(_targetTilemap);
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Tilemap Status", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Object: {_targetTilemap.gameObject.name}");
            EditorGUILayout.LabelField($"Current tiles: {current}");

            if (current > 0)
                EditorGUILayout.HelpBox($"⚠ {current} existing tiles will be deleted.", MessageType.Warning);

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(10);

        using (new EditorGUI.DisabledScope(_targetTilemap == null || _levelData == null || _tileToUse == null))
        {
            var prev = GUI.backgroundColor;
            GUI.backgroundColor = Color.yellow;

            if (GUILayout.Button("Inject  →  Tilemap", GUILayout.Height(38)))
                InjectToTilemap();

            GUI.backgroundColor = prev;
        }

        EditorGUILayout.Space(4);

        using (new EditorGUI.DisabledScope(_targetTilemap == null))
        {
            var prev = GUI.backgroundColor;
            GUI.backgroundColor = Color.red;

            if (GUILayout.Button("Clear Tilemap", GUILayout.Height(24)))
                ClearTilemap();

            GUI.backgroundColor = prev;
        }
    }

    private void InjectToTilemap()
    {
        if (_levelData.tilemapData.TileCount == 0)
        {
            EditorUtility.DisplayDialog("Error", "The LevelData contains no tiles.", "OK");
            return;
        }

        int current = CountTiles(_targetTilemap);
        string warning = current > 0
            ? $"⚠ {current} existing tiles will be deleted.\n\n"
            : string.Empty;

        if (!EditorUtility.DisplayDialog(
            "Confirm Injection",
            $"{warning}Place {_levelData.tilemapData.TileCount} tiles from '{_levelData.levelName}' into '{_targetTilemap.gameObject.name}'?",
            "Yes, inject", "Cancel"))
        {
            return;
        }

        _targetTilemap.ClearAllTiles();

        int placed = 0;
        foreach (var pos in _levelData.tilemapData.TilePositions)
        {
            _targetTilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), _tileToUse);
            placed++;
        }

        MarkSceneDirty();

        EditorUtility.DisplayDialog(
            "Injection Complete ✅",
            $"{placed} tiles placed in '{_targetTilemap.gameObject.name}'.",
            "OK");

        Debug.Log($"[TilemapExtractor] Injected {placed} tiles into '{_targetTilemap.name}'.");
    }

    private void ClearTilemap()
    {
        int count = CountTiles(_targetTilemap);

        if (count == 0)
        {
            EditorUtility.DisplayDialog("Info", "Tilemap is already empty.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Confirm Clear",
            $"Delete all {count} tiles from '{_targetTilemap.gameObject.name}'?",
            "Yes, delete", "Cancel"))
        {
            return;
        }

        _targetTilemap.ClearAllTiles();
        MarkSceneDirty();

        EditorUtility.DisplayDialog("Cleared ✅", $"{count} tiles removed.", "OK");
        Debug.Log($"[TilemapExtractor] Cleared '{_targetTilemap.name}' ({count} tiles removed).");
    }

    // ── Shared helpers ────────────────────────────────────────────────────────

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

    private static void CreateNewLevelData()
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

        Selection.activeObject = newLevel;
        Debug.Log($"[TilemapExtractor] Created '{path}'.");
    }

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

    // ── Generic ObjectField wrappers ──────────────────────────────────────────

    private static Tilemap ObjectField(string label, Tilemap value) =>
        (Tilemap)EditorGUILayout.ObjectField(label, value, typeof(Tilemap), allowSceneObjects: true);

    private static LevelData ObjectField(string label, LevelData value) =>
        (LevelData)EditorGUILayout.ObjectField(label, value, typeof(LevelData), allowSceneObjects: false);
}
#endif