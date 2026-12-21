using StarsectorSystemEntities.Logic.Validation;
using StarsectorSystemEntities.Misc;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public sealed record CustomEntityConfigDef(
    string Id,
    string? BaseId = null,
    string? DefaultName = null,
    string? NameInText = null,
    string? ShortName = null,
    string? Article = null,
    string? IsOrAre = null,
    float? DefaultRadius = null,
    float? DetectionRange = null,
    bool? Discoverable = null,
    float? DiscoveryXp = null,
    string? CustomDescriptionId = null,
    string? InteractionImage = null,
    SpriteRef Icon = default,
    int? IconWidth = null,
    int? IconHeight = null,
    SSEColor? IconColor = null,
    SpriteRef Sprite = default,
    int? SpriteWidth = null,
    int? SpriteHeight = null,
    SpriteRef? Sheet = null,
    int? SheetCellSize = null,
    bool? RenderShadow = null,
    bool? UseLightColor = null,
    bool? ShowInCampaign = null,
    bool? ShowIconOnMap = null,
    bool? ShowNameOnMap = null,
    bool? Interactable = null,
    bool? ScaleIconSizeBasedOnDefaultRadius = null,
    bool? ScaleNameWithZoom = null,
    bool? ScaleIconWithZoom = null,
    float? NameFontScale = null,
    float? NameAngle = null,
    string? NameFont = null,
    SSEColor? NameColor = null,
    SSEColor? NameShadowColor = null,
    bool? RenderCircleIndicator = null,
    bool? RenderCircleIndicatorSelectionFlash = null,
    string? PluginClass = null,
    IReadOnlyList<string>? Tags = null,
    IReadOnlyList<string>? Layers = null
) : IssueSink
{
    public override List<ValidationIssue> Validate()
    {
        this.Issues.Clear();

        if (string.IsNullOrWhiteSpace(this.Id))
            AddError($"{nameof(this.Id)} is required.");

        if (this.BaseId is null && string.IsNullOrWhiteSpace(this.DefaultName))
            AddWarning($"Custom entity '{this.Id}' has no {nameof(this.BaseId)} or {nameof(this.DefaultName)}.");

        if (this.Article is not null &&
            this.Article is not ("a" or "an" or "A" or "An"))
        {
            AddWarning($"{nameof(this.Article)} '{this.Article}' is unusual; expected 'a' or 'an'.");
        }

        ValidateFinite(this.DefaultRadius, nameof(this.DefaultRadius));
        ValidateFinite(this.DetectionRange, nameof(this.DetectionRange));
        ValidateFinite(this.DiscoveryXp, nameof(this.DiscoveryXp));
        ValidateFinite(this.NameFontScale, nameof(this.NameFontScale));
        ValidateFinite(this.NameAngle, nameof(this.NameAngle));

        if (this.Discoverable == true && (this.DetectionRange is null or <= 0f))
            AddWarning($"Custom entity '{this.Id}' is discoverable but {nameof(this.DetectionRange)} is not > 0.");

        if (this.IconWidth is < 0)
            AddError($"{nameof(this.IconWidth)} cannot be negative.");
        if (this.IconHeight is < 0)
            AddError($"{nameof(this.IconHeight)} cannot be negative.");
        if (this.SpriteWidth is < 0)
            AddError($"{nameof(this.SpriteWidth)} cannot be negative.");
        if (this.SpriteHeight is < 0)
            AddError($"{nameof(this.SpriteHeight)} cannot be negative.");
        if (this.SheetCellSize is <= 0)
            AddError($"{nameof(this.SheetCellSize)} must be positive.");

        if (this.Tags is not null)
            for (int i = 0; i < this.Tags.Count; i++)
                if (string.IsNullOrWhiteSpace(this.Tags[i]))
                    AddError($"{nameof(this.Tags)}[{i}] cannot be blank.");

        if (this.Layers is not null)
            for (int i = 0; i < this.Layers.Count; i++)
                if (string.IsNullOrWhiteSpace(this.Layers[i]))
                    AddError($"{nameof(this.Layers)}[{i}] cannot be blank.");

        return this.Issues;
    }

    private void ValidateFinite(float? value, string name)
    {
        if (value is { } v && !float.IsFinite(v))
            AddError($"{name} must be a finite float.");
    }
}