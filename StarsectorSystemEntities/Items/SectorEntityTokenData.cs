namespace StarsectorSystemEntities.Items;

public sealed class SectorEntityTokenData : EntityBase
{
    public string CustomEntityType { get; set; } = "";
    public string FactionId { get; set; } = "";
    public OrbitSpec Orbit { get; set; } = new();
}