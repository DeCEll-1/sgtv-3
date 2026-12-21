using CsvHelper;
using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class IndustriesCsvParser : IGameDataParser
{
    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/campaign/industries.csv") ||
        normalizedVirtualPath == "industries.csv";

    public void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues)
    {
        foreach (var row in ParsingHelpers.ReadRows<IndustryCsvRow>(entry, issues))
        {
            if (ParsingHelpers.IsCommentOrBlank(row.Id)) continue;

            var def = MapRow(row);
            catalog.UpsertIndustry(def.Id, def, entry.Source, issues);
        }
    }

    private static IndustryDef MapRow(IndustryCsvRow row) =>
        new IndustryDef(
            Id: row.Id.Trim(),
            Name: row.Name.Trim(),
            CostMult: ParsingHelpers.ParseFloatOr(row.CostMult),
            BuildTimeDays: ParsingHelpers.ParseIntOr(row.BuildTime),
            Income: ParsingHelpers.ParseIntOr(row.Income),
            Upkeep: ParsingHelpers.ParseIntOr(row.Upkeep),
            DowngradeId: ParsingHelpers.NullIfBlank(row.Downgrade),
            UpgradeId: ParsingHelpers.NullIfBlank(row.Upgrade),
            Tags: ParsingHelpers.SplitTags(row.Tags),
            Data: ParsingHelpers.NullIfBlank(row.Data),
            Icon: ParsingHelpers.ParseSprite(row.Image),
            PluginClass: ParsingHelpers.NullIfBlank(row.Plugin),
            Description: ParsingHelpers.NullIfBlank(row.Desc),
            Order: ParsingHelpers.ParseIntOr(row.Order),
            DisruptDanger: ParseDanger(row.DisruptDanger)
        );

    private static DisruptDangerLevel? ParseDanger(string? raw) => raw?.ToUpperInvariant().Trim() switch
    {
        null => null,
        "NONE" => DisruptDangerLevel.None,
        "MINIMAL" => DisruptDangerLevel.Minimal,
        "LOW" => DisruptDangerLevel.Low,
        "MEDIUM" or "MED" => DisruptDangerLevel.Medium,
        "HIGH" => DisruptDangerLevel.High,
        "EXTREME" => DisruptDangerLevel.Extreme,
        _ => null
    };
}

[CsvRecord]
internal sealed partial class IndustryCsvRow
{
    [CsvColumn("id")]
    public string Id { get; set; } = "";

    [CsvColumn("name")]
    public string Name { get; set; } = "";

    [CsvColumn("cost mult", Optional = true)]
    public string CostMult { get; set; } = "";

    [CsvColumn("build time", Optional = true)]
    public string BuildTime { get; set; } = "";

    [CsvColumn("income", Optional = true)]
    public string Income { get; set; } = "";

    [CsvColumn("upkeep", Optional = true)]
    public string Upkeep { get; set; } = "";

    [CsvColumn("downgrade", Optional = true)]
    public string Downgrade { get; set; } = "";

    [CsvColumn("upgrade", Optional = true)]
    public string Upgrade { get; set; } = "";

    [CsvColumn("tags", Optional = true)]
    public string Tags { get; set; } = "";

    [CsvColumn("data", Optional = true)]
    public string Data { get; set; } = "";

    [CsvColumn("image")]
    public string Image { get; set; } = "";

    [CsvColumn("plugin", Optional = true)]
    public string Plugin { get; set; } = "";

    [CsvColumn("desc", Optional = true)]
    public string Desc { get; set; } = "";

    [CsvColumn("order")]
    public string Order { get; set; } = "";

    [CsvColumn("disruptDanger", Optional = true)]
    public string DisruptDanger { get; set; } = "";
}