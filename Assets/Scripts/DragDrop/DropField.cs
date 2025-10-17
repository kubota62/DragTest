using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public class DropField : MonoBehaviour, IDropTarget
{
    [SerializeField]
    private GameObject _rootOfDragObjects;
    
    [SerializeField]
    private DragObject _dragObject;
    
    private Action<FieldObject, PointerEventData> _onAddedFieldObject;
    private Action<FieldObject, PointerEventData> _onRemovedFieldObject;
    
    private List<FieldObject> fieldObjects = new();
    
    public void setOnReleasedFieldObject(Action<FieldObject, PointerEventData> onReleasedFieldObject)
    {
        _onAddedFieldObject = onReleasedFieldObject;
    }
    
    public void AddFieldObject(FieldObject fieldObject)
    {
        fieldObject.transform.SetParent(_rootOfDragObjects.transform);
        fieldObject.SetDragEvent(OnDragStart, OnDrag, OnDragEnd);
        fieldObjects.Add(fieldObject);
    }
    
    void RemoveFieldObject(FieldObject fieldObject)
    {
        fieldObjects.Remove(fieldObject);
    }
    
    void OnDragStart(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"OnDragStart:{fieldObject.name}");
        RemoveFieldObject(fieldObject);
        
        _onAddedFieldObject.Invoke(fieldObject, eventData);
        
        _dragObject.OnBeginDrag(fieldObject, eventData);
    }
    
    void OnDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"OnDrag:{fieldObject.name}");
        RemoveFieldObject(fieldObject);
        
        _onAddedFieldObject.Invoke(fieldObject, eventData);
        
        _dragObject.OnDrag(fieldObject, eventData);
    }
    
    void OnDragEnd(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"OnDragEnd:{fieldObject.name}");
        RemoveFieldObject(fieldObject);
        
        _onAddedFieldObject.Invoke(fieldObject, eventData);
        
        _dragObject.OnEndDrag(fieldObject, eventData);
    }
    
    public void OnHoverEnter(FieldObject fieldObject)
    {
        Debug.Log($"OnEnter:{fieldObject.name}");
    }

    public void OnHoverExit(FieldObject fieldObject)
    {
        Debug.Log($"OnLeave:{fieldObject.name}");
    }
    
    public void OnDrop(FieldObject fieldObject)
    {
        Debug.Log($"OnDrop:{fieldObject.name}");
        
        fieldObject.transform.SetParent(_rootOfDragObjects.gameObject.transform);
    }
}
