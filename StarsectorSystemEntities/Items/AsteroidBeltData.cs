namespace StarsectorSystemEntities.Items;

public sealed class AsteroidBeltData : EntityBase
{
    public string FocusId { get; set; } = "";
    public int AsteroidCount { get; set; }
    public float OrbitRadius { get; set; }
    public float Width { get; set; }
    public float MinOrbitDays { get; set; }
    public float MaxOrbitDays { get; set; }
    public string TerrainId { get; set; } = "";
}