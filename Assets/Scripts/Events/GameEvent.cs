using UnityEngine;

// ── Simple lifecycle events ──────────────────────────────────────────────────

public readonly struct OnStartGame { }
public readonly struct OnEndGame { }
public readonly struct OnEnabledPlayerMovement { }
public readonly struct OnDisabledPlayerMovement { }
public readonly struct OnAllLevelsCompleted { }

// ── Portal events ────────────────────────────────────────────────────────────

public readonly struct OnEnterPortal
{
    public Vector3 Destination { get; }
    public OnEnterPortal(Vector3 destination) => Destination = destination;
}

// ── OnOff system events ──────────────────────────────────────────────────────

public readonly struct OnOffStateChanged
{
    public OnOffColor Color { get; }
    public bool IsOn { get; }

    public OnOffStateChanged(OnOffColor color, bool isOn)
    {
        Color = color;
        IsOn = isOn;
    }
}

// ── Level lifecycle events ────────────────────────────────────────────────────

/// <summary>Fired when a level is about to start loading.</summary>
public readonly struct OnLoadLevel
{
    public LevelData Level { get; }
    public OnLoadLevel(LevelData level) => Level = level;
}

/// <summary>Fired when a level has finished loading and is ready to play.</summary>
public readonly struct OnLevelLoaded
{
    public LevelData Level { get; }
    public OnLevelLoaded(LevelData level) => Level = level;
}

/// <summary>Fired just before the current level is torn down.</summary>
public readonly struct OnLevelUnloaded
{
    public LevelData Level { get; }
    public OnLevelUnloaded(LevelData level) => Level = level;
}

/// <summary>Fired when the player reaches the goal of a level.</summary>
public readonly struct OnLevelCompleted
{
    public LevelData Level { get; }
    public float CompletionTime { get; }

    public OnLevelCompleted(LevelData level, float completionTime)
    {
        Level = level;
        CompletionTime = completionTime;
    }
}

public enum OnOffColor
{
    Red,
    Blue,
    Green,
    Purple
}