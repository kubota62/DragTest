using Scene.DragTest;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IFieldObjectView
{
    Vector3 GetSize();
    void SetCardData(CardData cardData);
    void SetParent(Transform parent);
    void OnBeginDrag(CardData data, PointerEventData eventData);
    void OnDrag(CardData data, PointerEventData eventData);
    void OnEndDrag(CardData data, PointerEventData eventData);
}
