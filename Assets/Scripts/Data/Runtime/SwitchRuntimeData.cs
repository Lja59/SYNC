using System;
public class SwitchesRuntimeData : PlaceableCollection<SwitchRuntimeData>
{
    public bool AddSwitch(Guid id, TilePosition position, OnOffColor color, bool startActive)
    {
        return AddInternal(new SwitchRuntimeData
        {
            Id = id,
            Position = position,
            Color = color,
            StartActive = startActive
        });
    }

    public bool RemoveSwitch(Guid id)
    {
        return Remove(id);
    }

    public bool TryGetSwitch(Guid id, out SwitchRuntimeData switchData)
    {
        return TryGet(id, out switchData);
    }

    public bool ModifySwitch(Guid id, OnOffColor color, bool startActive)
    {
        if (!TryGet(id, out var switchData))
            return false;

        switchData.Color = color;
        switchData.StartActive = startActive;

        return true;
    }
}
public class SwitchRuntimeData : IPlaceable
{
    public Guid Id { get; set; }
    public TilePosition Position { get; set; }
    public OnOffColor Color { get; set; }
    public bool StartActive { get; set; }
}