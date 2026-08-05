using System;
using UnityEngine;
public sealed class PropertyTool : IEditorTool
{
    public int Priority => 100;

    private float _lastClickTime;
    private TilePosition _lastCell;
    private const float Delay = 0.25f;

    private static bool IsEditable(ObjectType type) => type == ObjectType.Block || type == ObjectType.Switch || type == ObjectType.Portal;

    public bool Handle(EditorInput input, EditorState state, LevelRuntimeData data)
    {
        if (!input.LeftPressed)
            return false;

        if (state.CurrentTool == ObjectType.Portal && state.FirstPortalCell != null)
            return false;

        bool doubleClick = Time.time - _lastClickTime < Delay && _lastCell == input.Cell;

        _lastClickTime = Time.time;
        _lastCell = input.Cell;

        if (!doubleClick)
            return false;

        ObjectType obj = data.GetObjectTypeAtCell(input.Cell);
        if (!IsEditable(obj))
            return false;

        OnOffColor color;
        bool active;
        bool linkedUpdated = false;

        switch (obj)
        {
            case ObjectType.Block:
                if (!data.blocks.TryGetAt(input.Cell, out var block))
                    return false;
                color = block.Color;
                active = block.ActiveWhenOn;
                break;
            case ObjectType.Switch:
                if (!data.switches.TryGetAt(input.Cell, out var sw))
                    return false;
                color = sw.Color;
                active = sw.StartActive;
                break;
            case ObjectType.Portal:
                if (!data.portals.TryGetAt(input.Cell, out var portal))
                    return false;
                color = portal.Color;
                active = portal.ActiveWhenOn;
                linkedUpdated = portal.LinkedId != Guid.Empty;
                break;
            default:
                color = OnOffColor.Blue;
                active = true;
                break;
        }

        _lastClickTime = 0f;

        // Le double-clic est confirmé : on annule tout clic de liaison de portails en attente
        // pour éviter que PortalTool ne le déclenche après coup une fois le délai écoulé.
        state.PendingPortalLinkCell = null;

        GameEventBus.Publish(new OnOpenEditingPanel(input.Cell, obj, color, active, linkedUpdated));
        return true;
    }
}