using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Scene.DragTest
{
    public class DragDropFieldCreater
    {
        DropField _dropField1;
        DropField _dropField2;
        DragObject _dragObject;

        public DragDropFieldCreater(DropField dropField1, DropField dropField2, DragObject dragObject)
        {
            _dropField1 = dropField1;
            _dropField2 = dropField2;
            _dragObject = dragObject;
        }

        public async UniTask InitAsync()
        {
            var cardList = Enumerable
                .Range(0, 10)
                .Select(index =>
                {
                    var color = new Color(
                        Random.value, // R（0〜1）
                        Random.value, // G
                        Random.value, // B
                        1f // Alpha（不透明）
                    );
                    return new CardData(id: index + 1, color);
                });

            await UniTask.WhenAll(new[]
            {
                _dropField1.Init(cardList.Select(data => data as DataContainer).ToList(), new Sample1FieldView()),
                _dropField2.Init(cardList.Select(data => data as DataContainer).ToList(), new Sample1FieldView()),
            });
            
            
            
        // var fieldObjects = await SpawnFieldObjectsAsync();
            // int index = 0;
            // foreach (var fieldObject in fieldObjects)
            // {
            // var color = new Color(
            //     Random.value, // R（0〜1）
            //     Random.value, // G
            //     Random.value, // B
            //     1f // Alpha（不透明）
            // );
            // fieldObject.Init(new CardData(
            //     id:index + 1,
            //     color
            // ));
            //     _dropField1.AddFieldObject(fieldObject);
            //     index++;
            // }
            //
            // _dropField1.Init(new Sample1FieldView());
            // _dropField2.Init(new Sample1FieldView());
        }

        // async UniTask<IEnumerable<FieldObject>> SpawnFieldObjectsAsync()
        // {
        //     var taskList = Enumerable
        //         .Range(0, 10)
        //         .Select(_ => CreateCardObject(_dropField1.transform));
        //
        //     var DragObjectAry = await UniTask.WhenAll(taskList);
        //
        //     return DragObjectAry;
        // }
        //
        // async UniTask<FieldObject> CreateCardObject(Transform parent)
        // {
        //     var fieldGameObject = await Addressables.InstantiateAsync("Assets/Prefabs/FieldObject.prefab", parent)
        //         .ToUniTask();
        //     var viewObject = await Addressables.InstantiateAsync("Assets/Prefabs/Views/CardView.prefab", fieldGameObject.transform)
        //         .ToUniTask();
        //     
        //     var fieldObject = fieldGameObject.GetComponent<FieldObject>();
        //     var cardView = fieldGameObject.GetComponent<CardView>();
        //     
        //     return fieldGameObject.GetComponent<FieldObject>();
        // }
    }
}