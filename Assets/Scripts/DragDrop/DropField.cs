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
    GameObject _rootOfDragObjects;
    
    [SerializeField]
    DragObject _dragObject;
    
    List<DataContainer> _datas = new();
    List<FieldObject> _fieldObjects = new();
    
    IDropFieldView _view;
    
    public async UniTask Init(List<DataContainer> datas, IDropFieldView view)
    {
        _datas = datas;
        _view = view;
        var views = await view.Init(datas, this.transform);
        var objects = await SpawnFieldObjectsAsync();

        foreach (var pair in views.Zip(objects, (a, b) => (a, b)))
        {
            pair.b.SetView(pair.a);
        }
    }
        
    async UniTask<IEnumerable<FieldObject>> SpawnFieldObjectsAsync()
    {
        var taskList = _datas
            .Select(data => CreateFieldObject(data, this.transform));
        return await UniTask.WhenAll(taskList);
    }

    async UniTask<FieldObject> CreateFieldObject(DataContainer data, Transform parent)
    {
        var fieldGameObject = await Addressables.InstantiateAsync("Assets/Prefabs/FieldObject.prefab", parent)
            .ToUniTask();
        var fieldObject = fieldGameObject.GetComponent<FieldObject>();
        fieldObject.SetData(data);

        AddFieldObject(fieldObject);
        return fieldObject;
    }
    
    void AddFieldObject(FieldObject fieldObject)
    {
        fieldObject.transform.SetParent(_rootOfDragObjects.transform);
        fieldObject.SetDragEvent(OnBeginDrag, OnDrag, OnEndDrag);
        _fieldObjects.Add(fieldObject);
        _view?.OnAdd(fieldObject.Data);
    }
    
    void RemoveFieldObject(FieldObject fieldObject)
    {
        _fieldObjects.Remove(fieldObject);
        _view?.OnRemove(fieldObject.Data);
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
        RemoveFieldObject(fieldObject);
        
        // ドラッグオブジェクトへ通知
        _dragObject.OnBeginDrag(fieldObject, eventData);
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
        Debug.Log($"DropField OnDrop:{fieldObject.name}");
        AddFieldObject(fieldObject);
    }
}
