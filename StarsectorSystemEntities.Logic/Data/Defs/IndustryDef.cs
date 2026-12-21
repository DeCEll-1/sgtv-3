using StarsectorSystemEntities.Misc;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public enum DisruptDangerLevel
{
    None,
    Minimal,
    Low,
    Medium,
    High,
    Extreme
}

public sealed record IndustryDef(
    string Id,
    string Name,
    float? CostMult = null,
    int? BuildTimeDays = null,
    int? Income = null,
    int? Upkeep = null,
    string? DowngradeId = null,
    string? UpgradeId = null,
    IReadOnlyList<string>? Tags = null,
    string? Data = null,
    SpriteRef Icon = default,
    string? PluginClass = null,
    string? Description = null,
    int? Order = null,
    DisruptDangerLevel? DisruptDanger = null
) : IKeyedDef
{
    public string Key => Id;
}