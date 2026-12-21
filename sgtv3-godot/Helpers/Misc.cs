using Godot;

namespace SGTV3.Helpers;

internal class Misc
{
    public static void PrintVar<T>(
         T value,
         [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))]
        string? name = null
         )
    {
        GD.Print($"{name,-16} : {value}");
    }

    public static readonly StandardMaterial3D selectedMat = new StandardMaterial3D
    {
        AlbedoColor = new Color(0.6f, 0.9f, 1.0f),
        Roughness = 0.9f
    };
    public static readonly StandardMaterial3D defaultMat = new StandardMaterial3D
    {
        AlbedoColor = new Color(0.4f, 0.7f, 1.0f),
        Roughness = 0.9f
    };

    public static MeshInstance3D DefaultMeshInstance3D(float r) => new MeshInstance3D
    {
        Mesh = new SphereMesh
        {
            Radius = r,
            Height = r * 2f,
            RadialSegments = 64,
            Rings = 32
        },
        MaterialOverride = defaultMat
    };

}
