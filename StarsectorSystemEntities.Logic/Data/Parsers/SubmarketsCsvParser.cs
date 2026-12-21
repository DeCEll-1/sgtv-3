using CsvHelper;
using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class SubmarketsCsvParser : IGameDataParser
{
    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/campaign/submarkets.csv") ||
        normalizedVirtualPath == "submarkets.csv";

    public void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues)
    {
        foreach (var row in ParsingHelpers.ReadRows<SubmarketCsvRow>(entry, issues))
        {
            if (ParsingHelpers.IsCommentOrBlank(row.Id))
                continue;

            var def = MapRow(row);
            catalog.UpsertSubmarket(def.Id, def, entry.Source, issues);
        }
    }

    private static SubmarketDef MapRow(SubmarketCsvRow row) =>
        new(
            Id: row.Id.Trim(),
            Name: row.Name.Trim(),
            FactionId: ParsingHelpers.NullIfBlank(row.Faction),
            Description: ParsingHelpers.NullIfBlank(row.Desc),
            PluginClass: ParsingHelpers.NullIfBlank(row.Script),
            Icon: ParsingHelpers.ParseSprite(row.Icon),
            Order: ParsingHelpers.ParseIntOr(row.Order)
        );
}

[CsvRecord]
internal sealed partial class SubmarketCsvRow
{
    [CsvColumn("id")]
    public string Id { get; set; } = "";

    [CsvColumn("name")]
    public string Name { get; set; } = "";

    [CsvColumn("faction", Optional = true)]
    public string Faction { get; set; } = "";

    [CsvColumn("desc", Optional = true)]
    public string Desc { get; set; } = "";

    [CsvColumn("script", Optional = true)]
    public string Script { get; set; } = "";

    [CsvColumn("icon", Optional = true)]
    public string Icon { get; set; } = "";

    [CsvColumn("order", Optional = true)]
    public string Order { get; set; } = "";
}