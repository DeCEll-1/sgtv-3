using Godot;
using SGTV3.Settings;
using System;

namespace SGTV3.UI.Windows.SettingsMenu;

public partial class EasingTypeMenuButton : MenuButton
{
    public override void _Ready()
    {
        base._Ready();

        Text = "Easing Type: " + SettingsNode.Instance?.EasingType ?? "Unselected";
        GetPopup().IdPressed += _IDPressed;
        foreach (var item in Enum.GetValues<SettingsNode.EasingTypes>())
        {
            GetPopup().AddItem(item.ToString(), id: (int)item);
        }
    }

    public void _IDPressed(long id)
    {
        SettingsNode.Instance.EasingType = (SettingsNode.EasingTypes)id;
        Text = "Easing Type: " + SettingsNode.Instance.EasingType;
    }
}
