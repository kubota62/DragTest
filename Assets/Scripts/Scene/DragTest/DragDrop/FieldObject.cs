using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Scene.DragTest;
using Unity.VisualScripting;

public class FieldObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public CardData Data { get; private set; }
    Action<FieldObject, PointerEventData> _onDragStart;
    Action<FieldObject, PointerEventData> _onDrag;
    Action<FieldObject, PointerEventData> _onDragEnd;

    IFieldObjectView _view;

    public void SetData(CardData data)
    {
        Data = data;
    }

    public void SetView(IFieldObjectView view)
    {
        _view = view;
        _view.SetParent(this.transform);
        GetComponent<RectTransform>().sizeDelta = _view.GetSize();
    }

    public void SetDragEvent(
        Action<FieldObject, PointerEventData> onDragStart,
        Action<FieldObject, PointerEventData> onDrag,
        Action<FieldObject, PointerEventData> onDragEnd)
    {
        _onDragStart = onDragStart;
        _onDrag = onDrag;
        _onDragEnd = onDragEnd;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _onDragStart.Invoke(this, eventData);
        _view?.OnBeginDrag(Data, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _onDrag.Invoke(this, eventData);
        _view?.OnDrag(Data, eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _onDragEnd.Invoke(this, eventData);
        _view?.OnEndDrag(Data, eventData);
    }
}