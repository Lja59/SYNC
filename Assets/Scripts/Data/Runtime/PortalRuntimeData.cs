using System;
public class PortalsRuntimeData : PlaceableCollection<PortalRuntimeData>
{
    public bool AddPortal(Guid id, TilePosition position, OnOffColor color, bool activeWhenOn)
    {
        return AddInternal(new PortalRuntimeData
        {
            Id = id,
            Position = position,
            Color = color,
            ActiveWhenOn = activeWhenOn
        });
    }

    public bool RemovePortal(Guid id)
    {
        return Remove(id);
    }

    public bool TryGetPortal(Guid id, out PortalRuntimeData portalData)
    {
        return TryGet(id, out portalData);
    }
    public bool ModifyPortal(Guid id, OnOffColor color, bool activeWhenOn)
    {
        if (!TryGet(id, out var portalData))
            return false;

        portalData.Color = color;
        portalData.ActiveWhenOn = activeWhenOn;

        if (portalData.LinkedId != Guid.Empty && items.TryGetValue(portalData.LinkedId, out var linked))
        {
            linked.Color = color;
            linked.ActiveWhenOn = activeWhenOn;
        }

        return true;
    }
    public bool LinkPortals(Guid idA, Guid idB)
    {
        if (idA == idB)
            return false;

        if (!items.TryGetValue(idA, out var a) || !items.TryGetValue(idB, out var b))
            return false;

        if(a.Color != b.Color) 
            return false;

        if(a.ActiveWhenOn != b.ActiveWhenOn) 
            return false;

        UnlinkPortal(idA);
        UnlinkPortal(idB);

        a.LinkedId = idB;
        b.LinkedId = idA;
        return true;
    }
    public bool UnlinkPortal(Guid id)
    {
        if (!items.TryGetValue(id, out var portal))
            return false;

        if (portal.LinkedId != Guid.Empty && items.TryGetValue(portal.LinkedId, out var partner))
            partner.LinkedId = Guid.Empty;

        portal.LinkedId = Guid.Empty;
        return true;
    }
}
public class PortalRuntimeData : IPlaceable
{
    public Guid Id { get; set; }
    public Guid LinkedId { get; set; }
    public TilePosition Position { get; set; }
    public OnOffColor Color { get; set; }
    public bool ActiveWhenOn { get; set; }
}