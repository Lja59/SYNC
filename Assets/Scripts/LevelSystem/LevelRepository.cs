using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public static class LevelRepository
{
    private static readonly string SaveFolder = Path.Combine(Application.persistentDataPath, "Levels");
    private static readonly List<LevelRuntimeData> _loadedLevels = new();
    public static IReadOnlyList<LevelRuntimeData> LoadedLevels => _loadedLevels;

    public static void LoadAll()
    {
        EnsureFolder();
        CopyOfficialLevels();
        _loadedLevels.Clear();

        foreach (string file in Directory.GetFiles(SaveFolder, "*.json"))
        {
            var level = Load(file);
            if (level != null)
                _loadedLevels.Add(level);
        }
    }
    private static void CopyOfficialLevels()
    {
        TextAsset[] levels = Resources.LoadAll<TextAsset>("Levels");
        foreach (TextAsset asset in levels)
        {
            var dto = JsonConvert.DeserializeObject<LevelDtoData>(asset.text);
            var runtime = LevelConverterData.LevelToRuntime(dto);

            string path = PathFor(runtime);

            if (!File.Exists(path))
                File.WriteAllText(path, asset.text);
        }
    }

    public static void Save(LevelRuntimeData level)
    {
        if (level == null)
            throw new ArgumentNullException(nameof(level));

        EnsureFolder();

        string path = PathFor(level);
        string json = JsonConvert.SerializeObject(LevelConverterData.LevelToDto(level));
        File.WriteAllText(path, json);

        UpdateCache(level);
    }

    public static void Delete(LevelRuntimeData level)
    {
        if (level == null) return;

        string path = PathFor(level);
        if (File.Exists(path))
            File.Delete(path);

        _loadedLevels.RemoveAll(l => l.levelID == level.levelID);
    }

    public static bool Exists(LevelRuntimeData level) => File.Exists(PathFor(level));
    private static void UpdateCache(LevelRuntimeData level)
    {
        int index = _loadedLevels.FindIndex(l => l.levelID == level.levelID);
        if (index >= 0)
            _loadedLevels[index] = level;
        else
            _loadedLevels.Add(level);
    }

    private static LevelRuntimeData Load(string path)
    {
        try
        {
            string json = File.ReadAllText(path);
            var dto = JsonConvert.DeserializeObject<LevelDtoData>(json);
            var runtime = LevelConverterData.LevelToRuntime(dto);

            if (LevelThumbnail.Instance != null)
                runtime.thumbnail = LevelThumbnail.Instance.GenerateThumbnail(runtime);
            else
                Debug.LogWarning($"[LevelRepository] LevelThumbnail.Instance is null — skipping thumbnail for '{path}'.");

            return runtime;
        }
        catch (Exception e)
        {
            Debug.LogError($"[LevelRepository] Failed to load '{path}': {e.Message}");
            return null;
        }
    }
        
    private static string PathFor(LevelRuntimeData level)
    {
        return Path.Combine(SaveFolder, $"{level.levelID}.json");
    }

    private static void EnsureFolder()
    {
        if (!Directory.Exists(SaveFolder))
            Directory.CreateDirectory(SaveFolder);
    }
}