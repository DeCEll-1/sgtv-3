using Godot;
using Kryz.Tweening;
using SGTV3.Helpers;
using SGTV3.Settings;
using static SGTV3.Settings.SettingsNode;

public partial class CameraBody : Node3D
{

    [Export]
    public float _MoveSpeed = 0.025f;
    private float MoveSpeed => _MoveSpeed * 100f;
    [Export]
    public float _EasingSpeed = 0.025f;
    [Export]
    public float _ZoomSpeed = 0.025f;
    private float ZoomSpeed => _ZoomSpeed * 500f;

    private float EasingSpeed => _MoveSpeed * 1000f;
    public EasingTypes EasingType => SettingsNode.Instance.EasingType;


    public bool dragging = false;
    // this is probably not smart
    public double lastDelta;
    public Vector2 lastMousePos = Vector2.Zero;
    public Vector3 targetPos;

    public override void _Ready()
    {
        base._Ready();
        targetPos = GlobalPosition;
    }

    public override void _Input(InputEvent e)
    {
        if (e is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Right)
            {
                if (mouseButton.Pressed)
                {
                    dragging = true;
                    //lastMousePos = mouseButton.Position;
                }
                else
                {
                    dragging = false;
                    lastMousePos = Vector2.Zero;
                }
            }

            if (mouseButton.ButtonIndex == MouseButton.WheelUp || mouseButton.ButtonIndex == MouseButton.WheelDown)
            {
                Vector3 movement = Vector3.Zero;
                movement.Y = ZoomSpeed * (float)lastDelta;
                if (mouseButton.ButtonIndex == MouseButton.WheelDown)
                    targetPos += movement;
                else if (mouseButton.ButtonIndex == MouseButton.WheelUp)
                    targetPos -= movement;
            }

        }

    }

    public override void _Process(double delta)
    {
        lastDelta = delta;
        HandleDrag(delta);

        HandleTransition(delta);

    }

    private void HandleDrag(double delta)
    {
        if (!dragging)
            return;

        var mousePos = GetViewport().GetMousePosition();

        if (lastMousePos == Vector2.Zero) lastMousePos = mousePos;

        var deltaMouse = (mousePos - lastMousePos) * new Vector2((float)delta, (float)delta);

        Vector3 movement = new Vector3(
            deltaMouse.X * MoveSpeed,
            0,
            deltaMouse.Y * MoveSpeed
        );

        targetPos -= movement;

        lastMousePos = mousePos;
    }

    private void HandleTransition(double delta)
    {

        Vector3 current = GlobalPosition;
        Vector3 remaining = targetPos - current;

        if (remaining.LengthSquared() < 0.01f) return;

        // i wont lie ai made this idk shit about m*th

        float maxMoveThisFrame = EasingSpeed * (float)delta;

        float distance = remaining.Normalized().Length();
        float t = maxMoveThisFrame / distance;

        float eased = GetEasing(t);

        GlobalPosition = GlobalPosition.Lerp(targetPos, eased);

        if (SettingsNode.Instance.Debug)
        {
            Misc.PrintVar(targetPos);
            SettingsNode.Instance.DebugValues["targetPos"] = targetPos;
        }
    }

    private float GetEasing(float t)
    {
        return EasingType switch
        {
            EasingTypes.Linear => EasingFunctions.Linear(t),
            EasingTypes.InQuad => EasingFunctions.InQuad(t),
            EasingTypes.OutQuad => EasingFunctions.OutQuad(t),
            EasingTypes.InOutQuad => EasingFunctions.InOutQuad(t),
            EasingTypes.InCubic => EasingFunctions.InCubic(t),
            EasingTypes.OutCubic => EasingFunctions.OutCubic(t),
            EasingTypes.InOutCubic => EasingFunctions.InOutCubic(t),
            EasingTypes.InQuart => EasingFunctions.InQuart(t),
            EasingTypes.OutQuart => EasingFunctions.OutQuart(t),
            EasingTypes.InOutQuart => EasingFunctions.InOutQuart(t),
            EasingTypes.InQuint => EasingFunctions.InQuint(t),
            EasingTypes.OutQuint => EasingFunctions.OutQuint(t),
            EasingTypes.InOutQuint => EasingFunctions.InOutQuint(t),
            EasingTypes.InSine => EasingFunctions.InSine(t),
            EasingTypes.OutSine => EasingFunctions.OutSine(t),
            EasingTypes.InOutSine => EasingFunctions.InOutSine(t),
            EasingTypes.InExpo => EasingFunctions.InExpo(t),
            EasingTypes.OutExpo => EasingFunctions.OutExpo(t),
            EasingTypes.InOutExpo => EasingFunctions.InOutExpo(t),
            EasingTypes.InCirc => EasingFunctions.InCirc(t),
            EasingTypes.OutCirc => EasingFunctions.OutCirc(t),
            EasingTypes.InOutCirc => EasingFunctions.InOutCirc(t),
            EasingTypes.InElastic => EasingFunctions.InElastic(t),
            EasingTypes.OutElastic => EasingFunctions.OutElastic(t),
            EasingTypes.InOutElastic => EasingFunctions.InOutElastic(t),
            EasingTypes.InBack => EasingFunctions.InBack(t),
            EasingTypes.OutBack => EasingFunctions.OutBack(t),
            EasingTypes.InOutBack => EasingFunctions.InOutBack(t),
            EasingTypes.InBounce => EasingFunctions.InBounce(t),
            EasingTypes.OutBounce => EasingFunctions.OutBounce(t),
            EasingTypes.InOutBounce => EasingFunctions.InOutBounce(t),
            _ => t,
        };
    }
}
