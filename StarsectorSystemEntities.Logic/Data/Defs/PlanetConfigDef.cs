using StarsectorSystemEntities.Logic.Validation;
using StarsectorSystemEntities.Misc;
using System.Numerics;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public sealed record PlanetConfigDef(
    string Id,
    string Name,
    string? Article = null, // a or an
    float? Tilt = null,
    float? Pitch = null,
    float? RotationDegreesPerSec = null,
    SSEColor? PlanetColor = null,
    float? AtmosphereThickness = null,
    float? AtmosphereThicknessMin = null,
    SSEColor? AtmosphereColor = null,
    SpriteRef Texture = default,
    SpriteRef Icon = default,
    SpriteRef StarscapeIcon = default,
    SSEColor? IconColor = null,
    bool IsStar = false,
    bool IsGasGiant = false,
    bool IsPulsar = false,
    bool IsBlackHole = false,
    bool IsNebulaCenter = false,
    bool DoNotShowInCombat = false,
    bool UseReverseLightForGlow = false,
    float? ScaleMultMapIcon = null,
    float? ScaleMultStarscapeIcon = null,
    SpriteRef? StarCoronaSprite = null,
    SSEColor? StarCoronaColor = null,
    float? StarCoronaSizeMult = null,
    SpriteRef? CloudTexture = null,
    SSEColor? CloudColor = null,
    float? CloudRotationDegreesPerSec = null,
    SpriteRef? GlowTexture = null,
    SSEColor? GlowColor = null,
    Vector3? LightPosition = null, // or your 3-float/array struct
    string? DescriptionId = null,
    IReadOnlyList<string>? Tags = null
) : IssueSink, IKeyedDef
{
    public string Key => Id;

    public override List<ValidationIssue> Validate()
    {
        this.Issues.Clear();
        if (string.IsNullOrWhiteSpace(this.Id))
            AddError($"{nameof(this.Id)} is required.");

        if (string.IsNullOrWhiteSpace(this.Name))
            AddError($"{nameof(this.Name)} is required.");

        if (this.Article is not null &&
            this.Article is not ("a" or "an" or "A" or "An"))
        {
            AddWarning($"{nameof(this.Article)} '{this.Article}' is unusual; expected 'a' or 'an'.");
        }

        // Orientation & rotation
        ValidateFinite(this.Tilt, nameof(this.Tilt));
        ValidateFinite(this.Pitch, nameof(this.Pitch));
        ValidateFinite(this.RotationDegreesPerSec, nameof(this.RotationDegreesPerSec));

        // Atmosphere
        ValidateFinite(this.AtmosphereThickness, nameof(this.AtmosphereThickness));
        if (this.AtmosphereThickness is < 0f)
            AddError($"{nameof(this.AtmosphereThickness)} cannot be negative.");

        ValidateFinite(this.AtmosphereThicknessMin, nameof(this.AtmosphereThicknessMin));
        if (this.AtmosphereThicknessMin is < 0f)
            AddError($"{nameof(this.AtmosphereThicknessMin)} cannot be negative.");

        if (this.AtmosphereThickness is > 0f && this.AtmosphereColor is null)
            AddWarning($"Planet '{this.Id}' sets {nameof(this.AtmosphereThickness)} without {nameof(this.AtmosphereColor)}.");

        // Sprites & icons
        if (this.IsNebulaCenter)
        {
            if (!IsSet(this.Texture))
                AddWarning($"Nebula center '{this.Id}' has no {nameof(this.Texture)}.");
        }
        else if (!IsSet(this.Texture))
        {
            AddError($"Planet '{this.Id}' requires {nameof(this.Texture)}.");
        }

        if (!IsSet(this.Icon))
            AddWarning($"Planet '{this.Id}' has no {nameof(this.Icon)}.");

        ValidateScale(this.ScaleMultMapIcon, nameof(this.ScaleMultMapIcon));
        ValidateScale(this.ScaleMultStarscapeIcon, nameof(this.ScaleMultStarscapeIcon));

        // Clouds
        bool hasCloudTexture = IsSet(this.CloudTexture);
        if (hasCloudTexture && this.CloudColor is null)
            AddWarning($"Planet '{this.Id}' sets {nameof(this.CloudTexture)} without {nameof(this.CloudColor)}.");

        if (!hasCloudTexture && (this.CloudColor is not null || this.CloudRotationDegreesPerSec is not null))
            AddWarning($"Planet '{this.Id}' sets cloud properties without {nameof(this.CloudTexture)}.");

        ValidateFinite(this.CloudRotationDegreesPerSec, nameof(this.CloudRotationDegreesPerSec));

        // Glow
        bool hasGlowTexture = IsSet(this.GlowTexture);
        if (hasGlowTexture && this.GlowColor is null)
            AddWarning($"Planet '{this.Id}' sets {nameof(this.GlowTexture)} without {nameof(this.GlowColor)}.");

        if (!hasGlowTexture && this.GlowColor is not null)
            AddWarning($"Planet '{this.Id}' sets {nameof(this.GlowColor)} without {nameof(this.GlowTexture)}.");

        // Corona / star flags
        bool hasCoronaSprite = IsSet(this.StarCoronaSprite);
        if (this.IsStar)
        {
            if (this.StarCoronaSizeMult is null)
                AddError($"Star '{this.Id}' requires {nameof(this.StarCoronaSizeMult)}.");

            if (!hasCoronaSprite)
                AddWarning($"Star '{this.Id}' has no {nameof(this.StarCoronaSprite)}.");

            if (this.LightPosition is not null)
                AddWarning($"Star '{this.Id}' sets {nameof(this.LightPosition)}, which is not used for stars.");
        }
        else
        {
            if (this.IsPulsar)
                AddWarning($"Non-star '{this.Id}' sets {nameof(this.IsPulsar)}.");

            if (this.IsBlackHole)
                AddWarning($"Non-star '{this.Id}' sets {nameof(this.IsBlackHole)}.");

            if (this.IsNebulaCenter)
                AddWarning($"Non-star '{this.Id}' sets {nameof(this.IsNebulaCenter)}.");

            if (hasCoronaSprite || this.StarCoronaColor is not null || this.StarCoronaSizeMult is not null)
                AddWarning($"Non-star '{this.Id}' sets corona fields.");
        }

        if (this.IsPulsar && !this.IsBlackHole)
        {
            // Expected for neutron_star; no-op.
        }
        else if (this.IsPulsar && this.IsBlackHole)
        {
            AddWarning($"Planet '{this.Id}' sets both {nameof(this.IsPulsar)} and {nameof(this.IsBlackHole)}.");
        }

        ValidateScale(this.StarCoronaSizeMult, nameof(this.StarCoronaSizeMult));

        // LightPosition
        if (this.LightPosition is { } lp &&
            (!float.IsFinite(lp.X) || !float.IsFinite(lp.Y) || !float.IsFinite(lp.Z)))
        {
            AddError($"{nameof(this.LightPosition)} must contain finite components.");
        }

        // Tags
        if (this.Tags is not null)
        {
            for (int i = 0; i < this.Tags.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(this.Tags[i]))
                    AddError($"{nameof(this.Tags)}[{i}] cannot be blank.");
            }
        }

        return this.Issues;
    }

    private void ValidateFinite(float? value, string name)
    {
        if (value is { } v && !float.IsFinite(v))
            AddError($"{name} must be a finite float.");
    }

    private void ValidateScale(float? value, string name)
    {
        if (value is null)
            return;

        if (!float.IsFinite(value.Value) || value.Value <= 0f)
            AddError($"{name} must be a positive finite float.");
    }

    private bool IsSet(SpriteRef sprite) => !sprite.Equals(default);

    private bool IsSet(SpriteRef? sprite) => sprite is { } s && !s.Equals(default);
}