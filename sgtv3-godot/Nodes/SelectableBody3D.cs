using Godot;

namespace SGTV3.Nodes;

[GlobalClass]
public partial class SelectableBody3D : StaticBody3D
{
    public SelectableBody3D SetSphereCollision(float radius)
    {
        foreach (Node child in GetChildren())
        {
            if (child is CollisionShape3D cs)
                cs.QueueFree();
        }

        var collisionShape = new CollisionShape3D
        {
            Shape = new SphereShape3D { Radius = radius }
        };

        AddChild(collisionShape);
        return this;
    }
}
