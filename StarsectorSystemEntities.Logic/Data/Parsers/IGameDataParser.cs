using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public interface IGameDataParser
{
    bool CanParse(string normalizedVirtualPath);
    void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues);
}