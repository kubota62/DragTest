using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DragObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;
    private Image image;
    private Vector3 originalPosition;
    private Transform originalParent;
    private IDropTarget currentTarget;

    // これを使うことで、毎回GCを発生させない
    private static readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        originalParent = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetParent(originalParent);
        originalPosition = rectTransform.position;
        if (image != null)
        {
            image.raycastTarget = false; // 自分をRaycast対象外にする
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                canvas.worldCamera, // OverlayならnullでもOK
                out localPoint))
        {
            rectTransform.localPosition = localPoint;
        }

        // UIレイキャスト
        raycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, raycastResults);

        IDropTarget newTarget = null;

        foreach (var result in raycastResults)
        {
            // 自分自身は無視
            if (result.gameObject == this.gameObject)
                continue;

            newTarget = result.gameObject.GetComponent<IDropTarget>();
            if (newTarget != null)
                break;
        }

        // ターゲットが変わったときだけ通知（無駄な呼び出し防止）
        if (newTarget != currentTarget)
        {
            currentTarget?.OnHoverExit(this.gameObject);
            newTarget?.OnHoverEnter(this.gameObject);
            currentTarget = newTarget;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentTarget != null)
        {
            currentTarget.OnDrop(gameObject);
            currentTarget.OnHoverExit(gameObject);
        }
        else
        {
            rectTransform.position = originalPosition;
        }

        if (image != null)
        {
            image.raycastTarget = true;
        }

        currentTarget = null;
    }
}
