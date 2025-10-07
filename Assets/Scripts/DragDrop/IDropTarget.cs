using UnityEngine;

public interface IDropTarget
{
    public void OnHoverEnter(GameObject dragObject);
    public void OnHoverExit(GameObject dragObject);
    public void OnDrop(GameObject dragObject);
}
