namespace StarsectorSystemEntities.Items;

public sealed class MarketData : EntityBase
{
    public string FactionId { get; set; } = "";
    public string PrimaryEntityId { get; set; } = "";
    public byte Size { get; set; }
    public List<string> ConnectedEntities { get; init; } = [];
    public List<string> MarketConditions { get; init; } = [];
    public List<string> Submarkets { get; init; } = [];
    public List<string> Industries { get; init; } = [];
    public bool WithJunkAndChatter { get; set; }
    public bool PirateMode { get; set; }
}