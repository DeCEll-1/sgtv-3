using StarsectorSystemEntities.Logic.Validation;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public enum PlanetGenEntryKind
{
    Category,
    Terrain,
    Planet
}

public record PlanetGenDef(
    string Key,
    string? Id,
    PlanetGenEntryKind Kind,
    string Category,
    float Frequency,
    float? HabOffsetMin = null,
    float? HabOffsetMax = null,
    float? HabOffsetYoung = null,
    float? HabOffsetAverage = null,
    float? HabOffsetOld = null,
    IReadOnlyList<string>? Tags = null,
    float? ProbOrbits = null,
    int? MinOrbits = null,
    int? MaxOrbits = null,
    float? MinRadius = null,
    float? MaxRadius = null,
    SSEColor? MinColor = null,
    SSEColor? MaxColor = null,
    IReadOnlyDictionary<string, float>? Weights = null
) : IssueSink, IKeyedDef
{
    public override List<ValidationIssue> Validate()
    {
        this.Issues.Clear();
        if (string.IsNullOrWhiteSpace(this.Category))
            AddError($"{nameof(this.Category)} is required.");

        if (!float.IsFinite(this.Frequency) || this.Frequency < 0f)
            AddError($"{nameof(this.Frequency)} must be a non-negative finite float.");

        // Pairwise range checks (when populated)
        ValidateRange(this.HabOffsetMin, this.HabOffsetMax);
        ValidateRange(this.MinOrbits, this.MaxOrbits);
        ValidateRange(this.MinRadius, this.MaxRadius);

        if (this.MinColor is not null ^ this.MaxColor is not null)
            AddError($"{nameof(this.MinColor)} and {nameof(this.MaxColor)} must either both be set or both be null.");

        if (this.Weights is not null)
        {
            foreach (var (key, value) in this.Weights)
            {
                if (string.IsNullOrWhiteSpace(key))
                    AddError($"{nameof(this.Weights)} contains a blank key.");
                if (!float.IsFinite(value) || value < 0f)
                    AddError($"{nameof(this.Weights)}['{key}'] must be a non-negative finite float.");
            }
        }

        switch (this.Kind)
        {
            case PlanetGenEntryKind.Category:
                if (!string.IsNullOrWhiteSpace(this.Id))
                    AddUnexpected(nameof(this.Id));

                CheckUnused(
                    habOffsets: true,
                    tags: true,
                    orbits: true,
                    radius: true,
                    color: true);

                if (this.Weights is null || this.Weights.Count == 0)
                    AddWarning("CATEGORY entry has no Weights defined.");
                break;

            case PlanetGenEntryKind.Terrain:
                RequireId();

                // In CSV, asteroid_belt sets habOffsetMin/Max without color, and
                // accretion_disk sets color without habOffsetMin/Max.
                if (this.HabOffsetMin is not null ^ this.HabOffsetMax is not null)
                    AddError($"TERRAIN '{this.Id}' must set both {nameof(this.HabOffsetMin)} and {nameof(this.HabOffsetMax)}.");

                CheckUnused(
                    habOffsets: false,
                    tags: false,
                    orbits: true,
                    radius: true,
                    color: false);
                break;

            case PlanetGenEntryKind.Planet:
                RequireId();

                if (this.HabOffsetMin is null || this.HabOffsetMax is null)
                    AddError($"PLANET '{this.Id}' requires both {nameof(this.HabOffsetMin)} and {nameof(this.HabOffsetMax)}.");

                if (this.MinRadius is null || this.MaxRadius is null)
                    AddError($"PLANET '{this.Id}' requires both {nameof(this.MinRadius)} and {nameof(this.MaxRadius)}.");
                else if (this.MinRadius <= 0f || this.MaxRadius <= 0f)
                    AddError($"PLANET '{this.Id}' requires both {nameof(this.MinRadius)} and {nameof(this.MaxRadius)} to be > 0.");

                if (this.MinColor is null || this.MaxColor is null)
                    AddError($"PLANET '{this.Id}' requires both {nameof(this.MinColor)} and {nameof(this.MaxColor)}.");

                if (this.ProbOrbits is null || !float.IsFinite(this.ProbOrbits.Value) ||
                    this.ProbOrbits.Value < 0f || this.ProbOrbits.Value > 1f)
                {
                    AddError($"PLANET '{this.Id}' requires {nameof(this.ProbOrbits)} in [0, 1].");
                }
                else if (this.ProbOrbits.Value > 0f)
                {
                    if (this.MinOrbits is null || this.MaxOrbits is null)
                        AddError($"PLANET '{this.Id}' requires {nameof(this.MinOrbits)} and {nameof(this.MaxOrbits)} when {nameof(this.ProbOrbits)} > 0.");
                }
                else if (this.MinOrbits is not null || this.MaxOrbits is not null)
                {
                    AddWarning($"PLANET '{this.Id}' sets orbit bounds while {nameof(this.ProbOrbits)} is 0.");
                }

                CheckUnused(
                    habOffsets: false,
                    tags: false,
                    orbits: false,
                    radius: false,
                    color: false);
                break;

            default:
                AddError($"Unsupported {nameof(this.Kind)}: {this.Kind}.");
                break;
        }


        return this.Issues;
    }

    private void AddUnexpected(string fieldName)
    {
        AddWarning($"{this.Kind} should not set {fieldName}.");
    }

    private void CheckUnused(
        bool habOffsets,
        bool tags,
        bool orbits,
        bool radius,
        bool color)
    {
        if (habOffsets && (this.HabOffsetMin is not null || this.HabOffsetMax is not null ||
                           this.HabOffsetYoung is not null || this.HabOffsetAverage is not null || this.HabOffsetOld is not null))
            AddUnexpected("HabOffset*");

        if (tags && this.Tags is { Count: > 0 })
            AddUnexpected(nameof(this.Tags));

        if (orbits && (this.ProbOrbits is not null || this.MinOrbits is not null || this.MaxOrbits is not null))
            AddUnexpected("Orbit fields");

        if (radius && (this.MinRadius is not null || this.MaxRadius is not null))
            AddUnexpected("Radius fields");

        if (color && (this.MinColor is not null || this.MaxColor is not null))
            AddUnexpected("Color fields");
    }

    private void RequireId()
    {
        if (string.IsNullOrWhiteSpace(this.Id))
            AddError($"{this.Kind} requires a non-empty {nameof(this.Id)}.");
    }

    private void ValidateRange<T>(
        T? min,
        T? max,
        [CallerArgumentExpression(nameof(min))] string minName = "",
        [CallerArgumentExpression(nameof(max))] string maxName = "")
        where T : struct, INumber<T>
    {
        if (min is { } minVal && !T.IsFinite(minVal))
            AddError($"{minName} must be a finite number.");

        if (max is { } maxVal && !T.IsFinite(maxVal))
            AddError($"{maxName} must be a finite number.");

        if (min is { } m1 && max is { } m2 && m1 > m2)
            AddError($"{minName} ({m1}) cannot be greater than {maxName} ({m2}).");
    }
}
