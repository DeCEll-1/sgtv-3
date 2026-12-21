namespace StarsectorSystemEntities;

public abstract class EntityBase
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public Guid Guid { get; init; } = Guid.NewGuid();
    public Dictionary<string, string> Tags { get; init; } = [];
}