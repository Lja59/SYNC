public sealed class PlacementTool : TrackedCellTool
{
    public override int Priority => 10;

    protected override bool IsActive(EditorState state) => IsPlacementTool(state.CurrentTool);

    protected override bool ShouldTrack(EditorInput input) => input.HasHeld;

    protected override bool Execute(EditorInput input, EditorState state, LevelRuntimeData data)
    {
        if (input.LeftHeld)
            return Place(state.CurrentTool, input.Cell, data);

        if (input.RightHeld)
        {
            if (state.SuppressEraseCell.HasValue && state.SuppressEraseCell.Value == input.Cell)
                return false;
            return Erase(input.Cell, data);
        }

        return false;
    }

    private static bool IsPlacementTool(ObjectType type) =>
        type == ObjectType.Ground ||
        type == ObjectType.Block ||
        type == ObjectType.Switch ||
        type == ObjectType.Portal;

    private bool Place(ObjectType type, TilePosition cell, LevelRuntimeData data)
    {
        return type switch
        {
            ObjectType.Ground => data.AddGround(cell),
            ObjectType.Block => data.AddObject(ObjectType.Block, cell, OnOffColor.Blue, true),
            ObjectType.Switch => data.AddObject(ObjectType.Switch, cell, OnOffColor.Blue, true),
            ObjectType.Portal => data.AddObject(ObjectType.Portal, cell, OnOffColor.Blue, true),
            _ => false
        };
    }

    private bool Erase(TilePosition cell, LevelRuntimeData data)
    {
        bool changed = false;
        changed |= data.RemoveGround(cell);
        changed |= data.RemoveObject(ObjectType.Block, cell);
        changed |= data.RemoveObject(ObjectType.Switch, cell);
        changed |= data.RemoveObject(ObjectType.Portal, cell);
        return changed;
    }
}