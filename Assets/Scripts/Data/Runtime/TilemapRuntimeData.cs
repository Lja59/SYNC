using System.Collections.Generic;
public class TilemapRuntimeData
{
    private readonly HashSet<TilePosition> tiles = new();
    public IReadOnlyCollection<TilePosition> Tiles => tiles;

    public bool AddTile(TilePosition position)
    {
        if (!IsEmptyAtPosition(position))
            return false;

        tiles.Add(position);
        return true;
    }
    public bool RemoveTile(TilePosition position) => tiles.Remove(position);
    public bool IsEmptyAtPosition(TilePosition position) => !tiles.Contains(position);
}