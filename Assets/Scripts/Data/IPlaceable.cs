using System;
public interface IPlaceable
{
    Guid Id { get; }
    TilePosition Position { get; }
}