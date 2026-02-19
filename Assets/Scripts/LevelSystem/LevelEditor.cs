#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom Inspector for <see cref="LevelManager"/> that adds quick-load buttons
/// and a scrollable list of all <see cref="LevelData"/> assets in the project.
/// </summary>
[CustomEditor(typeof(LevelManager))]
public sealed class LevelManagerEditor : Editor
{
    private LevelData _selectedLevel;
    private Vector2 _scrollPosition;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var manager = (LevelManager)target;

        EditorGUILayout.Space(16);
        EditorGUILayout.LabelField("Level Editor", EditorStyles.boldLabel);
        EditorGUILayout.Space(8);

        _selectedLevel = (LevelData)EditorGUILayout.ObjectField(
            "Select Level", _selectedLevel, typeof(LevelData), allowSceneObjects: false);

        EditorGUILayout.Space(4);

        DrawActionButtons(manager);

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Available Levels", EditorStyles.boldLabel);
        DrawLevelList(manager);

        if (Application.isPlaying && manager.CurrentLevel != null)
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox($"Active level: {manager.CurrentLevel.levelName}", MessageType.Info);
        }
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private void DrawActionButtons(LevelManager manager)
    {
        EditorGUILayout.BeginHorizontal();

        var prevColor = GUI.backgroundColor;

        using (new EditorGUI.DisabledScope(_selectedLevel == null || !Application.isPlaying))
        {
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("Load Level", GUILayout.Height(28)))
                manager.LoadLevel(_selectedLevel);
        }

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            GUI.backgroundColor = Color.yellow;
            if (GUILayout.Button("Reload", GUILayout.Height(28)))
                manager.ReloadCurrentLevel();

            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("Unload", GUILayout.Height(28)))
                manager.UnloadCurrentLevel();
        }

        GUI.backgroundColor = prevColor;
        EditorGUILayout.EndHorizontal();
    }

    private void DrawLevelList(LevelManager manager)
    {
        string[] guids = AssetDatabase.FindAssets("t:LevelData");

        if (guids.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "No LevelData assets found. Create one via Assets → Create → Game → Level Data.",
                MessageType.Warning);
            return;
        }

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition, GUILayout.MaxHeight(200));

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            if (level == null) continue;

            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

            EditorGUILayout.LabelField($"{level.levelNumber}. {level.levelName}", GUILayout.MinWidth(120));

            if (GUILayout.Button("Select", GUILayout.Width(58)))
                _selectedLevel = level;

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                if (GUILayout.Button("Load", GUILayout.Width(58)))
                    manager.LoadLevel(level);
            }

            if (GUILayout.Button("Edit", GUILayout.Width(58)))
                Selection.activeObject = level;

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Create New Level", GUILayout.Height(24)))
            CreateNewLevel();
    }

    private void CreateNewLevel()
    {
        EnsureFolderExists("Assets/Resources");
        EnsureFolderExists("Assets/Resources/Levels");

        int maxNumber = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:LevelData"))
        {
            var existing = AssetDatabase.LoadAssetAtPath<LevelData>(AssetDatabase.GUIDToAssetPath(guid));
            if (existing != null && existing.levelNumber > maxNumber)
                maxNumber = existing.levelNumber;
        }

        var newLevel = CreateInstance<LevelData>();
        newLevel.levelNumber = maxNumber + 1;
        newLevel.levelName = $"Level {newLevel.levelNumber}";

        string savePath = $"Assets/Resources/Levels/Level_{newLevel.levelNumber:D2}.asset";
        AssetDatabase.CreateAsset(newLevel, savePath);
        AssetDatabase.SaveAssets();

        _selectedLevel = newLevel;
        Selection.activeObject = newLevel;

        Debug.Log($"[LevelEditor] Created '{savePath}'.");
    }

    private static void EnsureFolderExists(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path[..slash], path[(slash + 1)..]);
        }
    }
}
#endif