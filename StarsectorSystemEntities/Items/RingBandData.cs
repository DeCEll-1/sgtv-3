using StarsectorSystemEntities.Misc;

namespace StarsectorSystemEntities.Items;

public sealed class RingBandData : EntityBase
{
    public string FocusId { get; set; } = "";
    public SpriteRef Texture { get; set; } = SpriteRef.FromCategoryKey("misc", "");
    public float BandWidthInTexture { get; set; }
    public int BandIndex { get; set; } = 1;
    public SSEColor Color { get; set; } = SSEColor.White;
    public float BandWidthInEngine { get; set; }
    public float MiddleRadius { get; set; }
    public float OrbitDays { get; set; }
    public string TerrainId { get; set; } = "";
}
