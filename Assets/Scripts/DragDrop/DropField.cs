using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cysharp.Threading.Tasks;
using Scene.DragTest;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public class DropField : MonoBehaviour
{
    [SerializeField]
    DragObject _dragObject;
    
    [SerializeField]
    GameObject _viewObject;
    
    IDropFieldView _view;
    
    public void Awake()
    {
        _view = _viewObject.GetComponent<IDropFieldView>();
    }
    
    public async UniTask Init(IEnumerable<DataContainer> datas)
    {
        _view.Init(datas);
        await Refresh();
    }

    public async UniTask Refresh()
    {
        for (int i = 0; i < _view.GetFieldObjectRoot().childCount; i++)
        {
            var fieldObject = _view.GetFieldObjectRoot().GetChild(i);
            GameObject.Destroy(fieldObject.gameObject);;
        }

        await SpawnFieldObjectsAsync();
    }

    async UniTask SpawnFieldObjectsAsync()
    {
        var taskList = _view.GetDataList()
            .Select(data => CreateFieldObject(data));
        var objects =  await UniTask.WhenAll(taskList);
    }

    async UniTask<FieldObject> CreateFieldObject(DataContainer data)
    {
        var fieldGameObject = await Addressables.InstantiateAsync("Assets/Prefabs/FieldObject.prefab", _view.GetFieldObjectRoot())
            .ToUniTask();
        var fieldObjectView = await _view.CreateFieldObjectView(data, fieldGameObject.transform);
        
        var fieldObject = fieldGameObject.GetComponent<FieldObject>();
        fieldObject.SetData(data);
        fieldObject.SetView(fieldObjectView);
        fieldObject.SetDragEvent(OnBeginDrag, OnDrag, OnEndDrag);
        return fieldObject;
    }
    
    public void OnHoverEnter(FieldObject fieldObject)
    {
        Debug.Log($"DropField OnEnter:{fieldObject.name}");
        _view?.OnHoverEnter(fieldObject.Data);
    }

    public void OnHoverExit(FieldObject fieldObject)
    {
        Debug.Log($"DropField OnLeave:{fieldObject.name}");
        _view?.OnHoverExit(fieldObject.Data);
    }
    
    void OnBeginDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"DropField OnDragStart:{fieldObject.name}");
        
        // ドラッグオブジェクトへ通知
        _dragObject.OnBeginDrag(fieldObject, eventData, this);
    }
    
    void OnDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"DropField OnDrag:{fieldObject.name}");
        
        // ドラッグオブジェクトへ通知
        _dragObject.OnDrag(fieldObject, eventData);
    }
    
    void OnEndDrag(FieldObject fieldObject, PointerEventData eventData)
    {
        Debug.Log($"DropField OnDragEnd:{fieldObject.name}");
        
        // ドラッグオブジェクトへ通知
        _dragObject.OnEndDrag(fieldObject, eventData);
    }
    
    public void OnDrop(FieldObject fieldObject)
    {
        fieldObject.SetDragEvent(OnBeginDrag, OnDrag, OnEndDrag);
        _view?.OnAdd(fieldObject.Data);
        Refresh().Forget();
    }
    
    public void OnRemove(FieldObject fieldObject)
    {
        GameObject.Destroy(fieldObject.gameObject);
        _view?.OnRemove(fieldObject.Data);
        
        Refresh().Forget();
    }
}
