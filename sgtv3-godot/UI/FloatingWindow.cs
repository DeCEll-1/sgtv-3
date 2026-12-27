using Godot;

namespace SGTV3.UI;

[GlobalClass]
public partial class FloatingWindow : PanelContainer
{
    private const float ResizeMargin = 8f;

    [Export] public string WindowTitle { get; set; } = "Window";
    [Export] public Vector2 MinSize { get; set; } = new(260, 180);

    private Label _titleLabel = default!;
    private Button _closeButton = default!;
    private Control _titleBar = default!;
    private Control _contentHost = default!;
    private Control _contentContainer = default!;

    private Vector2 _mousePosLast = Vector2.Zero;

    public override void _Ready()
    {
        _titleBar = GetNode<Control>("%TitleBar");
        _titleLabel = GetNode<Label>("%TitleLabel");
        _closeButton = GetNode<Button>("%CloseButton");
        _contentContainer = GetNode<Control>("%ContentContainer");
        _contentHost = GetNode<Control>("%ContentHost");

        _titleLabel.Text = WindowTitle;
        CustomMinimumSize = MinSize;

        _titleBar.GuiInput += OnTitleBarGuiInput;
        _contentContainer.GuiInput += OnContentContainerGuiInput;
        _closeButton.Pressed += Hide;
        ReparentLooseChildren();
    }


    public void Present()
    {
        Show();
        MoveToFront();
    }
    private Vector4 _border = Vector4.Zero;
    private bool _resizing;
    private (bool left, bool right, bool top, bool bottom) _resizeEdges;
    private void OnContentContainerGuiInput(InputEvent @event)
    {
        if (_border == Vector4.Zero && _contentContainer.GetThemeStylebox("panel") is StyleBoxFlat flat)
        {
            _border = new(
                flat.BorderWidthLeft,
                flat.BorderWidthTop,
                flat.BorderWidthRight,
                flat.BorderWidthBottom
            );
        }

        Vector2 localPos = _contentContainer.GetLocalMousePosition();
        var edges = GetEdges(localPos, _contentContainer.Size, _border);

        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.Pressed && (edges.left || edges.right || edges.top || edges.bottom))
            {
                _resizing = true;
                _resizeEdges = edges;
                _mousePosLast = mb.GlobalPosition;
                AcceptEvent();
            }
            else if (!mb.Pressed)
            {
                _resizing = false;
            }
            return;
        }

        if (@event is not InputEventMouseMotion mm)
            return;

        _contentContainer.MouseDefaultCursorShape = GetCursorShape(edges);

        if (!_resizing)
            return;

        Vector2 currentGlobal = mm.GlobalPosition;
        Vector2 delta = currentGlobal - _mousePosLast;
        _mousePosLast = currentGlobal;

        Vector2 newPos = GlobalPosition;
        Vector2 newSize = Size;

        switch (_resizeEdges)
        {
            case (true, _, true, _):           // top-left
                newPos.X += delta.X;
                newPos.Y += delta.Y;
                newSize.X -= delta.X;
                newSize.Y -= delta.Y;
                break;
            case (false, true, true, _):       // top-right
                newPos.Y += delta.Y;
                newSize.X += delta.X;
                newSize.Y -= delta.Y;
                break;
            case (true, _, false, true):       // bottom-left
                newPos.X += delta.X;
                newSize.X -= delta.X;
                newSize.Y += delta.Y;
                break;
            case (false, true, false, true):   // bottom-right
                newSize.X += delta.X;
                newSize.Y += delta.Y;
                break;
            case (true, false, false, false):  // left
                newPos.X += delta.X;
                newSize.X -= delta.X;
                break;
            case (false, true, false, false):  // right
                newSize.X += delta.X;
                break;
            case (false, false, true, false):  // top
                newPos.Y += delta.Y;
                newSize.Y -= delta.Y;
                break;
            case (false, false, false, true):  // bottom
                newSize.Y += delta.Y;
                break;
        }

        // Clamp to CustomMinimumSize and keep the anchored edge pinned if clamped
        Vector2 minSize = CustomMinimumSize;
        if (newSize.X < minSize.X)
        {
            if (_resizeEdges.left)
                newPos.X -= (minSize.X - newSize.X);
            newSize.X = minSize.X;
        }
        if (newSize.Y < minSize.Y)
        {
            if (_resizeEdges.top)
                newPos.Y -= (minSize.Y - newSize.Y);
            newSize.Y = minSize.Y;
        }

        Vector2 windowSize = GetViewportRect().Size;

        if (newPos.X < 0 || newPos.Y < 0)
        {
            if (newPos.X < 0)
                newSize.X += newPos.X;
            if (newPos.Y < 0)
                newSize.Y += newPos.Y;
            newPos = newPos.Max(Vector2.Zero);
        }
        newSize -= ((newPos + newSize) - windowSize).Max(Vector2.Zero);


        GlobalPosition = newPos;
        Size = newSize;
    }

    private static (bool left, bool right, bool top, bool bottom) GetEdges(
        Vector2 localPos,
        Vector2 size,
        Vector4 border)
    {
        bool inLeft = border.X > 0f && localPos.X <= border.X;
        bool inTop = border.Y > 0f && localPos.Y <= border.Y;
        bool inRight = border.Z > 0f && localPos.X >= size.X - border.Z;
        bool inBottom = border.W > 0f && localPos.Y >= size.Y - border.W;

        return (inLeft, inRight, inTop, inBottom);
    }

    private static CursorShape GetCursorShape(
        (bool left, bool right, bool top, bool bottom) edges)
    {
        switch (edges)
        {
            case (true, _, true, _):                // top-left
                return CursorShape.Fdiagsize;
            case (false, true, true, _):            // top-right
                return CursorShape.Bdiagsize;
            case (true, _, false, true):            // bottom-left
                return CursorShape.Bdiagsize;
            case (false, true, false, true):        // bottom-right
                return CursorShape.Fdiagsize;
            case (true, false, false, false):       // left
                return CursorShape.Hsize;
            case (false, true, false, false):       // right
                return CursorShape.Hsize;
            case (false, false, true, false):       // top
                return CursorShape.Vsize;
            case (false, false, false, true):       // bottom
                return CursorShape.Vsize;
            default:
                return CursorShape.Arrow;
        }
    }

    private void OnTitleBarGuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseMotion mb)
            return;

        if (Input.IsMouseButtonPressed(MouseButton.Left))
        {
            Vector2 delta = _mousePosLast - (GlobalPosition + GetLocalMousePosition());
            Vector2 nextPos = GlobalPosition - delta;

            Vector2 maxPos = (GetViewportRect().Size - Size).Max(Vector2.Zero);

            GlobalPosition = nextPos.Clamp(Vector2.Zero, maxPos);
        }
        _mousePosLast = mb.GlobalPosition;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            MoveToFront();
        }
    }

    private bool _reparentScheduled;

    public override void _Notification(int what)
    {
        // Catches children instanced from a .tscn after _Ready (e.g. MainView.tscn instances)
        if (what == NotificationChildOrderChanged && IsNodeReady() && !_reparentScheduled)
        {
            _reparentScheduled = true;
            CallDeferred(nameof(ReparentLooseChildrenDeferred));
        }
    }

    private void ReparentLooseChildrenDeferred()
    {
        _reparentScheduled = false;
        ReparentLooseChildren();
    }

    private void ReparentLooseChildren()
    {
        if (_contentHost is null)
            return;

        foreach (Node child in GetChildren())
        {
            if (child == _contentHost || child.Name == "RootVBox")
                continue;

            RemoveChild(child);
            _contentHost.AddChild(child);

            if (child is Control ctrl)
                ctrl.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        }
    }


    public void SetContent(Control content)
    {
        foreach (Node child in _contentHost!.GetChildren())
            child.QueueFree();

        content.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _contentHost.AddChild(content);
    }
}
