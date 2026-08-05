public readonly struct OnOpenEditingPanel
{
    public readonly TilePosition Position;
    public readonly ObjectType ObjectType;
    public readonly OnOffColor Color;
    public readonly bool Active;
    public readonly bool LinkedPortalUpdated;

    public OnOpenEditingPanel(TilePosition position, ObjectType objectType, OnOffColor color, bool active, bool linkedPortalUpdated = false)
    {
        Position = position;
        ObjectType = objectType;
        Color = color;
        Active = active;
        LinkedPortalUpdated = linkedPortalUpdated;
    }
}
public readonly struct OnPortalHintChanged
{
    public readonly PortalHint State;
    public OnPortalHintChanged(PortalHint state) => State = state;
}

public enum PortalHint
{
    None,
    SelectFirstPortal,
    SelectSecondPortal,
    Unlinked,
    Error,
    ErrorColorMismatch,
    ErrorStateMismatch
}