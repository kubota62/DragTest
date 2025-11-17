using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Scene.DragTest.DragDrop;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Scene.DragTest
{
    public class DragDropFieldCreater
    {
        CardDropField _DropFieldBase1;
        CardDropField _DropFieldBase2;
        CardDropField _DropFieldBase3;
        DragObject _dragObject;

        public DragDropFieldCreater(CardDropField DropFieldBase1, CardDropField DropFieldBase2, CardDropField DropFieldBase3, DragObject dragObject)
        {
            _DropFieldBase1 = DropFieldBase1;
            _DropFieldBase2 = DropFieldBase2;
            _DropFieldBase3 = DropFieldBase3;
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
                _DropFieldBase1.Init(cardList),
                _DropFieldBase2.Init(new List<CardData>()),
                _DropFieldBase3.Init(new List<CardData>()),
            });
        }
    }
}