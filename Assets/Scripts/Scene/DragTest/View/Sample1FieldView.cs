using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class Sample1FieldView : IDropFieldView
    {
        List<CardData> _cards = new();

        // public async UniTask Init(List<DataContainer> datas, DropField dropField)
        // {
        //     _cards = datas.Select(v => v as CardData).ToList();
        //     _dropField1 = dropField;
        //     _dropField1.SetView(this);
        //     await _dropField1.Init(datas);
        //     
        //     var taskList = _cards
        //         .Select(data => CardView.Create(data, _dropField1.transform));
        //     await UniTask.WhenAll(taskList);
        // }
        
        public async UniTask<IEnumerable<IFieldObjectView>> Init(List<DataContainer> datas, Transform parent)
        {
            _cards = datas.Select(v => v as CardData).ToList();
            
            var taskList = _cards
                .Select(data => CardView.Create(data));
            return await UniTask.WhenAll(taskList);
        }
        
        public void OnAdd(DataContainer data)
        {
            if (data is CardData cardData)
            {
                _cards.Add(cardData);
            }
        }

        public void OnRemove(DataContainer data)
        {
            if (data is CardData cardData)
            {
                _cards.Remove(cardData);
            }
        }

        public void OnHoverEnter(DataContainer data)
        {
        }

        public void OnHoverExit(DataContainer data)
        {
        }
    }
}