using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public sealed class LevelRuntimeBuilder : MonoBehaviour
{
    [SerializeField] private ObjectsPool _pool;

    [Header("Tilemap")]
    [SerializeField] private Tilemap _groundTilemap;
    [SerializeField] private TileBase _groundTile;

    private PlayerMovement _spawnedPlayer;
    private LevelGoal _spawnedGoal;
    private readonly Dictionary<Guid, OnOffBlock> _spawnedBlocks = new();
    private readonly Dictionary<Guid, OnOffSwitch> _spawnedSwitches = new();
    private readonly Dictionary<Guid, OnOffPortal> _spawnedPortals = new();
    private bool _isLoading; 
    private const int BorderWidth = 20;
    private const int BorderHeight = 10;
    public LevelRuntimeData CurrentLevel { get; private set; }

    #region Loading levels
    public void LoadLevel(LevelRuntimeData levelData)
    {
        if (_pool == null)
            return;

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
        _isLoading = true;

        UnloadLevel();

        LoadTilemap(levelData.levelWidth, levelData.levelHeight, levelData.tilemapData);
        LoadBlocks(levelData.blocks);
        LoadSwitches(levelData.switches);
        LoadPortals(levelData.portals);
        if (levelData.playerSpawnPosition != null)
            LoadPlayer(levelData.playerSpawnPosition.Value);
        if (levelData.goalPosition != null)
            LoadGoal(levelData.goalPosition.Value);

        CurrentLevel = levelData;
        _isLoading = false;
    }

    private void LoadTilemap(int width, int height, TilemapRuntimeData tilemapData)
    {
        if (_groundTilemap == null || tilemapData == null) return;
        if (_groundTile == null)
        {
            Debug.LogError("[LevelManager] Ground Tile is not assigned.");
            return;
        }
        _groundTilemap.ClearAllTiles();

        foreach (var pos in tilemapData.Tiles)
            _groundTilemap.SetTile(new Vector3Int(pos.X, pos.Y, 0), _groundTile);

        for (int x = -BorderWidth; x < width + BorderWidth; x++)
        {
            for (int y = -BorderHeight; y < height + BorderHeight; y++)
            {
                if (x >= 0 && x < width &&
                    y >= 0 && y < height)
                    continue;

                _groundTilemap.SetTile(new Vector3Int(x, y, 0), _groundTile);
            }
        }

        _groundTilemap.gameObject.SetActive(true);
    }

    private void LoadBlocks(BlocksRuntimeData blocks)
    {
        foreach (var data in blocks.Items.Values)
        {
            var obj = _pool.GetBlock();
            if (obj == null)
            {
                Debug.LogWarning("[LevelManager] Block pool exhausted — one block could not be spawned.");
                continue;
            }
            obj.transform.position = ToWorld(data.Position);
            obj.Initialize(data);
            _spawnedBlocks[data.Id] = obj;
        }
    }

    private void LoadSwitches(SwitchesRuntimeData switches)
    {
        foreach (var data in switches.Items.Values)
        {
            var obj = _pool.GetSwitch();
            if (obj == null)
            {
                Debug.LogWarning("[LevelManager] Switch pool exhausted — one switch could not be spawned.");
                continue;
            }
            obj.transform.position = ToWorld(data.Position);
            obj.Initialize(data);
            _spawnedSwitches[data.Id] = obj;
        }
    }

    private void LoadPortals(PortalsRuntimeData portals)
    {
        foreach (var data in portals.Items.Values)
        {
            var obj = _pool.GetPortal();
            if (obj == null)
            {
                Debug.LogWarning("[LevelManager] Portal pool exhausted — one portal could not be spawned.");
                continue;
            }
            obj.transform.position = ToWorld(data.Position);
            obj.Initialize(data);
            _spawnedPortals[data.Id] = obj;
        }

        foreach (var data in portals.Items.Values)
            if (data.LinkedId != Guid.Empty && _spawnedPortals.TryGetValue(data.LinkedId, out var linkedPortal) && _spawnedPortals.TryGetValue(data.Id, out var portal))
                portal.SetLinkedPortal(linkedPortal);
    }

    private void LoadPlayer(TilePosition spawnPosition)
    {
        var player = _pool.GetPlayer();
        if (player == null)
        {
            Debug.LogWarning("[LevelManager] Player could not be spawned.");
            return;
        }
        player.DisabledPlayer();
        player.transform.position = ToWorld(spawnPosition);
        _spawnedPlayer = player;
    }

    private void LoadGoal(TilePosition goalPosition)
    {
        var goal = _pool.GetGoal();
        if (goal == null)
        {
            Debug.LogWarning("[LevelManager] Goal could not be spawned.");
            return;
        }
        goal.transform.position = ToWorld(goalPosition);
        _spawnedGoal = goal;
    }

    private static Vector3 ToWorld(TilePosition gridPos) => new(gridPos.X, gridPos.Y, 0f);

    public void EnabledPlayer()
    {
        if (_spawnedPlayer == null)
        {
            Debug.LogWarning("[LevelManager] EnabledPlayer called but no player is spawned.");
            return;
        }

        _spawnedPlayer.EnabledPlayer();
    }
    #endregion

    #region Unloading Levels
    public void UnloadLevel()
    {
        CurrentLevel = null;

        if (_pool == null)
            return;

        if (_groundTilemap == null)
            return;

        _groundTilemap.gameObject.SetActive(false);
        _groundTilemap.ClearAllTiles();

        foreach (var block in _spawnedBlocks.Values)
        {
            block.ResetBlock();
            _pool.ReleaseBlock(block);
        }
        _spawnedBlocks.Clear();

        foreach (var sw in _spawnedSwitches.Values)
        {
            sw.ResetSwitch();
            _pool.ReleaseSwitch(sw);
        }
        _spawnedSwitches.Clear();

        foreach (var portal in _spawnedPortals.Values)
        {
            portal.ResetPortal();
            _pool.ReleasePortal(portal);
        }
        _spawnedPortals.Clear();

        if (_spawnedPlayer != null)
            _pool.ReleasePlayer(_spawnedPlayer);
        _spawnedPlayer = null;

        if (_spawnedGoal != null)
            _pool.ReleaseGoal(_spawnedGoal);
        _spawnedGoal = null;
    }
    #endregion
}