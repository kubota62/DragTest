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
    public class FieldView1 : MonoBehaviour, IDropFieldView
    {
        Image _image;
        Color _originalColor;
        List<CardData> _cards = new();

        private void Awake()
        {
            _image = GetComponent<Image>();
            _originalColor = _image.color;
        }
        
        public void Init(List<DataContainer> datas)
        {
            _cards = datas.Select(v => v as CardData).ToList();
        }

        public Transform GetFieldObjectRoot()
        {
            return this.transform;
        }
        
        public async UniTask<IFieldObjectView> CreateFieldObjectView(DataContainer data, Transform parent)
        {
            return await CardView1.Create(data as CardData);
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
            if (_cards.Any(card => card.Id == data.Id) is false)
            {
                _image.color = Color.white;
            }
        }

        public void OnHoverExit(DataContainer data)
        {
            _image.color = _originalColor;
        }
    }
}