namespace StarsectorSystemEntities.Items;

public sealed class StarData : EntityBase
{
    public OrbitSpec Orbit { get; set; } = new();
    public string TypeId { get; set; } = "";
    public float Radius { get; set; }
    public float CoronaSize { get; set; }
    public float WindBurnLevel { get; set; } = -1f;
    public float FlareProbability { get; set; } = -1f;
    public float CrLossMult { get; set; } = -1f;
}