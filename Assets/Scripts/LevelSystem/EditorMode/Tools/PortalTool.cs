using System;
using UnityEngine;

public sealed class PortalTool : IEditorTool
{
    public int Priority => 80;
    private const float DoubleClickDelay = 0.25f;

    public bool Handle(EditorInput input, EditorState state, LevelRuntimeData data)
    {
        if (state.CurrentTool != ObjectType.Portal)
        {
            state.PendingPortalLinkCell = null;
            return false;
        }

        if (input.RightHeld)
        {
            if (state.SuppressEraseCell.HasValue && state.SuppressEraseCell.Value == input.Cell)
                return false; // déjà unlink cette frame de maintien, plus besoin de Reload

            if (data.portals.TryGetAt(input.Cell, out var rightClicked) && rightClicked.LinkedId != Guid.Empty)
            {
                data.portals.UnlinkPortal(rightClicked.Id);
                GameEventBus.Publish(new OnPortalHintChanged(PortalHint.Unlinked));
                state.SuppressEraseCell = input.Cell;
                return true; // Reload une seule fois
            }

            state.SuppressEraseCell = null;
        }
        else
        {
            state.SuppressEraseCell = null;
        }

        if (state.FirstPortalCell != null && data.portals.IsEmptyAtPosition(state.FirstPortalCell.Value))
        {
            state.FirstPortalCell = null;
            GameEventBus.Publish(new OnPortalHintChanged(PortalHint.SelectFirstPortal));
        }

        if (state.PendingPortalLinkCell.HasValue && Time.time - state.PendingPortalLinkTime >= DoubleClickDelay)
        {
            TilePosition pendingCell = state.PendingPortalLinkCell.Value;
            state.PendingPortalLinkCell = null;

            if (!data.portals.IsEmptyAtPosition(pendingCell))
                return ResolveLink(pendingCell, state, data);
        }

        if (!input.LeftPressed)
            return false;

        if (data.portals.IsEmptyAtPosition(input.Cell))
        {
            state.PendingPortalLinkCell = null;
            return false;
        }

        if (state.FirstPortalCell != null)
        {
            state.PendingPortalLinkCell = null;
            return ResolveLink(input.Cell, state, data);
        }

        if (state.PendingPortalLinkCell.HasValue && state.PendingPortalLinkCell.Value == input.Cell)
        {
            state.PendingPortalLinkCell = null;
            return false;
        }

        state.PendingPortalLinkCell = input.Cell;
        state.PendingPortalLinkTime = Time.time;
        return false;
    }

    private bool ResolveLink(TilePosition cell, EditorState state, LevelRuntimeData data)
    {
        if (state.FirstPortalCell == null)
        {
            state.FirstPortalCell = cell;
            GameEventBus.Publish(new OnPortalHintChanged(PortalHint.SelectSecondPortal));
            return true;
        }

        if (state.FirstPortalCell.Value == cell)
        {
            state.FirstPortalCell = null;
            GameEventBus.Publish(new OnPortalHintChanged(PortalHint.SelectFirstPortal));
            return true;
        }

        bool linked = data.LinkPortals(state.FirstPortalCell.Value, cell);
        PortalHint resultHint = PortalHint.None;

        if (!linked && data.portals.TryGetAt(state.FirstPortalCell.Value, out var a) && data.portals.TryGetAt(cell, out var b))
        {
            if (a.Color != b.Color)
                resultHint = PortalHint.ErrorColorMismatch;
            else if (a.ActiveWhenOn != b.ActiveWhenOn)
                resultHint = PortalHint.ErrorStateMismatch;
            else
                resultHint = PortalHint.Error;
        }

        state.FirstPortalCell = null;
        GameEventBus.Publish(new OnPortalHintChanged(resultHint));
        return linked;
    }
}