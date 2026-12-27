using Godot;
using SGTV3.Interfaces;
using SGTV3.Settings;

namespace SGTV3.Nodes;

[GlobalClass]
public partial class SelectionHandler : Node3D
{
    private const float DragThresholdPixels = 4f;

    [Signal]
    public delegate void HoverChangedEventHandler(Node hoveredNode);

    [Signal]
    public delegate void SelectionChangedEventHandler(Node selectedNode);

    [Signal]
    public delegate void ContextMenuRequestedEventHandler(Vector2 screenPosition, Node targetNode);

    [Export]
    public float MaxRayDistance { get; set; } = 5000f;

    private IDraggable3D? _activeDraggable;
    private Godot.Vector3 _dragOffset;
    private bool _isDraggingObject;

    private bool _rightMouseDown;
    private Vector2 _rightDownPos;
    private ISelectable? _rightDownTarget;

    public ISelectable? Hovered { get; private set; }
    public ISelectable? Selected { get; private set; }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            this.HandleMouseMotion(motion);
            return;
        }

        if (@event is InputEventMouseButton button)
        {
            this.HandleMouseButton(button);
        }
    }

    private void HandleMouseMotion(InputEventMouseMotion motion)
    {
        if (this._isDraggingObject && this._activeDraggable is not null)
        {
            this._activeDraggable.UpdateDrag(IntersectDragPlane(motion.Position)!.Value + this._dragOffset);

            this.GetViewport().SetInputAsHandled();
            return;
        }

        if (this._rightMouseDown && motion.Position.DistanceTo(this._rightDownPos) > DragThresholdPixels)
        {
            // Let CameraBody handle right-drag panning once past the deadzone.
            this._rightDownTarget = null;
        }

        this.UpdateHover(motion.Position);
    }

    private void HandleMouseButton(InputEventMouseButton button)
    {
        if (button.ButtonIndex == MouseButton.Left)
        {
            if (button.Pressed)
            {
                RaycastHit hit = this.RaycastSelectable(button.Position);
                this.UpdateHover(hit.Selectable);
                this.SetSelected(hit.Selectable);

                if (hit.Selectable is IDraggable3D draggable && draggable.CanDrag)
                {
                    Vector3 planePoint = IntersectDragPlane(button.Position)!.Value;
                    this._activeDraggable = draggable;
                    this._dragOffset = (hit.Node?.GlobalPosition ?? hit.Position) - planePoint;
                    this._isDraggingObject = true;
                    draggable.BeginDrag(hit.Position);
                    this.GetViewport().SetInputAsHandled();

                }
            }
            else if (this._isDraggingObject)
            {
                this._activeDraggable?.EndDrag();
                this._activeDraggable = null;
                this._isDraggingObject = false;
                this.GetViewport().SetInputAsHandled();
            }

            return;
        }

        if (button.ButtonIndex == MouseButton.Right)
        {
            if (button.Pressed)
            {
                RaycastHit hit = this.RaycastSelectable(button.Position);
                this._rightMouseDown = true;
                this._rightDownPos = button.Position;
                this._rightDownTarget = hit.Selectable;
            }
            else if (this._rightMouseDown)
            {
                bool wasClick = button.Position.DistanceTo(this._rightDownPos) <= DragThresholdPixels;
                ISelectable? target = this._rightDownTarget;

                this._rightMouseDown = false;
                this._rightDownTarget = null;

                if (wasClick)
                {
                    this.EmitSignal(SignalName.ContextMenuRequested, button.Position, (target as Node)!);
                    this.GetViewport().SetInputAsHandled();
                }
            }
        }
    }

    private void UpdateHover(Vector2 screenPosition)
    {
        RaycastHit hit = this.RaycastSelectable(screenPosition);
        this.UpdateHover(hit.Selectable);
    }

    private void UpdateHover(ISelectable? next)
    {
        if (ReferenceEquals(next, this.Hovered))
        {
            return;
        }

        this.Hovered?.OnHoverChanged(false);
        this.Hovered = next;
        next?.OnHoverChanged(true);

        this.PublishDebugState();
        this.EmitSignal(SignalName.HoverChanged, (this.Hovered as Node)!);
    }

    private void SetSelected(ISelectable? next)
    {
        if (ReferenceEquals(next, this.Selected))
        {
            return;
        }

        this.Selected?.OnSelectedChanged(false);
        this.Selected = next;
        next?.OnSelectedChanged(true);

        this.PublishDebugState();
        this.EmitSignal(SignalName.SelectionChanged, (this.Selected as Node)!);
    }

    private Vector3? IntersectDragPlane(Vector2 screenPosition)
    {
        Camera3D? camera = this.GetViewport()?.GetCamera3D();
        if (camera is null)
        {
            return null;
        }

        return Plane.PlaneXZ.IntersectsRay(
            camera.ProjectRayOrigin(screenPosition),
            camera.ProjectRayNormal(screenPosition));
    }

    private RaycastHit RaycastSelectable(Vector2 screenPosition)
    {
        Viewport? viewport = this.GetViewport();
        Camera3D? camera = viewport?.GetCamera3D();
        World3D? world = this.GetWorld3D();
        if (camera is null || world is null)
        {
            return default;
        }

        Vector3 origin = camera.ProjectRayOrigin(screenPosition);
        Vector3 direction = camera.ProjectRayNormal(screenPosition);
        PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(
            origin,
            origin + direction * this.MaxRayDistance);

        Godot.Collections.Dictionary result = world.DirectSpaceState.IntersectRay(query);
        if (result.Count == 0 || !result.TryGetValue("collider", out Variant colliderVariant))
        {
            return default;
        }

        if (colliderVariant.AsGodotObject() is not SelectableBody3D body || body.Selectable is null)
        {
            return default;
        }

        Vector3 position = result.TryGetValue("position", out Variant posVariant)
            ? posVariant.AsVector3()
            : body.GlobalPosition;

        Node3D? ownerNode = body.Selectable as Node3D ?? body.GetParent() as Node3D;
        return new RaycastHit(body.Selectable, ownerNode, position);
    }

    private void PublishDebugState()
    {
        SettingsNode? settings = SettingsNode.Instance;
        if (settings is null || !settings.Debug)
        {
            return;
        }

        settings.DebugValues["IHoverItem"] = this.Hovered?.SelectionText ?? "null";
        settings.DebugValues["ISelectionItem"] = this.Selected?.SelectionText ?? "null";
    }

    private readonly record struct RaycastHit(ISelectable? Selectable, Node3D? Node, Vector3 Position);
}