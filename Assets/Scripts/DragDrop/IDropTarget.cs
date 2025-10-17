using UnityEngine;

public interface IDropTarget
{
    public void OnHoverEnter(FieldObject fieldObject);
    public void OnHoverExit(FieldObject fieldObject);
    public void OnDrop(FieldObject fieldObject);
}
