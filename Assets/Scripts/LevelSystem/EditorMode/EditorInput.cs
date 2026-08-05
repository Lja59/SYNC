public readonly struct EditorInput
{
    public TilePosition Cell { get; }

    public bool LeftPressed { get; }
    public bool RightPressed { get; }

    public bool LeftHeld { get; }
    public bool RightHeld { get; }

    public bool HasPressed => LeftPressed || RightPressed;
    public bool HasHeld => LeftHeld || RightHeld;

    public EditorInput(TilePosition cell, bool leftPressed, bool rightPressed, bool leftHeld, bool rightHeld)
    {
        Cell = cell;
        LeftPressed = leftPressed;
        RightPressed = rightPressed;
        LeftHeld = leftHeld;
        RightHeld = rightHeld;
    }
}