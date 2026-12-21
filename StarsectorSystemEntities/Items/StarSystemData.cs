namespace StarsectorSystemEntities.Items;

public sealed class StarSystemData : EntityBase
{
    public float X { get; set; }
    public float Y { get; set; }
    // this can *only* be file name
    public string BackgroundTexture { get; set; } = "";
    public float MinHyperspaceRadius { get; set; }

    public bool AutoGenerateEntrancesAtGasGiants { get; set; }
    public bool AutoGenerateFringeJumpPoint { get; set; }
    public bool GeneratePlanetConditions { get; set; }

    public List<StarData> Stars { get; init; } = [];
    public List<PlanetData> Planets { get; init; } = [];
    public List<AsteroidBeltData> AsteroidBelts { get; init; } = [];
    public List<RingBandData> RingBands { get; init; } = [];
    public List<MarketData> Markets { get; init; } = [];
    public List<SectorEntityTokenData> EntityTokens { get; init; } = [];
}
