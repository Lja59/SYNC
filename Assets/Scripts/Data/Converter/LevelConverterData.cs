using System.Collections.Generic;
using System.Linq;
public static class LevelConverterData
{
    #region ConvertToDto
    public static LevelDtoData LevelToDto(LevelRuntimeData level)
    {
        return new LevelDtoData
        {
            Id = level.levelID,
            OfficialLevel = level.officialLevel,
            LevelName = level.levelName,
            LevelDescription = level.description,
            Complete = level.complete,
            LevelWidth = level.levelWidth,
            LevelHeight = level.levelHeight,
            PlayerSpawnPosition = level.playerSpawnPosition.HasValue ? level.playerSpawnPosition.Value.ToString() : null,
            GoalPosition = level.goalPosition.HasValue ? level.goalPosition.Value.ToString() : null,
            TilemapData = new(TilemapToDto(level.tilemapData.Tiles.ToList())),
            Blocks = new(BlocksToDto(level.blocks.Items.Values.ToList())),
            Switches = new(SwitchesToDto(level.switches.Items.Values.ToList())),
            Portals = new(PortalsToDto(level.portals.Items.Values.ToList())),
        };
    }
    private static List<string> TilemapToDto(List<TilePosition> tilemapData) => tilemapData.ConvertAll(tile => tile.ToString());
    private static List<BlockDtoData> BlocksToDto(List<BlockRuntimeData> blocks)
    {
        return blocks.ConvertAll(block => new BlockDtoData
        {
            Id = block.Id,
            Position = block.Position.ToString(),
            Color = block.Color,
            ActiveWhenOn = block.ActiveWhenOn
        });
    }
    private static List<SwitchDtoData> SwitchesToDto(List<SwitchRuntimeData> switches)
    {
        return switches.ConvertAll(switchData => new SwitchDtoData
        {
            Id = switchData.Id,
            Position = switchData.Position.ToString(),
            Color = switchData.Color,
            StartActive = switchData.StartActive
        });
    }
    private static List<PortalDtoData> PortalsToDto(List<PortalRuntimeData> portals)
    {
        return portals.ConvertAll(portalData => new PortalDtoData
        {
            Id = portalData.Id,
            LinkedId = portalData.LinkedId,
            Position = portalData.Position.ToString(),
            Color = portalData.Color,
            ActiveWhenOn = portalData.ActiveWhenOn
        });
    }
    #endregion
    #region ConvertToRuntime
    public static LevelRuntimeData LevelToRuntime(LevelDtoData level)
    {
        return new LevelRuntimeData
        {
            levelID = level.Id,
            officialLevel = level.OfficialLevel,
            levelName = level.LevelName,
            description = level.LevelDescription,
            complete = level.Complete,
            levelWidth = level.LevelWidth,
            levelHeight = level.LevelHeight,
            playerSpawnPosition = level.PlayerSpawnPosition != null ? TilePosition.FromString(level.PlayerSpawnPosition) : null,
            goalPosition = level.GoalPosition != null ? TilePosition.FromString(level.GoalPosition) : null,
            tilemapData = TilemapToRuntime(level.TilemapData),
            blocks = BlocksToRuntime(level.Blocks),
            switches = SwitchesToRuntime(level.Switches),
            portals = PortalsToRuntime(level.Portals)
        };
    }
    private static TilemapRuntimeData TilemapToRuntime(List<string> tilemapData)
    {
        var runtimeData = new TilemapRuntimeData();
        if(tilemapData == null)
            return runtimeData;
        foreach (var tile in tilemapData)
            runtimeData.AddTile(TilePosition.FromString(tile));
        return runtimeData;
    }
    private static BlocksRuntimeData BlocksToRuntime(List<BlockDtoData> blocks)
    {
        var runtimeData = new BlocksRuntimeData();
        if (blocks == null)
            return runtimeData;
        foreach (var block in blocks)
            runtimeData.AddBlock(block.Id, TilePosition.FromString(block.Position), block.Color, block.ActiveWhenOn);
        return runtimeData;
    }
    private static SwitchesRuntimeData SwitchesToRuntime(List<SwitchDtoData> switches)
    {
        var runtimeData = new SwitchesRuntimeData();
        if (switches == null)
            return runtimeData;
        foreach (var switchData in switches)
            runtimeData.AddSwitch(switchData.Id, TilePosition.FromString(switchData.Position), switchData.Color, switchData.StartActive);
        return runtimeData;
    }
    private static PortalsRuntimeData PortalsToRuntime(List<PortalDtoData> portals)
    {
        var runtimeData = new PortalsRuntimeData();
        if (portals == null)
            return runtimeData;
        foreach (var portalData in portals)
            runtimeData.AddPortal(portalData.Id, TilePosition.FromString(portalData.Position), portalData.Color, portalData.ActiveWhenOn);
        if (runtimeData.Items.Values == null)
            return runtimeData;
        foreach (var portal in portals)
            runtimeData.LinkPortals(portal.Id, portal.LinkedId);
        return runtimeData;
    }
    #endregion
}