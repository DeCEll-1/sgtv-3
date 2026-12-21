using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed partial class GameJsonParser
{
    private static readonly JsonSerializerOptions DefaultSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public T Parse<T>(string rawJson, JsonSerializerOptions? options = null)
    {
        var node = Parse(rawJson);
        return DeserializeNode<T>(node, options);
    }

    public T ParseObject<T>(string rawJson, JsonSerializerOptions? options = null)
    {
        var obj = ParseObject(rawJson);
        return DeserializeNode<T>(obj, options);
    }

    public T[] ParseArray<T>(string rawJson, JsonSerializerOptions? options = null)
    {
        var arr = ParseArray(rawJson);
        return DeserializeNode<T[]>(arr, options);
    }

    private static T DeserializeNode<T>(JsonNode node, JsonSerializerOptions? options)
    {
        var effectiveOptions = options ?? DefaultSerializerOptions;
        return node.Deserialize<T>(effectiveOptions)
            ?? throw new FormatException($"Deserialized JSON to null for {typeof(T).Name}.");
    }

    private static readonly JsonDocumentOptions LenientDocumentOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public JsonNode Parse(string rawJson)
    {
        ArgumentNullException.ThrowIfNull(rawJson);

        var cleaned = NormalizeToJson(rawJson);
        var rootJson = ExtractOutermostValue(cleaned);

        return JsonNode.Parse(rootJson, documentOptions: LenientDocumentOptions)
            ?? throw new FormatException("Parsed JSON root was null.");
    }
    public JsonObject ParseObject(string rawJson)
    {
        var node = Parse(rawJson);
        return node as JsonObject
            ?? throw new FormatException($"Expected JSON object root, got {node.GetValueKind()}.");
    }

    public JsonArray ParseArray(string rawJson)
    {
        var node = Parse(rawJson);
        return node as JsonArray
            ?? throw new FormatException($"Expected JSON array root, got {node.GetValueKind()}.");
    }

    public static string NormalizeToJson(string raw)
    {
        var text = RemoveHashComments(raw);
        text = FloatSuffixRegex().Replace(text, "$1");
        text = text.Replace(';', ',');

        // fixup_json_1: bare uppercase/digit tokens before delimiters -> quoted
        //text = UpperTokenDelimiterRegex().Replace(text, m => QuoteTokens(m.Value));

        // fixup_json_2: unquoted items inside [...] arrays
        text = ArrayItemsRegex().Replace(text, m =>
        {
            var prefix = m.Groups[1].Value;
            var content = m.Groups[2].Value;
            if (string.IsNullOrEmpty(content))
                return prefix;
            var parts = content.Split(',');
            var quoted = new List<string>(parts.Length);

            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (trimmed.Length == 0)
                    continue;

                quoted.Add(trimmed.StartsWith('"') ? trimmed : $"\"{trimmed}\"");
            }

            return prefix + string.Join(", ", quoted);
        });

        // fixup_json_3: "key": bare_identifier -> "key":"bare_identifier"
        text = PropertyBareValueRegex().Replace(text, "$1\"$2\"");

        // fixup_json_4: trailing commas before } or ]
        text = TrailingCommaRegex().Replace(text, "\n");

        // fixup_json_5: remaining bare uppercase tokens before , or ]
        text = UpperTokenEndRegex().Replace(text, m => QuoteTokens(m.Value));

        return text;
    }

    public static string RemoveHashComments(string text)
    {
        var sb = new StringBuilder(text.Length);
        var inString = false;
        var escaped = false;
        var len = text.Length;
        var i = 0;

        while (i < len)
        {
            var ch = text[i];

            if (inString)
            {
                sb.Append(ch);
                if (escaped)
                    escaped = false;
                else if (ch == '\\')
                    escaped = true;
                else if (ch == '"')
                    inString = false;

                i++;
                continue;
            }

            if (ch == '"')
            {
                inString = true;
                sb.Append(ch);
                i++;
                continue;
            }

            if (ch == '#')
            {
                while (i < len && text[i] != '\n')
                    i++;

                if (i < len && text[i] == '\n')
                {
                    sb.Append('\n');
                    i++;
                }
                continue;
            }

            sb.Append(ch);
            i++;
        }

        return sb.ToString();
    }

    private static string QuoteTokens(string value)
    {
        var parts = value.Split(',');
        for (var i = 0; i < parts.Length; i++)
            parts[i] = $"\"{parts[i].Trim()}\"";

        return string.Join(",", parts);
    }

    private static string ExtractOutermostValue(string text)
    {
        var depth = 0;
        var start = -1;
        var inString = false;
        var escaped = false;
        var openChar = '\0';

        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];

            if (inString)
            {
                if (escaped)
                    escaped = false;
                else if (ch == '\\')
                    escaped = true;
                else if (ch == '"')
                    inString = false;
                continue;
            }

            if (ch == '"')
            {
                inString = true;
                continue;
            }

            if (depth == 0 && (ch is '{' or '['))
            {
                start = i;
                openChar = ch;
                depth = 1;
                continue;
            }

            if (depth == 0)
                continue;

            if (ch == openChar)
            {
                depth++;
            }
            else if ((openChar == '{' && ch == '}') || (openChar == '[' && ch == ']'))
            {
                depth--;
                if (depth == 0 && start >= 0)
                    return text[start..(i + 1)];
            }
        }

        throw new FormatException("No balanced top-level JSON object or array found.");
    }

    [GeneratedRegex(@"\b(\d+(?:\.\d+)?|\.\d+)f\b", RegexOptions.Compiled)]
    private static partial Regex FloatSuffixRegex();

    [GeneratedRegex(@"(?![,\[])(?!\s*"")([A-Z_]+[0-9]*)(?=[,\]\r\n}])", RegexOptions.Compiled)]
    private static partial Regex UpperTokenDelimiterRegex();

    [GeneratedRegex(@"(?m)(^.+\[\s*)((?:(?:(?!\d+)[[A-Za-z_0-9]+),?\s*)*)", RegexOptions.Compiled)]
    private static partial Regex ArrayItemsRegex();

    [GeneratedRegex(@"("".*?"":)\s*([A-Za-z_][A-Za-z0-9_]*)(?=[\s,\]}])", RegexOptions.Compiled)]
    private static partial Regex PropertyBareValueRegex();

    [GeneratedRegex(@",\s*(?=[}\]])", RegexOptions.Compiled)]
    private static partial Regex TrailingCommaRegex();

    [GeneratedRegex(@"(?![,\[])(?!\s*"")([A-Z_]+)(?=[,\]])", RegexOptions.Compiled)]
    private static partial Regex UpperTokenEndRegex();
}
