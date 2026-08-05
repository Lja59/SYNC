using System;
public class BlockDtoData
{
    public Guid Id { get; set; }
    public string Position { get; set; }
    public OnOffColor Color { get; set; }
    public bool ActiveWhenOn { get; set; }
}