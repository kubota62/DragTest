using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public class LayoutDropFIeld : MonoBehaviour, IDropTarget
{
    [SerializeField]
    private LayoutGroup layout;
    
    public void OnHoverEnter(GameObject dragObject)
    {
        Debug.Log($"OnEnter:{dragObject.name}");
    }

    public void OnHoverExit(GameObject dragObject)
    {
        Debug.Log($"OnLeave:{dragObject.name}");
    }
    
    public void OnDrop(GameObject dragObject)
    {
        Debug.Log($"OnDrop:{dragObject.name}");
        
        // Layoutの子に設定
        dragObject.transform.SetParent(layout.gameObject.transform);
    }
}
