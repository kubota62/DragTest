using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Scene.DragTest;

public class DragObject : MonoBehaviour
{
    public DataContainer Data { get; private set; }
    
    Canvas _canvas;
    RectTransform _rectTransform;
    Vector3 _originalPosition;
    Transform _originalParent;
    bool _isDragging;
    
    DropField _originalDropTarget;
    DropField _currentDropTarget;

    IDragObjectViewController _viewController;
    
    // これを使うことで、毎回GCを発生させない
    static readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();
    
    public void Init(DataContainer data, IDragObjectViewController viewController)
    {
        Data = data;
        _viewController = viewController;
    }

    protected virtual void Awake()
    {
        _isDragging = false;
        
        _canvas = GetComponentInParent<Canvas>();
        _rectTransform = GetComponent<RectTransform>();
        var image = GetComponent<Image>();
        if (image != null)
        {
            image.raycastTarget = false; // 自分をRaycast対象外にする
        }

        _originalParent = transform.parent;
    }

    public void OnBeginDrag(FieldObject fieldObject, PointerEventData eventData, DropField dropField)
    {
        transform.SetParent(_originalParent);
        _originalDropTarget = dropField;
        _originalPosition = _rectTransform.position;
        
        _viewController?.OnBeginDrag(Data, eventData);
    }

    public void OnDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                _canvas.transform as RectTransform,
                eventData.position,
                _canvas.worldCamera,
                out Vector3 worldPoint
            ))
        {
            _rectTransform.position = worldPoint;
        }

        var newDropTarget = GetHitDropTarget(eventData);

        // ターゲットが変わったときだけ通知（無駄な呼び出し防止）
        if (newDropTarget != _currentDropTarget)
        {
            _currentDropTarget?.OnHoverExit(fieldObject);
            newDropTarget?.OnHoverEnter(fieldObject);
            _currentDropTarget = newDropTarget;
        }
        
        _viewController?.OnDrag(Data, eventData);
    }
    
    public void OnEndDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        if (_currentDropTarget != null)
        {
            _originalDropTarget.OnRemove(fieldObject);
            _currentDropTarget.OnDrop(fieldObject);
            _currentDropTarget.OnHoverExit(fieldObject);
            _currentDropTarget = null;
        }
        
        _rectTransform.position = _originalPosition;
        
        _viewController?.OnEndDrag(Data, eventData);
    }

    DropField GetHitDropTarget(PointerEventData eventData)
    {
        // UIレイキャスト
        _raycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, _raycastResults);

        DropField hitDropTarget = null;
        foreach (var result in _raycastResults)
        {
            // 自分自身は無視
            if (result.gameObject == this.gameObject)
                continue;

            hitDropTarget = result.gameObject.GetComponent<DropField>();
            if (hitDropTarget != null)
            {
                break;
            }
        }

        return hitDropTarget;
    }
}
