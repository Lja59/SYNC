using System;
using UnityEngine;
public sealed class LevelRuntimeEditor : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    [SerializeField] private LevelRuntimeBuilder _builder;
    [SerializeField] private LevelEditorPreview _preview;

    private LevelRuntimeData _levelData;
    private EditorState _state;
    private IEditorTool[] _tools;

    private bool _isEditing = false;
    private void Awake()
    {
        _state = new EditorState();

        _tools = new IEditorTool[]
        {
            new PropertyTool(),
            new PortalTool(),
            new SpecialObjectTool(),
            new PlacementTool()
        };
        Array.Sort(_tools, (a, b) => b.Priority.CompareTo(a.Priority));
    }
    public void SetupEditor(LevelRuntimeData levelData)
    {
        _levelData = levelData;
        _preview.SetupPreview(levelData.levelWidth, levelData.levelHeight);

        (float size, Vector3 pos) = LevelCameraUtility.GetEditorCameraSettings(levelData.levelWidth, levelData.levelHeight, _camera.aspect);
        _camera.orthographicSize = size;
        _camera.transform.position = pos;

        Reload();
        _isEditing = true;
    }
    public void ResetEditor()
    {
        _preview.ClearPreview();
        _isEditing = false;
    }
    public void ObjectSelected(ObjectType objectType) => _state.CurrentTool = objectType;
    public void ObjectEdited(TilePosition position, ObjectType objectType, OnOffColor color, bool active)
    {
        bool changed = _levelData.ModifyObject(objectType, position, color, active);
        if (changed)
            Reload();
    }
    public void EnabledLinkMode()
    {
        _state.CurrentTool = ObjectType.Portal;
        _state.FirstPortalCell = null;

        GameEventBus.Publish(new OnPortalHintChanged(PortalHint.SelectFirstPortal));
    }

    private void Update()
    {
        if (!_isEditing)
            return;

        if (_levelData == null)
            return;

        EditorInput input = EditorInputReader.Read();

        for (int i = 0; i < _tools.Length; i++)
        {
            if (_tools[i].Handle(input, _state, _levelData))
            {
                Reload();
                break;
            }
        }
    }

    private void Reload() => _builder.LoadLevel(_levelData);
}