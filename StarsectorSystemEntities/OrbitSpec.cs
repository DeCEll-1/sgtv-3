namespace StarsectorSystemEntities;

public sealed record OrbitSpec(
    string? FocusId = null,
    float AngleDegrees = 0f,
    float Radius = 0f,
    float OrbitDays = 0f,
    OrbitMode Mode = OrbitMode.Fixed,
    float? MinSpin = null,
    float? MaxSpin = null,
    float X = 0f,
    float Y = 0f
);
