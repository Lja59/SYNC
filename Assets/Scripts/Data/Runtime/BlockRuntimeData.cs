using System;
public class BlocksRuntimeData : PlaceableCollection<BlockRuntimeData>
{
    public bool AddBlock(Guid id, TilePosition position, OnOffColor color, bool activeWhenOn)
    {
        return AddInternal(new BlockRuntimeData
        {
            Id = id,
            Position = position,
            Color = color,
            ActiveWhenOn = activeWhenOn
        });
    }

    public bool RemoveBlock(Guid id)
    {
        return Remove(id);
    }

    public bool TryGetBlock(Guid id, out BlockRuntimeData blockData)
    {
        return TryGet(id, out blockData);
    }

    public bool ModifyBlock(Guid id, OnOffColor color, bool activeWhenOn)
    {
        if (!TryGet(id, out var blockData))
            return false;

        blockData.Color = color;
        blockData.ActiveWhenOn = activeWhenOn;

        return true;
    }
}
public class BlockRuntimeData : IPlaceable
{
    public Guid Id { get; set; }
    public TilePosition Position { get; set; }
    public OnOffColor Color { get; set; }
    public bool ActiveWhenOn { get; set; }
}