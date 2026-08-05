public abstract class TrackedCellTool : IEditorTool
{
    public abstract int Priority { get; }
    private TilePosition? _lastCell;

    public bool Handle(EditorInput input, EditorState state, LevelRuntimeData data)
    {
        if (!IsActive(state))
        {
            _lastCell = null;
            return false;
        }

        if (BypassDedupe(input))
        {
            _lastCell = null;
            return Execute(input, state, data);
        }

        if (!ShouldTrack(input))
        {
            _lastCell = null;
            return false;
        }

        if (_lastCell.HasValue && input.Cell == _lastCell.Value)
            return false;

        _lastCell = input.Cell;
        return Execute(input, state, data);
    }

    protected abstract bool IsActive(EditorState state);
    protected abstract bool ShouldTrack(EditorInput input);
    protected virtual bool BypassDedupe(EditorInput input) => false;
    protected abstract bool Execute(EditorInput input, EditorState state, LevelRuntimeData data);
}