using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;

namespace Scene.DragTest
{
    public class DragDropFieldManager
    {
        DropField _dropField1;
        DropField _dropField2;
        DragObject _dragObject;

        public DragDropFieldManager(DropField dropField1, DropField dropField2, DragObject dragObject)
        {
            _dropField1 = dropField1;
            _dropField2 = dropField2;
            _dragObject = dragObject;

            _dropField1.setOnReleasedFieldObject(onReleasedFieldObject);
            _dropField2.setOnReleasedFieldObject(onReleasedFieldObject);
            _dragObject.Injection(null);
        }

        public void onReleasedFieldObject(FieldObject releasedFieldObject, PointerEventData eventData)
        {
            // releasedFieldObject;
            // _dragObject.StartDrag(releasedFieldObject, eventData);
        }

        public async UniTask InitAsync()
        {
            var fieldObjects = await SpawnfieldObjectsAsync();
            foreach (var fieldObject in fieldObjects)
            {
                _dropField1.AddFieldObject(fieldObject);
            }
        }

        public async UniTask<IEnumerable<FieldObject>> SpawnfieldObjectsAsync()
        {
            var taskList = Enumerable
                .Range(0, 10)
                .Select(_ => CreateCardObject(_dropField1.transform));

            var DragObjectAry = await UniTask.WhenAll(taskList);

            return DragObjectAry;
        }

        async UniTask<FieldObject> CreateCardObject(Transform parent)
        {
            var fieldGameObject = await Addressables.InstantiateAsync("Assets/Prefabs/FieldObject.prefab", parent)
                .ToUniTask();
            var cardViewGameObject = await Addressables
                .InstantiateAsync("Assets/Prefabs/Views/CardView.prefab", fieldGameObject.transform).ToUniTask();

            var fieldObject = fieldGameObject.GetComponent<FieldObject>();
            var cardView = cardViewGameObject.GetComponent<IDragObjectView>();

            fieldObject.Injection(cardView);

            return fieldObject;
        }
    }
}