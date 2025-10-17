using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Scene.DragTest;
using Systems.Addressable;
using UnityEngine.AddressableAssets;

public class DragTestScene : SceneBase
{
    DragDropFieldManager _cardDragManager;
    
    [SerializeField]
    private DropField dropField1;

    [SerializeField]
    private DropField dropField2;

    [SerializeField]
    private DragObject dragObject;
    
    protected override async UniTaskVoid OnAwake()
    {
        _cardDragManager = new(dropField1, dropField2, dragObject);
    }

    protected override async UniTaskVoid OnStart()
    {
        await AddressableInitializer.EnsureInitializedAsync();

        await _cardDragManager.InitAsync();
    }

    protected override void OnUpdate()
    {
        
    }
}