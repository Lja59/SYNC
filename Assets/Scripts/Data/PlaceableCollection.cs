using System;
using System.Collections.Generic;

public abstract class PlaceableCollection<T> where T : IPlaceable
{
    protected readonly Dictionary<Guid, T> items = new();
    private readonly Dictionary<TilePosition, Guid> positionIndex = new();
    public IReadOnlyDictionary<Guid, T> Items => items;

    public bool IsEmptyAtPosition(TilePosition pos) => !positionIndex.ContainsKey(pos);

    public bool TryGetAt(TilePosition pos, out T item)
    {
        item = default;
        return positionIndex.TryGetValue(pos, out var id) && items.TryGetValue(id, out item);
    }

    public bool TryGet(Guid id, out T item) => items.TryGetValue(id, out item);

    protected bool AddInternal(T item)
    {
        if (!IsEmptyAtPosition(item.Position))
            return false;
        items[item.Id] = item;
        positionIndex[item.Position] = item.Id;
        return true;
    }

    public bool RemoveAt(TilePosition pos)
    {
        if (!positionIndex.TryGetValue(pos, out var id))
            return false;
        items.Remove(id);
        positionIndex.Remove(pos);
        return true;
    }

    public bool Remove(Guid id)
    {
        if (!items.TryGetValue(id, out var item))
            return false;
        items.Remove(id);
        positionIndex.Remove(item.Position);
        return true;
    }
}