using Godot;
using System.IO;

namespace SGTV3.Settings;

public partial class SettingsNode : Node
{
    public static SettingsNode Instance { get; private set; }
    public enum EasingTypes
    {
        Linear,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic, InOutCubic,
        InQuart, OutQuart, InOutQuart,
        InQuint, OutQuint, InOutQuint,
        InSine, OutSine, InOutSine,
        InExpo, OutExpo, InOutExpo,
        InCirc, OutCirc, InOutCirc,
        InElastic, OutElastic, InOutElastic,
        InBack, OutBack, InOutBack,
        InBounce, OutBounce, InOutBounce,
    }

    [Signal]
    public delegate void SettingsChangedEventHandler();

    private EasingTypes _easingType = EasingTypes.InOutQuint;
    [Export]
    public EasingTypes EasingType
    {
        get => _easingType;
        set
        {
            if (_easingType == value) return;
            _easingType = value;
            EmitSignal(SignalName.SettingsChanged);
        }
    }

    private bool _debug = true;
    [Export]
    public bool Debug
    {
        get => _debug;
        set
        {
            if (_debug == value) return;
            _debug = value;
            EmitSignal(SignalName.SettingsChanged);
        }
    }

    public DirectoryInfo GameRoot { get; private set; }

    // Keep dictionary private/read-only or wrap access so callers don't swap the reference
    public NonNullSafeDictionary<string, object> DebugValues { get; } = new();

    public override void _EnterTree()
    {
        if (Instance != null && Instance != this)
        {
            GD.PushWarning($"{nameof(SettingsNode)} already exists; removing duplicate.");
            QueueFree();
            return;
        }

        Instance = this;
        GameRoot = new DirectoryInfo(ProjectSettings.GlobalizePath("res://"));
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }
}
