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
    DragDropFieldCreater _dragDropFieldCreater;
    
    [SerializeField]
    private DropField dropField1;

    [SerializeField]
    private DropField dropField2;

    [SerializeField]
    private DropField dropField3;

    [SerializeField]
    private DragObject dragObject;
    
    protected override async UniTaskVoid OnAwake()
    {
        _dragDropFieldCreater = new(dropField1, dropField2, dropField3, dragObject);
    }

    protected override async UniTaskVoid OnStart()
    {
        await AddressableInitializer.EnsureInitializedAsync();

        await _dragDropFieldCreater.InitAsync();
    }

    protected override void OnUpdate()
    {
        
    }
}