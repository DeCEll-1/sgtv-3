using System.Numerics;

namespace StarsectorSystemEntities.Logic.Extensions;

public static class OrbitSpecExtensions
{
    public static Vector2 EvaluatePosition(this OrbitSpec orbit, double daysElapsed = 0)
    {
        if (orbit.Mode == OrbitMode.Fixed)
            return new Vector2(orbit.X, orbit.Y);

        double angleDeg = orbit.AngleDegrees;
        if (Math.Abs(orbit.OrbitDays) > 1e-6f)
            angleDeg += (daysElapsed / orbit.OrbitDays) * 360.0;

        double rad = angleDeg * (Math.PI / 180.0);
        return new Vector2(
            (float)(Math.Cos(rad) * orbit.Radius) + orbit.X,
            (float)(Math.Sin(rad) * orbit.Radius) + orbit.Y);
    }
}
