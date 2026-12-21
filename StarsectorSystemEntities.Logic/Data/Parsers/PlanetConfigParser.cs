using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;
using System.Text.Json.Serialization;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class PlanetConfigParser : IGameDataParser
{
    private readonly GameJsonParser _jsonParser;

    public PlanetConfigParser(GameJsonParser? jsonParser = null)
    {
        _jsonParser = jsonParser ?? new GameJsonParser();
    }

    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/config/planets.json") ||
        normalizedVirtualPath.EndsWith("planets.json");

    public void Parse(RawDataEntry entry, GameDataCatalog catalog, List<ValidationIssue> issues)
    {
        string rawJson;
        try
        {
            using var reader = new StreamReader(entry.Content, leaveOpen: true);
            rawJson = reader.ReadToEnd();
        }
        catch (Exception ex)
        {
            issues.Add(new ValidationIssue(
                Severity.Error,
                entry.VirtualPath,
                $"Failed to read planets config stream from '{entry.Source.Name}': {ex.Message}",
                ex));
            return;
        }

        Dictionary<string, PlanetConfigJsonDto> root;
        try
        {
            root = _jsonParser.ParseObject<Dictionary<string, PlanetConfigJsonDto>>(rawJson);
        }
        catch (Exception ex)
        {
            issues.Add(new ValidationIssue(
                Severity.Error,
                entry.VirtualPath,
                $"Failed to parse planets config JSON from '{entry.Source.Name}': {ex.Message}",
                ex));
            return;
        }

        foreach (var (rawId, dto) in root)
        {
            if (ParsingHelpers.IsCommentOrBlank(rawId))
                continue;

            var id = rawId.Trim();
            var def = MapPlanet(id, dto, issues);
            issues.AddRange(def.Validate());
            catalog.UpsertPlanetConfig(def.Id, def, entry.Source, issues);
        }
    }

    private static PlanetConfigDef MapPlanet(string id, PlanetConfigJsonDto dto, List<ValidationIssue> issues)
    {
        var name = ParsingHelpers.NullIfBlank(dto.Name) ?? id;

        return new PlanetConfigDef(
            Id: id,
            Name: name,
            Article: ParsingHelpers.NullIfBlank(dto.Article),
            Tilt: dto.Tilt,
            Pitch: dto.Pitch,
            RotationDegreesPerSec: dto.Rotation,
            PlanetColor: ParsingHelpers.ToColor(dto.PlanetColor),
            AtmosphereThickness: dto.AtmosphereThickness,
            AtmosphereThicknessMin: dto.AtmosphereThicknessMin,
            AtmosphereColor: ParsingHelpers.ToColor(dto.AtmosphereColor),
            Texture: ParsingHelpers.ParseSprite(dto.Texture),
            Icon: ParsingHelpers.ParseSprite(dto.Icon),
            StarscapeIcon: ParsingHelpers.ParseSprite(dto.StarscapeIcon),
            IconColor: ParsingHelpers.ToColor(dto.IconColor),
            IsStar: ParsingHelpers.ParseBoolOr(dto.IsStar),
            IsGasGiant: ParsingHelpers.ParseBoolOr(dto.IsGasGiant),
            IsPulsar: ParsingHelpers.ParseBoolOr(dto.IsPulsar),
            IsBlackHole: ParsingHelpers.ParseBoolOr(dto.IsBlackHole),
            IsNebulaCenter: ParsingHelpers.ParseBoolOr(dto.IsNebulaCenter),
            DoNotShowInCombat: ParsingHelpers.ParseBoolOr(dto.DoNotShowInCombat),
            UseReverseLightForGlow: ParsingHelpers.ParseBoolOr(dto.UseReverseLightForGlow),
            ScaleMultMapIcon: dto.ScaleMultMapIcon,
            ScaleMultStarscapeIcon: dto.ScaleMultStarscapeIcon,
            StarCoronaSprite: ParsingHelpers.ParseSprite(dto.StarCoronaSprite),
            StarCoronaColor: ParsingHelpers.ToColor(dto.StarCoronaColor),
            StarCoronaSizeMult: dto.StarCoronaSizeMult,
            CloudTexture: ParsingHelpers.ParseSprite(dto.CloudTexture),
            CloudColor: ParsingHelpers.ToColor(dto.CloudColor),
            CloudRotationDegreesPerSec: dto.CloudRotation,
            GlowTexture: ParsingHelpers.ParseSprite(dto.GlowTexture),
            GlowColor: ParsingHelpers.ToColor(dto.GlowColor),
            LightPosition: ParsingHelpers.ToVector3(dto.LightPosition),
            DescriptionId: ParsingHelpers.NullIfBlank(dto.DescriptionId),
            Tags: dto.Tags
        );
    }
}

internal sealed class PlanetConfigJsonDto
{
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("aOrAn")] public string? Article { get; set; }
    [JsonPropertyName("tilt")] public float? Tilt { get; set; }
    [JsonPropertyName("pitch")] public float? Pitch { get; set; }
    [JsonPropertyName("rotation")] public float? Rotation { get; set; }
    [JsonPropertyName("planetColor")] public int[]? PlanetColor { get; set; }
    [JsonPropertyName("atmosphereThickness")] public float? AtmosphereThickness { get; set; }
    [JsonPropertyName("atmosphereThicknessMin")] public float? AtmosphereThicknessMin { get; set; }
    [JsonPropertyName("atmosphereColor")] public int[]? AtmosphereColor { get; set; }
    [JsonPropertyName("texture")] public string? Texture { get; set; }
    [JsonPropertyName("icon")] public string? Icon { get; set; }
    [JsonPropertyName("starscapeIcon")] public string? StarscapeIcon { get; set; }
    [JsonPropertyName("iconColor")] public int[]? IconColor { get; set; }
    [JsonPropertyName("isStar")] public string? IsStar { get; set; }
    [JsonPropertyName("isGasGiant")] public string? IsGasGiant { get; set; }
    [JsonPropertyName("isPulsar")] public string? IsPulsar { get; set; }
    [JsonPropertyName("isBlackHole")] public string? IsBlackHole { get; set; }
    [JsonPropertyName("isNebulaCenter")] public string? IsNebulaCenter { get; set; }
    [JsonPropertyName("doNotShowInCombat")] public string? DoNotShowInCombat { get; set; }
    [JsonPropertyName("useReverseLightForGlow")] public string? UseReverseLightForGlow { get; set; }
    [JsonPropertyName("scaleMultMapIcon")] public float? ScaleMultMapIcon { get; set; }
    [JsonPropertyName("scaleMultStarscapeIcon")] public float? ScaleMultStarscapeIcon { get; set; }
    [JsonPropertyName("starCoronaSprite")] public string? StarCoronaSprite { get; set; }
    [JsonPropertyName("starCoronaColor")] public int[]? StarCoronaColor { get; set; }
    [JsonPropertyName("starCoronaSizeMult")] public float? StarCoronaSizeMult { get; set; }
    [JsonPropertyName("cloudTexture")] public string? CloudTexture { get; set; }
    [JsonPropertyName("cloudColor")] public int[]? CloudColor { get; set; }
    [JsonPropertyName("cloudRotation")] public float? CloudRotation { get; set; }
    [JsonPropertyName("glowTexture")] public string? GlowTexture { get; set; }
    [JsonPropertyName("glowColor")] public int[]? GlowColor { get; set; }
    [JsonPropertyName("lightPosition")] public float[]? LightPosition { get; set; }
    [JsonPropertyName("descriptionId")] public string? DescriptionId { get; set; }
    [JsonPropertyName("tags")] public List<string>? Tags { get; set; }
}