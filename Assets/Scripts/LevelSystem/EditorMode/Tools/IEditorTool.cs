public interface IEditorTool
{
    int Priority { get; }
    bool Handle(EditorInput input, EditorState state, LevelRuntimeData data);
}