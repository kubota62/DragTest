using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;

namespace Scene.DragTest.DragDrop
{
    /// <summary>
    /// ドラッグ&ドロップフィールドの基底クラス
    /// 汎用的なドラッグドロップの処理のみを担当
    /// </summary>
    public abstract class DropFieldBase : MonoBehaviour
    {
        private static readonly string FieldObjectAddressablePath = "Assets/Prefabs/FieldObject.prefab";

        [SerializeField]
        protected DragObject _dragObject;

        [SerializeField]
        protected GameObject _viewObject;

        [SerializeField]
        protected AssetReference _fieldObjectViewPrefab;

        protected virtual void Awake()
        {
            OnAwake();
        }

        /// <summary>
        /// 子クラスでAwake時の初期化処理を実装
        /// </summary>
        protected virtual void OnAwake() { }

        /// <summary>
        /// FieldObjectを生成する
        /// </summary>
        protected async UniTask<FieldObject> CreateFieldObject<TData>(TData data) where TData : class
        {
            var fieldGameObject = await Addressables.InstantiateAsync(FieldObjectAddressablePath, _viewObject.transform)
                .ToUniTask();

            var obj = await Addressables.InstantiateAsync(_fieldObjectViewPrefab, fieldGameObject.transform).ToUniTask();
            var iFieldObjectView = obj.GetComponent<IFieldObjectView>();

            var fieldObject = fieldGameObject.GetComponent<FieldObject>();
            fieldObject.Init(iFieldObjectView, data);
            fieldObject.SetDragEvent(OnBeginDrag, OnDrag, OnEndDrag);

            return fieldObject;
        }

        /// <summary>
        /// すべてのFieldObjectを削除
        /// </summary>
        protected void ClearAllFieldObjects()
        {
            for (int i = 0; i < _viewObject.transform.childCount; i++)
            {
                var fieldObject = _viewObject.transform.GetChild(i);
                GameObject.Destroy(fieldObject.gameObject);
            }
        }

        /// <summary>
        /// FieldObjectがホバーされた時の処理（子クラスでオーバーライド可能）
        /// </summary>
        public virtual void OnHoverEnter(FieldObject fieldObject)
        {
            Debug.Log($"DropField OnEnter:{fieldObject.name}");
        }

        /// <summary>
        /// FieldObjectのホバーが外れた時の処理（子クラスでオーバーライド可能）
        /// </summary>
        public virtual void OnHoverExit(FieldObject fieldObject)
        {
            Debug.Log($"DropField OnLeave:{fieldObject.name}");
        }

        /// <summary>
        /// ドラッグ開始時の処理
        /// </summary>
        protected virtual void OnBeginDrag(FieldObject fieldObject, PointerEventData eventData)
        {
            Debug.Log($"DropField OnDragStart:{fieldObject.name}");
            _dragObject.OnBeginDrag(fieldObject, eventData, this);
        }

        /// <summary>
        /// ドラッグ中の処理
        /// </summary>
        protected virtual void OnDrag(FieldObject fieldObject, PointerEventData eventData)
        {
            Debug.Log($"DropField OnDrag:{fieldObject.name}");
            _dragObject.OnDrag(fieldObject, eventData);
        }

        /// <summary>
        /// ドラッグ終了時の処理
        /// </summary>
        protected virtual void OnEndDrag(FieldObject fieldObject, PointerEventData eventData)
        {
            Debug.Log($"DropField OnDragEnd:{fieldObject.name}");
            _dragObject.OnEndDrag(fieldObject, eventData);
        }

        /// <summary>
        /// FieldObjectがドロップされた時の処理（子クラスで実装）
        /// </summary>
        public abstract void OnDrop(FieldObject fieldObject);

        /// <summary>
        /// FieldObjectが削除される時の処理（子クラスで実装）
        /// </summary>
        public abstract void OnRemove(FieldObject fieldObject);
    }
}
