using CsvHelper;
using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;
using System.Globalization;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class PlanetGenCsvParser : IGameDataParser
{
    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/campaign/procgen/planet_gen_data.csv") ||
        normalizedVirtualPath.EndsWith("planet_gen_data.csv");

    public void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues)
    {
        foreach (var row in ParsingHelpers.ReadRows<PlanetGenCsvRow>(entry, issues))
        {
            var id = ParsingHelpers.NullIfBlank(row.Id);
            var category = ParsingHelpers.NullIfBlank(row.Category);

            if (ParsingHelpers.IsCommentOrBlank(id))
                continue;

            if (ParsingHelpers.NullIfBlank(category) is null)
                continue;

            var kind = ParseKind(row.Type);

            var def = MapRow(id, category!, kind, row);
            issues.AddRange(def.Validate());
            catalog.UpsertPlanetGen(def.Key, def, entry.Source, issues);
        }
    }

    private static PlanetGenDef MapRow(
        string? id,
        string category,
        PlanetGenEntryKind kind,
        PlanetGenCsvRow row)
    {
        var weights = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

        AddWeight(weights, "YOUNG", row.Young);
        AddWeight(weights, "AVERAGE", row.Average);
        AddWeight(weights, "OLD", row.Old);
        AddWeight(weights, "star_orange_giant", row.StarOrangeGiant);
        AddWeight(weights, "star_red_giant", row.StarRedGiant);
        AddWeight(weights, "star_red_supergiant", row.StarRedSupergiant);
        AddWeight(weights, "star_red_dwarf", row.StarRedDwarf);
        AddWeight(weights, "star_orange", row.StarOrange);
        AddWeight(weights, "star_yellow", row.StarYellow);
        AddWeight(weights, "star_browndwarf", row.StarBrownDwarf);
        AddWeight(weights, "star_white", row.StarWhite);
        AddWeight(weights, "star_blue_giant", row.StarBlueGiant);
        AddWeight(weights, "star_blue_supergiant", row.StarBlueSupergiant);
        AddWeight(weights, "star_neutron", row.StarNeutron);
        AddWeight(weights, "black_hole", row.BlackHole);
        AddWeight(weights, "binary", row.Binary);
        AddWeight(weights, "trinary", row.Trinary);
        AddWeight(weights, "cat_giant", row.CatGiant);
        AddWeight(weights, "cat_frozen", row.CatFrozen);
        AddWeight(weights, "cat_cryovolcanic", row.CatCryovolcanic);
        AddWeight(weights, "cat_hab1", row.CatHab1);
        AddWeight(weights, "cat_hab2", row.CatHab2);
        AddWeight(weights, "cat_hab3", row.CatHab3);
        AddWeight(weights, "cat_hab4", row.CatHab4);
        AddWeight(weights, "cat_hab5", row.CatHab5);
        AddWeight(weights, "cat_barren", row.CatBarren);
        AddWeight(weights, "cat_toxic", row.CatToxic);
        AddWeight(weights, "lagrange", row.Lagrange);
        AddWeight(weights, "in_asteroids", row.InAsteroids);
        AddWeight(weights, "is_moon", row.IsMoon);

        return new PlanetGenDef(
            Key: kind is PlanetGenEntryKind.Category ? category : id!,
            Id: id,
            Kind: kind,
            Category: category,
            Frequency: ParsingHelpers.ParseFloatOr(row.Frequency),
            HabOffsetMin: ParsingHelpers.ParseFloatOr(row.HabOffsetMin),
            HabOffsetMax: ParsingHelpers.ParseFloatOr(row.HabOffsetMax),
            HabOffsetYoung: ParsingHelpers.ParseFloatOr(row.HabOffsetYoung),
            HabOffsetAverage: ParsingHelpers.ParseFloatOr(row.HabOffsetAverage),
            HabOffsetOld: ParsingHelpers.ParseFloatOr(row.HabOffsetOld),
            Tags: ParsingHelpers.SplitTags(row.Tags),
            ProbOrbits: ParsingHelpers.ParseFloatOr(row.ProbOrbits),
            MinOrbits: ParsingHelpers.ParseIntOr(row.MinOrbits),
            MaxOrbits: ParsingHelpers.ParseIntOr(row.MaxOrbits),
            MinRadius: ParsingHelpers.ParseFloatOr(row.MinRadius),
            MaxRadius: ParsingHelpers.ParseFloatOr(row.MaxRadius),
            MinColor: ParseSpaceColor(row.MinColor),
            MaxColor: ParseSpaceColor(row.MaxColor),
            Weights: weights
        );
    }

    private static PlanetGenEntryKind ParseKind(string? raw) => raw?.Trim().ToUpperInvariant() switch
    {
        "CATEGORY" => PlanetGenEntryKind.Category,
        "TERRAIN" => PlanetGenEntryKind.Terrain,
        "PLANET" => PlanetGenEntryKind.Planet,
        _ => throw new NotImplementedException(),
    };

    private static void AddWeight(Dictionary<string, float> weights, string name, string? raw)
    {
        var parsed = ParsingHelpers.ParseFloatOr(raw, -1);
        if (parsed is not -1)
            weights[name] = parsed;
    }

    private static SSEColor? ParseSpaceColor(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var parts = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length < 3)
            return null;

        if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var r) ||
            !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var g) ||
            !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b))
            return null;

        var a = 255;
        if (parts.Length >= 4 && int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedA))
            a = parsedA;

        return new SSEColor(r, g, b, a);
    }
}

[CsvRecord]
internal sealed partial class PlanetGenCsvRow
{
    [CsvColumn("id", Optional = true)] public string Id { get; set; } = "";
    [CsvColumn("type", Optional = true)] public string Type { get; set; } = "";
    [CsvColumn("category", Optional = true)] public string Category { get; set; } = "";
    [CsvColumn("frequency", Optional = true)] public string Frequency { get; set; } = "";
    [CsvColumn("habOffsetMin", Optional = true)] public string HabOffsetMin { get; set; } = "";
    [CsvColumn("habOffsetMax", Optional = true)] public string HabOffsetMax { get; set; } = "";
    [CsvColumn("habOffsetYOUNG", Optional = true)] public string HabOffsetYoung { get; set; } = "";
    [CsvColumn("habOffsetAVERAGE", Optional = true)] public string HabOffsetAverage { get; set; } = "";
    [CsvColumn("habOffsetOLD", Optional = true)] public string HabOffsetOld { get; set; } = "";
    [CsvColumn("tags", Optional = true)] public string Tags { get; set; } = "";
    [CsvColumn("probOrbits", Optional = true)] public string ProbOrbits { get; set; } = "";
    [CsvColumn("minOrbits", Optional = true)] public string MinOrbits { get; set; } = "";
    [CsvColumn("maxOrbits", Optional = true)] public string MaxOrbits { get; set; } = "";
    [CsvColumn("minRadius", Optional = true)] public string MinRadius { get; set; } = "";
    [CsvColumn("maxRadius", Optional = true)] public string MaxRadius { get; set; } = "";
    [CsvColumn("minColor", Optional = true)] public string MinColor { get; set; } = "";
    [CsvColumn("maxColor", Optional = true)] public string MaxColor { get; set; } = "";
    [CsvColumn("YOUNG", Optional = true)] public string Young { get; set; } = "";
    [CsvColumn("AVERAGE", Optional = true)] public string Average { get; set; } = "";
    [CsvColumn("OLD", Optional = true)] public string Old { get; set; } = "";
    [CsvColumn("star_orange_giant", Optional = true)] public string StarOrangeGiant { get; set; } = "";
    [CsvColumn("star_red_giant", Optional = true)] public string StarRedGiant { get; set; } = "";
    [CsvColumn("star_red_supergiant", Optional = true)] public string StarRedSupergiant { get; set; } = "";
    [CsvColumn("star_red_dwarf", Optional = true)] public string StarRedDwarf { get; set; } = "";
    [CsvColumn("star_orange", Optional = true)] public string StarOrange { get; set; } = "";
    [CsvColumn("star_yellow", Optional = true)] public string StarYellow { get; set; } = "";
    [CsvColumn("star_browndwarf", Optional = true)] public string StarBrownDwarf { get; set; } = "";
    [CsvColumn("star_white", Optional = true)] public string StarWhite { get; set; } = "";
    [CsvColumn("star_blue_giant", Optional = true)] public string StarBlueGiant { get; set; } = "";
    [CsvColumn("star_blue_supergiant", Optional = true)] public string StarBlueSupergiant { get; set; } = "";
    [CsvColumn("star_neutron", Optional = true)] public string StarNeutron { get; set; } = "";
    [CsvColumn("black_hole", Optional = true)] public string BlackHole { get; set; } = "";
    [CsvColumn("binary", Optional = true)] public string Binary { get; set; } = "";
    [CsvColumn("trinary", Optional = true)] public string Trinary { get; set; } = "";
    [CsvColumn("cat_giant", Optional = true)] public string CatGiant { get; set; } = "";
    [CsvColumn("cat_frozen", Optional = true)] public string CatFrozen { get; set; } = "";
    [CsvColumn("cat_cryovolcanic", Optional = true)] public string CatCryovolcanic { get; set; } = "";
    [CsvColumn("cat_hab1", Optional = true)] public string CatHab1 { get; set; } = "";
    [CsvColumn("cat_hab2", Optional = true)] public string CatHab2 { get; set; } = "";
    [CsvColumn("cat_hab3", Optional = true)] public string CatHab3 { get; set; } = "";
    [CsvColumn("cat_hab4", Optional = true)] public string CatHab4 { get; set; } = "";
    [CsvColumn("cat_hab5", Optional = true)] public string CatHab5 { get; set; } = "";
    [CsvColumn("cat_barren", Optional = true)] public string CatBarren { get; set; } = "";
    [CsvColumn("cat_toxic", Optional = true)] public string CatToxic { get; set; } = "";
    [CsvColumn("lagrange", Optional = true)] public string Lagrange { get; set; } = "";
    [CsvColumn("in_asteroids", Optional = true)] public string InAsteroids { get; set; } = "";
    [CsvColumn("is_moon", Optional = true)] public string IsMoon { get; set; } = "";
}