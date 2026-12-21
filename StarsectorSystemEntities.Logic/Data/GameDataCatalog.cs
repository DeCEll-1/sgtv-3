using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data;

public sealed record CatalogEntry<T>(T Value, DataSourceInfo Source);

public sealed class GameDataCatalog
{
    #region fields
    private readonly Dictionary<string, CatalogEntry<IndustryDef>> _industries =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, CatalogEntry<SubmarketDef>> _submarkets =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, CatalogEntry<MarketConditionDef>> _marketConditions =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, CatalogEntry<PlanetGenDef>> _planetGenData =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, CatalogEntry<PlanetConfigDef>> _planetConfigs =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, CatalogEntry<CustomEntityConfigDef>> _customEntities =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, CatalogEntry<IndustryDef>> Industries => _industries;
    public IReadOnlyDictionary<string, CatalogEntry<SubmarketDef>> Submarkets => _submarkets;
    public IReadOnlyDictionary<string, CatalogEntry<MarketConditionDef>> MarketConditions => _marketConditions;
    public IReadOnlyDictionary<string, CatalogEntry<PlanetGenDef>> PlanetGenData => _planetGenData;
    public IReadOnlyDictionary<string, CatalogEntry<PlanetConfigDef>> PlanetConfigs => _planetConfigs;
    public IReadOnlyDictionary<string, CatalogEntry<CustomEntityConfigDef>> CustomEntities => _customEntities;
    #endregion

    #region gets
    public bool TryGetIndustry(string id, out IndustryDef value) => TryGet(_industries, id, out value);
    public bool TryGetSubmarket(string id, out SubmarketDef value) => TryGet(_submarkets, id, out value);
    public bool TryGetMarketCondition(string id, out MarketConditionDef value) => TryGet(_marketConditions, id, out value);
    public bool TryGetPlanetGen(string id, out PlanetGenDef value) => TryGet(_planetGenData, id, out value);
    public bool TryGetPlanetConfig(string id, out PlanetConfigDef value) => TryGet(_planetConfigs, id, out value);
    public bool TryGetCustomEntity(string id, out CustomEntityConfigDef value) => TryGet(_customEntities, id, out value);
    #endregion

    #region upserts
    public void UpsertIndustry(string id, IndustryDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_industries, "Industry", id, value, source, issues);

    public void UpsertSubmarket(string id, SubmarketDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_submarkets, "Submarket", id, value, source, issues);

    public void UpsertMarketCondition(string id, MarketConditionDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_marketConditions, "MarketCondition", id, value, source, issues);

    public void UpsertPlanetGen(string id, PlanetGenDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_planetGenData, "PlanetGen", id, value, source, issues);

    public void UpsertPlanetConfig(string id, PlanetConfigDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_planetConfigs, "PlanetConfig", id, value, source, issues);

    public void UpsertCustomEntity(string id, CustomEntityConfigDef value, DataSourceInfo source, ICollection<ValidationIssue>? issues = null) =>
        Upsert(_customEntities, "CustomEntity", id, value, source, issues);
    #endregion

    private static bool TryGet<T>(
        Dictionary<string, CatalogEntry<T>> map,
        string id,
        out T value)
    {
        if (!string.IsNullOrWhiteSpace(id) && map.TryGetValue(id, out var entry))
        {
            value = entry.Value;
            return true;
        }

        value = default!;
        return false;
    }

    private static void Upsert<T>(
        Dictionary<string, CatalogEntry<T>> map,
        string kind,
        string id,
        T value,
        DataSourceInfo source,
        ICollection<ValidationIssue>? issues)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            issues?.Add(new ValidationIssue(
                Severity.Warning,
                kind,
                $"Skipped {kind} entry with empty ID from '{source.Name}'."));
            return;
        }

        if (map.TryGetValue(id, out var existing))
        {
            issues?.Add(new ValidationIssue(
                Severity.Info,
                id,
                $"{kind} '{id}' from '{source.Name}' (order {source.LoadOrder}) overrode '{existing.Source.Name}' (order {existing.Source.LoadOrder})."));
        }

        map[id] = new CatalogEntry<T>(value, source);
    }
}