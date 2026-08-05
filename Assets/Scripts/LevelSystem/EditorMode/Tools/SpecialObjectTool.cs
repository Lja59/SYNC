public sealed class SpecialObjectTool : TrackedCellTool
{
    public override int Priority => 60;

    protected override bool IsActive(EditorState state) =>
        state.CurrentTool == ObjectType.Player || state.CurrentTool == ObjectType.Goal;

    protected override bool ShouldTrack(EditorInput input) => input.LeftHeld;

    protected override bool BypassDedupe(EditorInput input) => input.RightPressed;

    protected override bool Execute(EditorInput input, EditorState state, LevelRuntimeData data)
    {
        if (input.RightPressed)
            return Clear(state.CurrentTool, data);

        return Move(state.CurrentTool, input.Cell, data);
    }

    private bool Move(ObjectType type, TilePosition cell, LevelRuntimeData data)
    {
        if (!data.IsInsidePlayableArea(cell) || !data.IsEmptyAtPosition(cell))
            return false;

        if (type == ObjectType.Player)
            data.playerSpawnPosition = cell;
        else
            data.goalPosition = cell;

        return true;
    }

    private bool Clear(ObjectType type, LevelRuntimeData data)
    {
        if (type == ObjectType.Player)
        {
            if (data.playerSpawnPosition == null)
                return false;
            data.playerSpawnPosition = null;
        }
        else
        {
            if (data.goalPosition == null)
                return false;
            data.goalPosition = null;
        }

        return true;
    }
}