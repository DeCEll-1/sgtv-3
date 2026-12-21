using Godot;
using SGTV3.Settings;

namespace SGTV3.SystemView.UI;

public partial class SubViewportValues : Label
{
    public override void _Ready()
    {
        base._Ready();
        Text = "";
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (SettingsNode.Instance.Debug == false) return;
        Text =
            $"""
                targetPos: {SettingsNode.Instance.DebugValues["targetPos"] ?? ""}
                ISelectionItem: {SettingsNode.Instance.DebugValues["ISelectionItem"] ?? "null"}
            """;


    }

}
