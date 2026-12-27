
using Godot;

namespace SGTV3.Interfaces;

public interface IDraggable3D
{
    bool CanDrag { get; }
    void BeginDrag(Vector3 hitPoint) { }
    void UpdateDrag(Vector3 planePoint) { }
    void EndDrag() { }
}