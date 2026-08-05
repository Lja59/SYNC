using UnityEngine;
public readonly struct OnEnterPortal
{
    public readonly Vector3 Destination;
    public OnEnterPortal(Vector3 destination) => Destination = destination;
}
public readonly struct OnOffStateChanged
{
    public readonly OnOffColor Color;
    public readonly bool IsOn;

    public OnOffStateChanged(OnOffColor color, bool isOn)
    {
        Color = color;
        IsOn = isOn;
    }
}
public readonly struct OnLevelCompleted { }