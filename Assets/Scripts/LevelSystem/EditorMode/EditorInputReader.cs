public static class EditorInputReader
{
    public static EditorInput Read()
    {
        var mouse = InputManager.MousePos;
        if (mouse == null)
            return new EditorInput(new TilePosition(0, 0), false, false, false, false);

        if (IsPointerOverUI())
            return new EditorInput(new TilePosition(), false, false, false, false);

        return new EditorInput(mouse.Value, InputManager.LeftPressed, InputManager.RightPressed, InputManager.LeftHeld, InputManager.RightHeld);
    }
    private static bool IsPointerOverUI()
    {
        return LevelEditor.IsMouseOverUI;
    }
}