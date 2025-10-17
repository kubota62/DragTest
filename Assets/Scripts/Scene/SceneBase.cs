using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class SceneBase : MonoBehaviour
{
    async UniTaskVoid Awake()
    {
        OnAwake();
    }
    
    async UniTaskVoid Start()
    {
        OnStart();
    }

    void Update()
    {
        OnUpdate();
    }
    
    protected virtual async UniTaskVoid OnAwake() { }
    protected virtual async UniTaskVoid OnStart(){ }
    protected virtual void OnUpdate(){ }
}