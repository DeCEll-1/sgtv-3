using CsvHelper;
using StarsectorSystemEntities.Logic.Validation;
using StarsectorSystemEntities.Misc;
using System.Globalization;
using System.Numerics;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

internal static class ParsingHelpers
{
    private static CsvReaderOptions CreateConfig() => new CsvReaderOptions()
    {
        MissingField = CsvMissingFieldHandling.ReturnEmpty,
    };

    public static IEnumerable<TRow> ReadRows<TRow>(RawDataEntry entry, List<ValidationIssue> issues)
        where TRow : class
    {
        using StreamReader sr = new StreamReader(entry.Content);
        using CsvReader reader = CsvReader.Create(sr, CreateConfig());
        IEnumerable<TRow> numerable = reader.GetRecords<TRow>();
        using IEnumerator<TRow> enumerator = numerable.GetEnumerator();

        while (true)
        {
            try
            {
                if (!enumerator.MoveNext())
                    yield break;
            }
            catch (Exception ex)
            {
                issues.Add(
                    new ValidationIssue(
                        Severity.Error,
                        entry.VirtualPath,
                        $"Failed reading '{typeof(TRow).Name}' from '{entry.Source.Name}': {ex.Message}",
                        ex
                    )
                );
                yield break;
            }

            yield return enumerator.Current;
        }
    }

    public static bool IsCommentOrBlank(string? id) =>
        string.IsNullOrWhiteSpace(id) || id.TrimStart().StartsWith('#');

    public static IReadOnlyList<string> SplitTags(string? raw, char delim = ',') =>
        string.IsNullOrWhiteSpace(raw)
            ? []
            : raw.Split(delim, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static SpriteRef ParseSprite(string? sprite, SpriteRef fallback = default) =>
        string.IsNullOrWhiteSpace(sprite?.Trim()) ? fallback : SpriteRef.FromFilename(sprite.Trim());

    public static float ParseFloatOr(string? raw, float fallback = 0f) =>
        float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    public static int ParseIntOr(string? raw, int fallback = 0) =>
    int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    public static bool ParseBoolOr(string? raw, bool fallback = false)
    {
        if (string.IsNullOrWhiteSpace(raw)) return fallback;
        var s = raw.Trim();
        if (s.Equals("true", StringComparison.OrdinalIgnoreCase))
            return true;
        if (s.Equals("false", StringComparison.OrdinalIgnoreCase))
            return false;
        return fallback;
    }

    public static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value?.Trim()) ? null : value.Trim();

    public static SSEColor? ToColor(int[]? rgba)
    {
        if (rgba is null)
            return null;

        rgba = [rgba[0], rgba[1], rgba[2], rgba.Length > 3 ? rgba[3] : 255];

        foreach (var i in rgba)
            if (i is < 0 or > 255)
                return null;

        return new SSEColor((byte)rgba[0], (byte)rgba[1], (byte)rgba[2], (byte)rgba[3]);
    }

    public static Vector3? ToVector3(float[]? xyz)
    {
        if (xyz is null)
            return null;

        if (xyz.Length < 3)
            return null;

        return new Vector3(xyz[0], xyz[1], xyz[2]);
    }

}