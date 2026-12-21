namespace StarsectorSystemEntities.Items;

public sealed class PlanetData : EntityBase
{
    public OrbitSpec Orbit { get; set; } = new();
    public string TypeId { get; set; } = "";
    public float Radius { get; set; }
}
