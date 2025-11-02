using Scene.DragTest;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IFieldObjectView
{
    void SetParent(Transform parent);
    void OnBeginDrag(DataContainer data, PointerEventData eventData);
    void OnDrag(DataContainer data, PointerEventData eventData);
    void OnEndDrag(DataContainer data, PointerEventData eventData);
}
