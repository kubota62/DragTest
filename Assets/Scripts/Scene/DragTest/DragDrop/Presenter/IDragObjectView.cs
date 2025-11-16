using Scene.DragTest;
using UnityEngine.EventSystems;

public interface IDragObjectView
{
    void OnBeginDrag(CardData data, PointerEventData eventData);
    void OnDrag(CardData data, PointerEventData eventData);
    void OnEndDrag(CardData data, PointerEventData eventData);
}
