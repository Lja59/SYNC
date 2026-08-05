public readonly struct OnTryOpenScreen
{
    public readonly ScreenPanel Screen;
    public readonly LevelRuntimeData Level;
    public OnTryOpenScreen(ScreenPanel screen, LevelRuntimeData level = null)
    {
        Screen = screen;
        Level = level;
    }
}