using StarsectorSystemEntities.Misc;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public sealed record MarketConditionDef(
    string Id,
    string Name,
    IReadOnlyList<string>? Tags = null,
    bool? Planetary = null,
    bool? RemoveOnDeciv = null,
    string? ScriptClass = null,
    string? Description = null,
    SpriteRef Icon = default,
    int? Order = null
) : IKeyedDef
{
    public string Key => Id;
}