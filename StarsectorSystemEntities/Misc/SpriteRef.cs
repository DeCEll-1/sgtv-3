namespace StarsectorSystemEntities.Misc;

public enum SpriteLookupKind
{
    None,
    CategoryKey,
    Filename
}

public readonly record struct SpriteRef(
    SpriteLookupKind Kind,
    string Primary,     // category for CategoryKey, filename for Filename
    string Secondary = "" // key for CategoryKey
)
{
    public static readonly SpriteRef None = default;

    public bool IsEmpty => Kind switch
    {
        SpriteLookupKind.None => true,
        SpriteLookupKind.Filename => string.IsNullOrWhiteSpace(Primary),
        SpriteLookupKind.CategoryKey => string.IsNullOrWhiteSpace(Primary) || string.IsNullOrWhiteSpace(Secondary),
        _ => true
    };

    public static SpriteRef FromCategoryKey(string category, string key) =>
        new(SpriteLookupKind.CategoryKey, category, key);

    public static SpriteRef FromFilename(string filename) =>
        new(SpriteLookupKind.Filename, filename);

    public string Category => Kind == SpriteLookupKind.CategoryKey ? Primary : "";
    public string Key => Kind == SpriteLookupKind.CategoryKey ? Secondary : "";
    public string Filename => Kind == SpriteLookupKind.Filename ? Primary : "";
}