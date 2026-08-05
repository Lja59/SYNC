using System;
using System.Collections.Generic;
public class LevelDtoData
{
    public Guid Id { get; set; }
    public bool OfficialLevel { get; set; }
    public string LevelName { get; set; }
    public string LevelDescription { get; set; }
    public bool Complete { get; set; }
    public int LevelWidth { get; set; }
    public int LevelHeight { get; set; }
    public string? PlayerSpawnPosition { get; set; }
    public string? GoalPosition { get; set; }
    public List<string> TilemapData { get; set; } = new();
    public List<BlockDtoData> Blocks { get; set; } = new();
    public List<SwitchDtoData> Switches { get; set; } = new();
    public List<PortalDtoData> Portals { get; set; } = new();
}