namespace StarsectorSystemEntities.Logic.Data;

public sealed record RawDataEntry(DataSourceInfo Source, string VirtualPath, Stream Content);
public sealed record DataSourceInfo(string Name, int LoadOrder);
