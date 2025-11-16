using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Scene.DragTest;
using UnityEngine;

public interface IDropFieldView
{
    void OnAdd(CardData data);
    void OnRemove(CardData data);
    void OnHoverEnter(CardData data);
    void OnHoverExit(CardData data);
}