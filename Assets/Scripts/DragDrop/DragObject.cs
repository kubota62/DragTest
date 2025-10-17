using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DragObject : MonoBehaviour
{
    private Canvas _canvas;
    private RectTransform _rectTransform;
    private Vector3 _originalPosition;
    private Transform _originalParent;
    
    private bool _isDragging;
    
    private IDropTarget _currentDropTarget;

    private IDragObjectView _dragObjectView;
    
    // これを使うことで、毎回GCを発生させない
    private static readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();
    
    public void Injection(IDragObjectView dragObjectView)
    {
        _dragObjectView = dragObjectView;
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

    public void OnBeginDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        transform.SetParent(_originalParent);
        _originalPosition = _rectTransform.position;

        if (_dragObjectView != null)
        {
            _dragObjectView.OnBeginDrag(eventData);
        }
    }

    public void OnDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"OnDrag:{name}");
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                _canvas.transform as RectTransform,
                eventData.position,
                _canvas.worldCamera,
                out Vector3 worldPoint
            ))
        {
            _rectTransform.position = worldPoint;
            Debug.Log($"OnDrag:{worldPoint}");
        }

        var newDropTarget = GetHitDropTarget(eventData);

        // ターゲットが変わったときだけ通知（無駄な呼び出し防止）
        if (newDropTarget != _currentDropTarget)
        {
            _currentDropTarget?.OnHoverExit(fieldObject);
            newDropTarget?.OnHoverEnter(fieldObject);
            _currentDropTarget = newDropTarget;
        }
        
        if (_dragObjectView != null)
        {
            _dragObjectView.OnDrag(eventData);
        }
    }
    
    public void OnEndDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"OnEndDrag:{name}");
        if (_currentDropTarget != null)
        {
            _currentDropTarget.OnDrop(fieldObject);
            _currentDropTarget.OnHoverExit(fieldObject);
            _currentDropTarget = null;
        }
        
        _rectTransform.position = _originalPosition;

        if (_dragObjectView != null)
        {
            _dragObjectView.OnEndDrag(eventData);
        }
    }

    IDropTarget GetHitDropTarget(PointerEventData eventData)
    {
        // UIレイキャスト
        _raycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, _raycastResults);

        IDropTarget hitDropTarget = null;
        foreach (var result in _raycastResults)
        {
            // 自分自身は無視
            if (result.gameObject == this.gameObject)
                continue;

            hitDropTarget = result.gameObject.GetComponent<IDropTarget>();
            if (hitDropTarget != null)
            {
                break;
            }
        }

        return hitDropTarget;
    }
}
