using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Immutable snapshot of everything needed to reconstruct a level at runtime.
/// Serialised as a Unity <see cref="ScriptableObject"/> asset so it can be referenced
/// in the Inspector and loaded via <c>Resources.Load</c>.
/// </summary>
[CreateAssetMenu(fileName = "Level_New", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    // ── Identity ──────────────────────────────────────────────────────────────

    [Header("Level Info")]
    public string levelName = "New Level";
    public int levelNumber = 1;
    [TextArea(3, 5)]
    public string description = "";

    // ── Metadata ──────────────────────────────────────────────────────────────

    [Header("Metadata")]
    public Sprite levelThumbnail;
    [Tooltip("Target completion time in seconds for a perfect run.")]
    public float parTime = 60f;
    public DifficultyLevel difficulty = DifficultyLevel.Easy;

    // ── Core positions ────────────────────────────────────────────────────────

    [Header("Player Spawn")]
    public Vector2 playerSpawnPosition = Vector2.zero;

    [Header("Level Goal")]
    public Vector2 goalPosition = new Vector2(20f, 0f);

    // ── Tilemap ───────────────────────────────────────────────────────────────

    [Header("Tilemap Data")]
    public TilemapData tilemapData = new TilemapData();

    // ── Objects ───────────────────────────────────────────────────────────────

    [Header("Level Objects")]
    public List<BlockData> blocks = new();
    public List<SwitchData> switches = new();
    public List<PortalData> portals = new();

    // ── Bounds ────────────────────────────────────────────────────────────────

    [Header("Level Bounds")]
    public Vector2 levelMin = new(-20f, -10f);
    public Vector2 levelMax = new(20f, 10f);

    [Header("Camera Bounds (Optional)")]
    public bool useCameraBounds = false;
    public Vector2 cameraMin = new(-15f, -5f);
    public Vector2 cameraMax = new(15f, 5f);

    // ── Validation ────────────────────────────────────────────────────────────

    /// <summary>
    /// Validates that the level data is internally consistent.
    /// Returns <c>true</c> when valid; otherwise populates <paramref name="errorMessage"/>.
    /// </summary>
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

        // Portals must reference existing positions and have no duplicate positions.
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

        // Warn (don't fail) when a switch colour has no matching blocks.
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

    private bool IsWithinBounds(Vector2 position) =>
        position.x >= levelMin.x && position.x <= levelMax.x &&
        position.y >= levelMin.y && position.y <= levelMax.y;

    // ── Statistics ────────────────────────────────────────────────────────────

    /// <summary>Returns the total number of placed objects, including tiles.</summary>
    public int GetTotalObjectCount() =>
        blocks.Count + switches.Count + portals.Count + tilemapData.TileCount;

    /// <summary>Returns a human-readable statistics string for debugging.</summary>
    public string GetLevelStats() =>
        $"Level {levelNumber}: {levelName}\n" +
        $"Tiles: {tilemapData.TileCount} | Blocks: {blocks.Count} | " +
        $"Switches: {switches.Count} | Portals: {portals.Count}\n" +
        $"Difficulty: {difficulty} | Par: {parTime}s";
}

// ── Enumerations ──────────────────────────────────────────────────────────────

public enum DifficultyLevel
{
    Tutorial,
    Easy,
    Normal,
    Hard,
    Expert
}

// ── Data transfer objects (serialisable) ─────────────────────────────────────

/// <summary>Stores the grid positions of every ground tile in a level.</summary>
[System.Serializable]
public class TilemapData
{
    [SerializeField]
    private List<Vector2Int> _tilePositions = new();

    /// <summary>Read-only view of all tile positions.</summary>
    public IReadOnlyList<Vector2Int> TilePositions => _tilePositions;

    /// <summary>Number of tiles currently stored.</summary>
    public int TileCount => _tilePositions.Count;

    public void Clear() => _tilePositions.Clear();

    /// <summary>Adds a tile at <paramref name="position"/> if it is not already present.</summary>
    public void AddTile(Vector2Int position)
    {
        if (!_tilePositions.Contains(position))
            _tilePositions.Add(position);
    }

    /// <summary>Removes the tile at <paramref name="position"/> if it exists.</summary>
    public void RemoveTile(Vector2Int position) => _tilePositions.Remove(position);

    /// <summary>Returns whether a tile exists at <paramref name="position"/>.</summary>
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