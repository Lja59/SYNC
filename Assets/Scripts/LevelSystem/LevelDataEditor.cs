#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom Inspector for <see cref="LevelData"/> assets.
/// Groups fields into collapsible sections and adds one-click validation.
/// </summary>
[CustomEditor(typeof(LevelData))]
public sealed class LevelDataEditor : Editor
{
    // ── Serialised properties ─────────────────────────────────────────────────

    // Identity
    private SerializedProperty _propLevelName;
    private SerializedProperty _propLevelNumber;
    private SerializedProperty _propDescription;

    // Metadata
    private SerializedProperty _propThumbnail;
    private SerializedProperty _propParTime;
    private SerializedProperty _propDifficulty;

    // Core positions
    private SerializedProperty _propSpawn;
    private SerializedProperty _propGoal;

    // Tilemap
    private SerializedProperty _propTilemapData;

    // Objects
    private SerializedProperty _propBlocks;
    private SerializedProperty _propSwitches;
    private SerializedProperty _propPortals;

    // Bounds
    private SerializedProperty _propLevelMin;
    private SerializedProperty _propLevelMax;
    private SerializedProperty _propUseCameraBounds;
    private SerializedProperty _propCameraMin;
    private SerializedProperty _propCameraMax;

    // ── Foldout state ─────────────────────────────────────────────────────────

    private bool _showTilemap = true;
    private bool _showObjects = true;
    private bool _showBounds;

    // ── Editor lifecycle ──────────────────────────────────────────────────────

    private void OnEnable()
    {
        _propLevelName = serializedObject.FindProperty("levelName");
        _propLevelNumber = serializedObject.FindProperty("levelNumber");
        _propDescription = serializedObject.FindProperty("description");

        _propThumbnail = serializedObject.FindProperty("levelThumbnail");
        _propParTime = serializedObject.FindProperty("parTime");
        _propDifficulty = serializedObject.FindProperty("difficulty");

        _propSpawn = serializedObject.FindProperty("playerSpawnPosition");
        _propGoal = serializedObject.FindProperty("goalPosition");

        _propTilemapData = serializedObject.FindProperty("tilemapData");

        _propBlocks = serializedObject.FindProperty("blocks");
        _propSwitches = serializedObject.FindProperty("switches");
        _propPortals = serializedObject.FindProperty("portals");

        _propLevelMin = serializedObject.FindProperty("levelMin");
        _propLevelMax = serializedObject.FindProperty("levelMax");
        _propUseCameraBounds = serializedObject.FindProperty("useCameraBounds");
        _propCameraMin = serializedObject.FindProperty("cameraMin");
        _propCameraMax = serializedObject.FindProperty("cameraMax");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var level = (LevelData)target;

        DrawHeader(level);
        DrawIdentity();
        DrawMetadata();
        DrawPositions();
        DrawTilemapSection(level);
        DrawObjectsSection();
        DrawBoundsSection();
        DrawStats(level);
        DrawValidationButton(level);

        serializedObject.ApplyModifiedProperties();
    }

    // ── Section drawers ───────────────────────────────────────────────────────

    private static void DrawHeader(LevelData level)
    {
        EditorGUILayout.Space(10);
        var style = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 };
        EditorGUILayout.LabelField($"Level {level.levelNumber} — {level.levelName}", style);
        EditorGUILayout.Space(10);
    }

    private void DrawIdentity()
    {
        EditorGUILayout.PropertyField(_propLevelNumber);
        EditorGUILayout.PropertyField(_propLevelName);
        EditorGUILayout.PropertyField(_propDescription);
        EditorGUILayout.Space(8);
    }

    private void DrawMetadata()
    {
        EditorGUILayout.LabelField("Metadata", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_propThumbnail);
        EditorGUILayout.PropertyField(_propParTime);
        EditorGUILayout.PropertyField(_propDifficulty);
        EditorGUILayout.Space(8);
    }

    private void DrawPositions()
    {
        EditorGUILayout.LabelField("Core Positions", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_propSpawn);
        EditorGUILayout.PropertyField(_propGoal);
        EditorGUILayout.Space(8);
    }

    private void DrawTilemapSection(LevelData level)
    {
        int tileCount = level.tilemapData?.TileCount ?? 0;
        _showTilemap = EditorGUILayout.Foldout(_showTilemap, $"Tilemap  ({tileCount} tiles)", toggleOnLabelClick: true);

        if (_showTilemap)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(_propTilemapData, includeChildren: true);
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(8);
    }

    private void DrawObjectsSection()
    {
        _showObjects = EditorGUILayout.Foldout(
            _showObjects,
            $"Objects  (B:{_propBlocks.arraySize}  S:{_propSwitches.arraySize}  P:{_propPortals.arraySize})",
            toggleOnLabelClick: true
        );

        if (_showObjects)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(_propBlocks, includeChildren: true);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(_propSwitches, includeChildren: true);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(_propPortals, includeChildren: true);
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(8);
    }

    private void DrawBoundsSection()
    {
        _showBounds = EditorGUILayout.Foldout(_showBounds, "Bounds & Camera", toggleOnLabelClick: true);

        if (_showBounds)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(_propLevelMin);
            EditorGUILayout.PropertyField(_propLevelMax);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(_propUseCameraBounds);

            if (_propUseCameraBounds.boolValue)
            {
                EditorGUILayout.PropertyField(_propCameraMin);
                EditorGUILayout.PropertyField(_propCameraMax);
            }

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(8);
    }

    private static void DrawStats(LevelData level)
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Statistics", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Total objects: {level.GetTotalObjectCount()}");
        EditorGUILayout.LabelField($"  Tiles:    {level.tilemapData?.TileCount ?? 0}");
        EditorGUILayout.LabelField($"  Blocks:   {level.blocks.Count}");
        EditorGUILayout.LabelField($"  Switches: {level.switches.Count}");
        EditorGUILayout.LabelField($"  Portals:  {level.portals.Count}");
        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(8);
    }

    private static void DrawValidationButton(LevelData level)
    {
        var prev = GUI.backgroundColor;
        GUI.backgroundColor = Color.cyan;

        if (GUILayout.Button("Validate Level", GUILayout.Height(30)))
        {
            string message = level.Validate(out string error)
                ? "Level data is valid ✅"
                : $"Validation failed:\n{error}";

            EditorUtility.DisplayDialog("Level Validation", message, "OK");
        }

        GUI.backgroundColor = prev;
    }
}
#endif