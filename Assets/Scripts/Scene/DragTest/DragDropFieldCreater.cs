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
        DropField _dropField3;
        DragObject _dragObject;

        public DragDropFieldCreater(DropField dropField1, DropField dropField2, DropField dropField3, DragObject dragObject)
        {
            _dropField1 = dropField1;
            _dropField2 = dropField2;
            _dropField3 = dropField3;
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
                    int num = index % 5 + 1;
                    return new CardData(id: index + 1, color, num);
                });

            await UniTask.WhenAll(new[]
            {
                _dropField1.Init(cardList.Select(data => data as DataContainer)),
                _dropField2.Init(new List<DataContainer>()),
                _dropField3.Init(new List<DataContainer>()),
            });
        }
    }
}