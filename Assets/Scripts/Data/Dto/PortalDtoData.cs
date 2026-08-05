using System;
public class PortalDtoData
{
    public Guid Id { get; set; }
    public Guid LinkedId { get; set; }
    public string Position { get; set; }
    public OnOffColor Color { get; set; }
    public bool ActiveWhenOn { get; set; }
}