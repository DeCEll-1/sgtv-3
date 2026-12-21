using CsvHelper;
using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class MarketConditionsCsvParser : IGameDataParser
{
    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/campaign/market_conditions.csv") ||
        normalizedVirtualPath == "market_conditions.csv";

    public void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues)
    {
        foreach (var row in ParsingHelpers.ReadRows<MarketConditionCsvRow>(entry, issues))
        {
            if (ParsingHelpers.IsCommentOrBlank(row.Name))
                continue;

            var def = MapRow(row);
            catalog.UpsertMarketCondition(def.Id, def, entry.Source, issues);
        }
    }

    private static MarketConditionDef MapRow(MarketConditionCsvRow row) =>
        new(
            Id: row.Id.Trim(),
            Name: row.Name.Trim(),
            Tags: ParsingHelpers.SplitTags(row.Tags),
            Planetary: ParsingHelpers.ParseBoolOr(row.Planetary),
            RemoveOnDeciv: ParsingHelpers.ParseBoolOr(row.DecivRemove),
            ScriptClass: ParsingHelpers.NullIfBlank(row.Script),
            Description: ParsingHelpers.NullIfBlank(row.Desc),
            Icon: ParsingHelpers.ParseSprite(row.Icon),
            Order: ParsingHelpers.ParseIntOr(row.Order)
        );
}

[CsvRecord]
internal sealed partial class MarketConditionCsvRow
{
    [CsvColumn("name")]
    public string Name { get; set; } = "";

    [CsvColumn("id")]
    public string Id { get; set; } = "";

    [CsvColumn("tags", Optional = true)]
    public string Tags { get; set; } = "";

    [CsvColumn("planetary", Optional = true)]
    public string Planetary { get; set; } = "";

    [CsvColumn("decivRemove", Optional = true)]
    public string DecivRemove { get; set; } = "";

    [CsvColumn("script", Optional = true)]
    public string Script { get; set; } = "";

    [CsvColumn("desc", Optional = true)]
    public string Desc { get; set; } = "";

    [CsvColumn("icon", Optional = true)]
    public string Icon { get; set; } = "";

    [CsvColumn("order", Optional = true)]
    public string Order { get; set; } = "";
}