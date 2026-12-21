namespace SGTV3.Interfaces;

public interface ISelectable
{
    void OnSelected() { }
    void OnHoverEnter() { }
    void OnHoverExit() { }
    string GetSelectionText() => "undefined";
}
