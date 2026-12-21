using System.Globalization;

namespace StarsectorSystemEntities;

public readonly record struct SSEColor(byte R, byte G, byte B, byte A = 255)
{
    public static readonly SSEColor Transparent = new(0, 0, 0, 0);
    public static readonly SSEColor White = new(255, 255, 255, 255);
    public static readonly SSEColor Black = new(0, 0, 0, 255);

    public SSEColor(int r, int g, int b, int a = 255)
        : this(ClampByte(r), ClampByte(g), ClampByte(b), ClampByte(a))
    {
    }

    public SSEColor(float r, float g, float b, float a = 1f)
        : this(
            ClampByte((int)MathF.Round(r * 255f)),
            ClampByte((int)MathF.Round(g * 255f)),
            ClampByte((int)MathF.Round(b * 255f)),
            ClampByte((int)MathF.Round(a * 255f)))
    {
    }

    public SSEColor(SSEColor baseColor, int alpha)
        : this(baseColor.R, baseColor.G, baseColor.B, ClampByte(alpha))
    {
    }

    public SSEColor WithAlpha(byte alpha) => new(R, G, B, alpha);
    public SSEColor WithAlpha(float alpha) => new(R, G, B, ClampByte((int)MathF.Round(alpha * 255f)));

    public int ToArgb() => (A << 24) | (R << 16) | (G << 8) | B;
    public uint ToRgba() => ((uint)R << 24) | ((uint)G << 16) | ((uint)B << 8) | A;

    public static SSEColor FromArgb(int argb) => new(
        (byte)((argb >> 16) & 0xFF),
        (byte)((argb >> 8) & 0xFF),
        (byte)(argb & 0xFF),
        (byte)((argb >> 24) & 0xFF));

    public static SSEColor FromHex(string hex)
    {
        ReadOnlySpan<char> span = hex.AsSpan().TrimStart('#');
        return span.Length switch
        {
            6 => new(
                byte.Parse(span[..2], NumberStyles.HexNumber),
                byte.Parse(span[2..4], NumberStyles.HexNumber),
                byte.Parse(span[4..6], NumberStyles.HexNumber)),
            8 => new(
                byte.Parse(span[..2], NumberStyles.HexNumber),
                byte.Parse(span[2..4], NumberStyles.HexNumber),
                byte.Parse(span[4..6], NumberStyles.HexNumber),
                byte.Parse(span[6..8], NumberStyles.HexNumber)),
            _ => throw new FormatException($"Invalid hex color: '{hex}'")
        };
    }

    public string ToHex(bool includeAlpha = false) =>
        includeAlpha
            ? $"#{R:X2}{G:X2}{B:X2}{A:X2}"
            : $"#{R:X2}{G:X2}{B:X2}";

    private static byte ClampByte(int value) => (byte)Math.Clamp(value, 0, 255);
}
