using System;
using System.Collections.Generic;
using UnityEngine;
public class LevelRuntimeData
{
    // Level info
    public Guid levelID = Guid.Empty;
    public bool officialLevel = false;
    public string levelName = "New Level";
    public string description = "";
    public bool complete = false;
    public Sprite thumbnail = null;

    public int levelWidth = 0;
    public int levelHeight = 0;

    public TilePosition? playerSpawnPosition = null;
    public TilePosition? goalPosition = null;

    // Tilemap
    public TilemapRuntimeData tilemapData = new();

    // Objects
    private Dictionary<Guid, ObjectType> objectTypes = new();

    public BlocksRuntimeData blocks = new();
    public SwitchesRuntimeData switches = new();
    public PortalsRuntimeData portals = new();

    public LevelRuntimeData() => levelID = Guid.NewGuid();
    public void CreateNewLevel(int width, int height)
    {
        int widthWithBorder = width + 2;
        int heightWithBorder = height + 2;

        levelWidth = widthWithBorder;
        levelHeight = heightWithBorder;
        CreateBorder(widthWithBorder, heightWithBorder);
    }
    private void CreateBorder(int width, int height)
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                    tilemapData.AddTile(new TilePosition(x, y));
    }
    public bool AddObject(ObjectType type, TilePosition position, OnOffColor color, bool active)
    {
        if (!IsInsidePlayableArea(position))
            return false;

        if (!IsEmptyAtPosition(position))
            return false;

        Guid id = Guid.NewGuid();
        bool result;
        switch (type)
        {
            case ObjectType.Block:
                result = blocks.AddBlock(id, position, color, active);
                if (result)
                    objectTypes[id] = type;
                return result;
            case ObjectType.Switch:
                result = switches.AddSwitch(id, position, color, active);
                if (result)
                    objectTypes[id] = type;
                return result;
            case ObjectType.Portal:
                result = portals.AddPortal(id, position, color, active);
                if (result)
                    objectTypes[id] = type;
                return result;
            default:
                return false;
        }
    }
    public bool RemoveObject(ObjectType type, TilePosition position)
    {
        if (!IsInsidePlayableArea(position))
            return false;

        switch (type)
        {
            case ObjectType.Block:
                if (!blocks.TryGetAt(position, out var blockData))
                    return false;
                objectTypes.Remove(blockData.Id);
                return blocks.RemoveAt(position);
            case ObjectType.Switch:
                if (!switches.TryGetAt(position, out var switchData))
                    return false;
                objectTypes.Remove(switchData.Id);
                return switches.RemoveAt(position);
            case ObjectType.Portal:
                if (!portals.TryGetAt(position, out var portalData))
                    return false;
                portals.UnlinkPortal(portalData.Id);
                objectTypes.Remove(portalData.Id);
                return portals.RemoveAt(position);
            default:
                return false;
        }
    }
    public bool ModifyObject(ObjectType type, TilePosition position, OnOffColor color, bool active)
    {
        if (!IsInsidePlayableArea(position))
            return false;

        switch (type)
        {
            case ObjectType.Block:
                return blocks.TryGetAt(position, out var blockData)
                    && blocks.ModifyBlock(blockData.Id, color, active);
            case ObjectType.Switch:
                return switches.TryGetAt(position, out var switchData)
                    && switches.ModifySwitch(switchData.Id, color, active);
            case ObjectType.Portal:
                return portals.TryGetAt(position, out var portalData)
                    && portals.ModifyPortal(portalData.Id, color, active);
            default:
                return false;
        }
    }
    public bool LinkPortals(TilePosition positionA, TilePosition positionB)
    {
        if (!portals.TryGetAt(positionA, out var a) || !portals.TryGetAt(positionB, out var b))
            return false;

        return portals.LinkPortals(a.Id, b.Id);
    }

    public bool AddGround(TilePosition position)
    {
        if (!IsInsidePlayableArea(position))
            return false;
        if (!IsEmptyAtPosition(position))
            return false;

        return tilemapData.AddTile(position);
    }
    public bool RemoveGround(TilePosition position)
    {
        if (!IsInsidePlayableArea(position))
            return false;

        return tilemapData.RemoveTile(position);
    }

    public bool IsInsidePlayableArea(TilePosition position)
    {
        return position.X > 0 &&
               position.X < levelWidth - 1 &&
               position.Y > 0 &&
               position.Y < levelHeight - 1;
    }
    public bool IsWithinBounds(TilePosition position)
    {
        return position.X >= 0 &&
               position.X < levelWidth &&
               position.Y >= 0 &&
               position.Y < levelHeight;
    }
    public bool IsEmptyAtPosition(TilePosition position)
        => tilemapData.IsEmptyAtPosition(position)
            && blocks.IsEmptyAtPosition(position)
            && switches.IsEmptyAtPosition(position)
            && portals.IsEmptyAtPosition(position)
            && (position != playerSpawnPosition)
            && (position != goalPosition);

    public bool IsNewLevel() => levelWidth == 0 && levelHeight == 0;
    public ObjectType GetObjectTypeAtCell(TilePosition position)
    {
        if (!blocks.IsEmptyAtPosition(position))
            return ObjectType.Block;
        if (!switches.IsEmptyAtPosition(position))
            return ObjectType.Switch;
        if (!portals.IsEmptyAtPosition(position))
            return ObjectType.Portal;
        if (!tilemapData.IsEmptyAtPosition(position))
            return ObjectType.Ground;
        return ObjectType.None;
    }
    public bool Validate(out string errorMessage)
    {
        errorMessage = string.Empty;
        return true;
    }
}