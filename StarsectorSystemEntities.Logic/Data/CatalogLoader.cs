using StarsectorSystemEntities.Logic.Data.Parsers;
using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data;

public sealed record LoadResult(
    GameDataCatalog Catalog,
    IReadOnlyList<ValidationIssue> Issues
);

public sealed class CatalogLoader
{
    private readonly IReadOnlyList<IGameDataParser> _parsers;

    public CatalogLoader(IEnumerable<IGameDataParser>? parsers = null)
    {
        var jsonParser = new GameJsonParser();
        _parsers = parsers?.ToArray() ??
        [
            new IndustriesCsvParser(),
            new SubmarketsCsvParser(),
            new MarketConditionsCsvParser(),
            new PlanetGenCsvParser(),
            new PlanetConfigParser(jsonParser),
            new CustomEntityConfigParser(jsonParser)
        ];
    }

    public LoadResult Build(IEnumerable<RawDataEntry> entries)
    {
        var catalog = new GameDataCatalog();
        var issues = new List<ValidationIssue>();

        var orderedEntries = entries.OrderBy(e => e.Source.LoadOrder);

        foreach (var entry in orderedEntries)
        {
            var normalizedPath = NormalizePath(entry.VirtualPath);

            var parser = _parsers.FirstOrDefault(p => p.CanParse(normalizedPath));
            if (parser is null)
                continue;

            try
            {
                parser.Parse(entry, catalog, issues);
            }
            catch (Exception ex)
            {
                issues.Add(new ValidationIssue(
                    Severity.Error,
                    entry.VirtualPath,
                    $"Unhandled parser failure in {parser.GetType().Name} for '{entry.Source.Name}': {ex.Message}",
                    ex));
            }
        }

        return new LoadResult(catalog, issues);
    }

    private static string NormalizePath(string path) =>
        (path ?? string.Empty).Replace('\\', '/').TrimStart('/').ToLowerInvariant();
}