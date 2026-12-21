using StarsectorSystemEntities.Misc;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public sealed record SubmarketDef(
    string Id,
    string Name,
    string? FactionId = null,
    string? Description = null,
    string? PluginClass = null,
    SpriteRef Icon = default,
    int? Order = null
) : IKeyedDef
{
    public string Key => Id;
}