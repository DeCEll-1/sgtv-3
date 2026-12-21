using StarsectorSystemEntities.Logic.Data.Defs;
using StarsectorSystemEntities.Logic.Validation;
using System.Text.Json.Serialization;

namespace StarsectorSystemEntities.Logic.Data.Parsers;

public sealed class CustomEntityConfigParser : IGameDataParser
{
    private readonly GameJsonParser _jsonParser;

    public CustomEntityConfigParser(GameJsonParser? jsonParser = null)
    {
        _jsonParser = jsonParser ?? new GameJsonParser();
    }

    public bool CanParse(string normalizedVirtualPath) =>
        normalizedVirtualPath.EndsWith("data/config/custom_entities.json") ||
        normalizedVirtualPath.EndsWith("custom_entities.json");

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
                $"Failed to read custom entities config stream from '{entry.Source.Name}': {ex.Message}",
                ex));
            return;
        }

        Dictionary<string, CustomEntityConfigJsonDto> root;
        try
        {
            root = _jsonParser.ParseObject<Dictionary<string, CustomEntityConfigJsonDto>>(rawJson);
        }
        catch (Exception ex)
        {
            issues.Add(new ValidationIssue(
                Severity.Error,
                entry.VirtualPath,
                $"Failed to parse custom entities config JSON from '{entry.Source.Name}': {ex.Message}",
                ex));
            return;
        }

        foreach (var (rawId, dto) in root)
        {
            if (ParsingHelpers.IsCommentOrBlank(rawId))
                continue;

            var id = rawId.Trim();
            var def = MapEntity(id, dto);
            issues.AddRange(def.Validate());
            catalog.UpsertCustomEntity(def.Id, def, entry.Source, issues);
        }
    }

    private static CustomEntityConfigDef MapEntity(string id, CustomEntityConfigJsonDto dto) =>
        new(
            Id: id,
            BaseId: ParsingHelpers.NullIfBlank(dto.BaseId),
            DefaultName: ParsingHelpers.NullIfBlank(dto.DefaultName),
            NameInText: ParsingHelpers.NullIfBlank(dto.NameInText),
            ShortName: ParsingHelpers.NullIfBlank(dto.ShortName),
            Article: ParsingHelpers.NullIfBlank(dto.Article),
            IsOrAre: ParsingHelpers.NullIfBlank(dto.IsOrAre),
            DefaultRadius: dto.DefaultRadius,
            DetectionRange: dto.DetectionRange,
            Discoverable: ParsingHelpers.ParseBoolOr(dto.Discoverable),
            DiscoveryXp: dto.DiscoveryXp,
            CustomDescriptionId: ParsingHelpers.NullIfBlank(dto.CustomDescriptionId),
            InteractionImage: ParsingHelpers.NullIfBlank(dto.InteractionImage),
            Icon: ParsingHelpers.ParseSprite(dto.Icon ?? ""),
            IconWidth: dto.IconWidth,
            IconHeight: dto.IconHeight,
            IconColor: ParsingHelpers.ToColor(dto.IconColor),
            Sprite: ParsingHelpers.ParseSprite(dto.Sprite ?? ""),
            SpriteWidth: dto.SpriteWidth,
            SpriteHeight: dto.SpriteHeight,
            Sheet: ParsingHelpers.ParseSprite(dto.Sheet),
            SheetCellSize: dto.SheetCellSize,
            RenderShadow: ParsingHelpers.ParseBoolOr(dto.RenderShadow),
            UseLightColor: ParsingHelpers.ParseBoolOr(dto.UseLightColor),
            ShowInCampaign: ParsingHelpers.ParseBoolOr(dto.ShowInCampaign),
            ShowIconOnMap: ParsingHelpers.ParseBoolOr(dto.ShowIconOnMap),
            ShowNameOnMap: ParsingHelpers.ParseBoolOr(dto.ShowNameOnMap),
            Interactable: ParsingHelpers.ParseBoolOr(dto.Interactable),
            ScaleIconSizeBasedOnDefaultRadius: ParsingHelpers.ParseBoolOr(dto.ScaleIconSizeBasedOnDefaultRadius),
            ScaleNameWithZoom: ParsingHelpers.ParseBoolOr(dto.ScaleNameWithZoom),
            ScaleIconWithZoom: ParsingHelpers.ParseBoolOr(dto.ScaleIconWithZoom),
            NameFontScale: dto.NameFontScale,
            NameAngle: dto.NameAngle,
            NameFont: ParsingHelpers.NullIfBlank(dto.NameFont),
            NameColor: ParsingHelpers.ToColor(dto.NameColor),
            NameShadowColor: ParsingHelpers.ToColor(dto.NameShadowColor),
            RenderCircleIndicator: ParsingHelpers.ParseBoolOr(dto.RenderCircleIndicator),
            RenderCircleIndicatorSelectionFlash: ParsingHelpers.ParseBoolOr(dto.RenderCircleIndicatorSelectionFlash),
            PluginClass: ParsingHelpers.NullIfBlank(dto.PluginClass),
            Tags: dto.Tags,
            Layers: dto.Layers
        );
}

internal sealed class CustomEntityConfigJsonDto
{
    [JsonPropertyName("baseId")] public string? BaseId { get; set; }
    [JsonPropertyName("defaultName")] public string? DefaultName { get; set; }
    [JsonPropertyName("nameInText")] public string? NameInText { get; set; }
    [JsonPropertyName("shortName")] public string? ShortName { get; set; }
    [JsonPropertyName("aOrAn")] public string? Article { get; set; }
    [JsonPropertyName("isOrAre")] public string? IsOrAre { get; set; }
    [JsonPropertyName("defaultRadius")] public float? DefaultRadius { get; set; }
    [JsonPropertyName("detectionRange")] public float? DetectionRange { get; set; }
    [JsonPropertyName("discoverable")] public string? Discoverable { get; set; }
    [JsonPropertyName("discoveryXP")] public float? DiscoveryXp { get; set; }
    [JsonPropertyName("customDescriptionId")] public string? CustomDescriptionId { get; set; }
    [JsonPropertyName("interactionImage")] public string? InteractionImage { get; set; }
    [JsonPropertyName("icon")] public string? Icon { get; set; }
    [JsonPropertyName("iconWidth")] public int? IconWidth { get; set; }
    [JsonPropertyName("iconHeight")] public int? IconHeight { get; set; }
    [JsonPropertyName("iconColor")] public int[]? IconColor { get; set; }
    [JsonPropertyName("sprite")] public string? Sprite { get; set; }
    [JsonPropertyName("spriteWidth")] public int? SpriteWidth { get; set; }
    [JsonPropertyName("spriteHeight")] public int? SpriteHeight { get; set; }
    [JsonPropertyName("sheet")] public string? Sheet { get; set; }
    [JsonPropertyName("sheetCellSize")] public int? SheetCellSize { get; set; }
    [JsonPropertyName("renderShadow")] public string? RenderShadow { get; set; }
    [JsonPropertyName("useLightColor")] public string? UseLightColor { get; set; }
    [JsonPropertyName("showInCampaign")] public string? ShowInCampaign { get; set; }
    [JsonPropertyName("showIconOnMap")] public string? ShowIconOnMap { get; set; }
    [JsonPropertyName("showNameOnMap")] public string? ShowNameOnMap { get; set; }
    [JsonPropertyName("interactable")] public string? Interactable { get; set; }
    [JsonPropertyName("scaleIconSizeBasedOnDefaultRadius")] public string? ScaleIconSizeBasedOnDefaultRadius { get; set; }
    [JsonPropertyName("scaleNameWithZoom")] public string? ScaleNameWithZoom { get; set; }
    [JsonPropertyName("scaleIconWithZoom")] public string? ScaleIconWithZoom { get; set; }
    [JsonPropertyName("nameFontScale")] public float? NameFontScale { get; set; }
    [JsonPropertyName("nameAngle")] public float? NameAngle { get; set; }
    [JsonPropertyName("nameFont")] public string? NameFont { get; set; }
    [JsonPropertyName("nameColor")] public int[]? NameColor { get; set; }
    [JsonPropertyName("nameShadowColor")] public int[]? NameShadowColor { get; set; }
    [JsonPropertyName("renderCircleIndicator")] public string? RenderCircleIndicator { get; set; }
    [JsonPropertyName("renderCircleIndicatorSelectionFlash")] public string? RenderCircleIndicatorSelectionFlash { get; set; }
    [JsonPropertyName("pluginClass")] public string? PluginClass { get; set; }
    [JsonPropertyName("tags")] public List<string>? Tags { get; set; }
    [JsonPropertyName("layers")] public List<string>? Layers { get; set; }
}