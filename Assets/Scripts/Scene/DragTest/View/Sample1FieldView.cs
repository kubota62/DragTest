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
        
        public void Init(List<DataContainer> datas)
        {
            _cards = datas.Select(v => v as CardData).ToList();
        }
        
        public async UniTask<IFieldObjectView> CreateFieldObjectView(DataContainer data, Transform parent)
        {
            return await CardView.Create(data as CardData);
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