using Godot;
using SGTV3.Interfaces;
using SGTV3.Settings;

namespace SGTV3.Nodes;

[GlobalClass]
public partial class SelectionHandler : Node3D
{

    public ISelectable currentSelectable;
    public override void _Input(InputEvent @event)
    {
        base._Input(@event);

        if (@event is not InputEventMouse m)
            return;

        ISelectable updatedSelectable = GetSelectable(@event);

        if (updatedSelectable == currentSelectable) return;

        if (currentSelectable is not null)
            currentSelectable.OnHoverExit();

        if (updatedSelectable is not null)
            updatedSelectable.OnHoverEnter();

        currentSelectable = updatedSelectable;
        SettingsNode.Instance.DebugValues["ISelectionItem"] = currentSelectable?.GetSelectionText() ?? "null";
    }

    public ISelectable GetSelectable(InputEvent @event)
    {
        Camera3D cam = GetViewport().GetCamera3D(); if (cam == null) return null;

        Vector2 mousePos = Vector2.Zero;
        if (@event is InputEventMouse m)
            mousePos = m.Position;

        Vector3 rayOrigin = cam.ProjectRayOrigin(mousePos);
        Vector3 rayDirection = cam.ProjectRayNormal(mousePos);

        Vector3 rayEnd = rayOrigin + rayDirection * 5000f;

        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;

        PhysicsRayQueryParameters3D querry = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);

        Godot.Collections.Dictionary result = spaceState.IntersectRay(querry);

        if (result.Count is not > 0)
            return null;

        Node collider = result["collider"].AsGodotObject() as Node;

        if (collider is not SelectableBody3D selectableBody) return null;
        ISelectable selection = selectableBody.GetParent<ISelectable>();

        if (@event is InputEventMouseButton mb)
            if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
                selection.OnSelected();

        return selection;
    }
}
