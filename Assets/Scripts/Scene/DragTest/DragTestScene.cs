using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Scene.DragTest;
using Systems.Addressable;
using Unity.VisualScripting;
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
    
    [SerializeField]
    private FieldView fieldView1;

    [SerializeField]
    private FieldView1 fieldView2;

    [SerializeField]
    private FieldView2 fieldView3;

    [SerializeField]
    private Button button;
    
    protected override async UniTaskVoid OnAwake()
    {
        button.onClick.AddListener(OnButtonClick);
        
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

    void OnButtonClick()
    {
        Debug.Log($"Field1:{fieldView1.GetDeckData().ToString()}");
        Debug.Log($"Field2:{fieldView2.GetDeckData().ToString()}");
        Debug.Log($"Field3:{fieldView3.GetDeckData().ToString()}");
    }
}