namespace SGTV3.Interfaces;

public interface ISelectable
{
    string SelectionText { get; }
    void OnHoverChanged(bool hovered) { }
    void OnSelectedChanged(bool selected) { }
}