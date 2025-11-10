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
    
    List<DataContainer> _datas = new();
    List<FieldObject> _fieldObjects = new();
    
    IDropFieldView _view;
    
    public void Awake()
    {
        _view = _viewObject.GetComponent<IDropFieldView>();
    }
    
    public async UniTask Init(List<DataContainer> datas)
    {
        _datas = datas;
        
        await Refresh();
    }

    public async UniTask Refresh()
    {
        var len = _fieldObjects.Count;
        for (var i = len - 1; i >= 0; i--)
        {
            var fieldObject = _fieldObjects[i];
            RemoveFieldObject(fieldObject);
            GameObject.Destroy(fieldObject.gameObject);;
        }

        _fieldObjects.Clear();
        await SpawnFieldObjectsAsync();
    }

    async UniTask SpawnFieldObjectsAsync()
    {
        var taskList = _datas
            .Select(data => CreateFieldObject(data, this.transform));
        var objects =  await UniTask.WhenAll(taskList);

        foreach (var obj in objects)
        {
            AddFieldObject(obj);
        }
    }

    async UniTask<FieldObject> CreateFieldObject(DataContainer data, Transform parent)
    {
        var fieldGameObject = await Addressables.InstantiateAsync("Assets/Prefabs/FieldObject.prefab", parent)
            .ToUniTask();
        var fieldObjectView = await _view.CreateFieldObjectView(data, fieldGameObject.transform);
        
        var fieldObject = fieldGameObject.GetComponent<FieldObject>();
        fieldObject.SetData(data);
        fieldObject.SetView(fieldObjectView);
        return fieldObject;
    }
    
    void AddFieldObject(FieldObject fieldObject)
    {
        fieldObject.transform.SetParent(_view.GetFieldObjectRoot());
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
        // RemoveFieldObject(fieldObject);
        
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
        _datas.Add(fieldObject.Data);
        Refresh().Forget();
    }
    
    public void OnRemove(FieldObject fieldObject)
    {
        _datas.Remove(fieldObject.Data);
        RemoveFieldObject(fieldObject);
        GameObject.Destroy(fieldObject.gameObject);;
    }
}
