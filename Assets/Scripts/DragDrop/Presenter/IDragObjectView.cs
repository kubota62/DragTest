using Scene.DragTest;
using UnityEngine.EventSystems;

public interface IDragObjectViewController
{
    void OnBeginDrag(DataContainer data, PointerEventData eventData);
    void OnDrag(DataContainer data, PointerEventData eventData);
    void OnEndDrag(DataContainer data, PointerEventData eventData);
}
