using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class FieldObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Canvas _canvas;
    private RectTransform _rectTransform;
    private Image _image;
    
    private IDropTarget _currentDropTarget;

    private IDragObjectView _dragObjectView;
    
    private Action<FieldObject, PointerEventData> _onDragStart;
    private Action<FieldObject, PointerEventData> _onDrag;
    private Action<FieldObject, PointerEventData> _onDragEnd;
    
    public void Injection(IDragObjectView dragObjectView)
    {
        _dragObjectView = dragObjectView;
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
        Debug.Log($"OnBeginDrag:{name}");
        _onDragStart.Invoke(this, eventData);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log($"OnDrag:{name}");
        _onDrag.Invoke(this, eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log($"OnEndDrag:{name}");
        _onDragEnd.Invoke(this, eventData);
    }
}
