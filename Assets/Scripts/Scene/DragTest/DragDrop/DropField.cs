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
    private static readonly string FieldObjectAssressablePath = "Assets/Prefabs/FieldObject.prefab";
    
    [SerializeField]
    DragObject _dragObject;
    
    [SerializeField]
    GameObject _viewObject;
    
    [SerializeField]
    AssetReference _fieldObjectViewPrefab;
    
    DeckData _deckData = new();
    
    IDropFieldView _view;
    
    public DeckData GetDeckData() => _deckData;
    
    public void Awake()
    {
        _view = _viewObject.GetComponent<IDropFieldView>();
    }
    
    public async UniTask Init(IEnumerable<CardData> datas)
    {
        _deckData = new (datas);
        await Refresh();
    }

    public async UniTask Refresh()
    {
        for (int i = 0; i < _viewObject.transform.childCount; i++)
        {
            var fieldObject = _viewObject.transform.GetChild(i);
            GameObject.Destroy(fieldObject.gameObject);;
        }

        await SpawnFieldObjectsAsync();
    }

    async UniTask SpawnFieldObjectsAsync()
    {
        var taskList = _deckData.Cards
            .Select(data => CreateFieldObject(data));
        var objects =  await UniTask.WhenAll(taskList);
    }

    async UniTask<FieldObject> CreateFieldObject(CardData data)
    {
        var fieldGameObject = await Addressables.InstantiateAsync(FieldObjectAssressablePath, _viewObject.transform)
            .ToUniTask();
        
        var obj = await Addressables.InstantiateAsync(_fieldObjectViewPrefab, fieldGameObject.transform).ToUniTask();
        var iFieldObjectView = obj.GetComponent<IFieldObjectView>();
        iFieldObjectView.SetCardData(data);
        
        var fieldObject = fieldGameObject.GetComponent<FieldObject>();
        fieldObject.SetData(data);
        fieldObject.SetView(iFieldObjectView);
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
        if (fieldObject.Data is CardData cardData)
        {
            _deckData.AddCard(new(cardData.Id, cardData.Coler, 1));
        }
        
        _view?.OnDrop(fieldObject.Data);
        
        Refresh().Forget();
    }
    
    public void OnRemove(FieldObject fieldObject)
    {
        GameObject.Destroy(fieldObject.gameObject);
        if (fieldObject.Data is CardData cardData)
        {
            _deckData.RemoveCard(new(cardData.Id, cardData.Coler, 1));
        }
        
        _view?.OnRemove(fieldObject.Data);
        
        Refresh().Forget();
    }
}
