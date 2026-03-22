using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject that stores all data for a single level.
/// </summary>
[CreateAssetMenu(fileName = "Level_New", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public string levelName = "New Level";
    public int levelNumber = 1;
    [TextArea(3, 5)]
    public string description = "";

    [Header("Metadata")]
    public Sprite levelThumbnail;
    [Tooltip("Target completion time in seconds for a perfect run.")]
    public float parTime = 60f;
    public DifficultyLevel difficulty = DifficultyLevel.Easy;

    [Header("Player Spawn")]
    public Vector2 playerSpawnPosition = Vector2.zero;
    [Header("Level Goal")]
    public Vector2 goalPosition = new(20f, 0f);

    [Header("Tilemap Data")]
    public TilemapData tilemapData = new TilemapData();

    [Header("Level Objects")]
    public List<BlockData> blocks = new();
    public List<SwitchData> switches = new();
    public List<PortalData> portals = new();

    [Header("Level Bounds")]
    public Vector2 levelMin = new(-20f, -10f);
    public Vector2 levelMax = new(20f, 10f);

    [Header("Camera Bounds (Optional)")]
    public bool useCameraBounds = false;
    public Vector2 cameraMin = new(-15f, -5f);
    public Vector2 cameraMax = new(15f, 5f);

    public bool Validate(out string errorMessage)
    {
        errorMessage = string.Empty;

        if (!IsWithinBounds(playerSpawnPosition))
        {
            errorMessage = $"Player spawn {playerSpawnPosition} is outside level bounds.";
            return false;
        }

        if (!IsWithinBounds(goalPosition))
        {
            errorMessage = $"Goal position {goalPosition} is outside level bounds.";
            return false;
        }

        if (Vector2.Distance(playerSpawnPosition, goalPosition) < 0.5f)
        {
            errorMessage = "Goal and spawn positions are too close (< 0.5 units apart).";
            return false;
        }

        if (tilemapData.TileCount == 0)
            Debug.LogWarning($"[LevelData] '{levelName}' has no tiles — the player will fall through the void.");

        var portalPositionSet = new HashSet<Vector2Int>();
        foreach (var portal in portals)
        {
            if (!portalPositionSet.Add(portal.position))
            {
                errorMessage = $"Duplicate portal at {portal.position}.";
                return false;
            }
        }

        foreach (var portal in portals)
        {
            bool linkedExists = portalPositionSet.Contains(portal.linkedPosition);
            if (!linkedExists)
            {
                errorMessage = $"Portal at {portal.position} links to non-existent position {portal.linkedPosition}.";
                return false;
            }
        }

        foreach (var sw in switches)
        {
            bool hasMatchingBlock = false;
            foreach (var block in blocks)
            {
                if (block.color == sw.color)
                {
                    hasMatchingBlock = true;
                    break;
                }
            }

            if (!hasMatchingBlock)
                Debug.LogWarning($"[LevelData] Switch colour {sw.color} has no matching block in '{levelName}'.");
        }

        return true;
    }

    private bool IsWithinBounds(Vector2 position) => position.x >= levelMin.x && position.x <= levelMax.x && position.y >= levelMin.y && position.y <= levelMax.y;

    public int GetTotalObjectCount() => blocks.Count + switches.Count + portals.Count + tilemapData.TileCount;
    public string GetLevelStats() => $"Level {levelNumber}: {levelName}\nTiles: {tilemapData.TileCount} | Blocks: {blocks.Count} | Switches: {switches.Count} | Portals: {portals.Count}\nDifficulty: {difficulty} | Par: {parTime}s";
}
public enum DifficultyLevel
{
    Tutorial,
    Easy,
    Normal,
    Hard,
    Expert
}
[System.Serializable]
public class TilemapData
{
    [SerializeField] private List<Vector2Int> _tilePositions = new();
    public IReadOnlyList<Vector2Int> TilePositions => _tilePositions;
    public int TileCount => _tilePositions.Count;

    public void Clear() => _tilePositions.Clear();
    public void AddTile(Vector2Int position)
    {
        if (!_tilePositions.Contains(position))
            _tilePositions.Add(position);
    }
    public void RemoveTile(Vector2Int position) => _tilePositions.Remove(position);
    public bool HasTileAt(Vector2Int position) => _tilePositions.Contains(position);
}

[System.Serializable]
public class BlockData
{
    public Vector2Int position;
    public OnOffColor color;
    public bool activeWhenOn;
}

[System.Serializable]
public class SwitchData
{
    public Vector2Int position;
    public OnOffColor color;
    public bool startActive;
}

[System.Serializable]
public class PortalData
{
    public Vector2Int position;
    public Vector2Int linkedPosition;
    public OnOffColor color;
    public bool activeWhenOn;
}
public enum OnOffColor
{
    Red,
    Blue,
    Green,
    Purple
}