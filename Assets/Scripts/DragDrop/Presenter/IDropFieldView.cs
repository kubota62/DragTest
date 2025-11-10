using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Scene.DragTest;
using UnityEngine;

public interface IDropFieldView
{
    void Init(List<DataContainer> datas);
    Transform GetFieldObjectRoot();
    UniTask<IFieldObjectView> CreateFieldObjectView(DataContainer data, Transform parent);
    void OnAdd(DataContainer data);
    void OnRemove(DataContainer data);
    void OnHoverEnter(DataContainer data);
    void OnHoverExit(DataContainer data);
}