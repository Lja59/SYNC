using System;
public readonly struct TilePosition : IEquatable<TilePosition>
{
    public int X { get; }
    public int Y { get; }
    public TilePosition(int x, int y)
    {
        X = x;
        Y = y;
    }
    public override string ToString() => $"{X},{Y}";

    public bool Equals(TilePosition other) => X == other.X && Y == other.Y;
    public override bool Equals(object obj) => obj is TilePosition other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y);

    public static bool operator ==(TilePosition a, TilePosition b) => a.Equals(b);
    public static bool operator !=(TilePosition a, TilePosition b) => !a.Equals(b);
    public static TilePosition operator +(TilePosition a, TilePosition b) => new(a.X + b.X, a.Y + b.Y);
    public static TilePosition operator -(TilePosition a, TilePosition b) => new(a.X - b.X, a.Y - b.Y);

    public static TilePosition FromString(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            throw new ArgumentException("TilePosition string cannot be null or empty", nameof(s));

        var parts = s.Split(',');
        if (parts.Length != 2
            || !int.TryParse(parts[0].Trim(), out int x)
            || !int.TryParse(parts[1].Trim(), out int y))
        {
            throw new FormatException($"Invalid TilePosition format: '{s}'. Expected format 'X,Y'.");
        }

        return new TilePosition(x, y);
    }
}