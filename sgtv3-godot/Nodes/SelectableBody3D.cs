using Godot;
using SGTV3.Interfaces;

namespace SGTV3.Nodes;

[GlobalClass]
public partial class SelectableBody3D : StaticBody3D
{
    [Export]
    public Node? OwnerOverride { get; set; }

    public ISelectable? Selectable =>
        this.OwnerOverride as ISelectable ?? this.GetParent() as ISelectable;

    public SelectableBody3D SetSphereCollision(float radius)
    {
        foreach (Node child in this.GetChildren())
            if (child is CollisionShape3D collisionShape)
                collisionShape.QueueFree();

        CollisionShape3D shapeNode = new CollisionShape3D
        {
            Shape = new SphereShape3D { Radius = radius }
        };

        this.AddChild(shapeNode);
        return this;
    }
}