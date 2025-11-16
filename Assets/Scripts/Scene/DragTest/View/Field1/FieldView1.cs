using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class FieldView1 : MonoBehaviour, IDropFieldView
    {
        [SerializeField]
        Image _image;
        
        Color _originalColor;
        DeckData _deckData = new();

        private void Awake()
        {
            _originalColor = _image.color;
        }
        
        public void Init(IEnumerable<DataContainer> datas)
        {
            _deckData = new (datas.Select(v => v as CardData));
        }
        
        public DeckData GetDeckData() => _deckData;
        public IEnumerable<DataContainer> GetDataList() => _deckData.Cards;

        public Transform GetFieldObjectRoot()
        {
            return this.transform;
        }
        
        public async UniTask<IFieldObjectView> CreateFieldObjectView(DataContainer data, Transform parent)
        {
            return await CardView1.Create(data as CardData, parent);
        }
        
        public void OnAdd(DataContainer data)
        {
            if (data is CardData cardData)
            {
                _deckData.AddCard(new(cardData.Id, cardData.Coler, 1));
            }
        }

        public void OnRemove(DataContainer data)
        {
            if (data is CardData cardData)
            {
                _deckData.RemoveCard(new(cardData.Id, cardData.Coler, 1));
            }
        }

        public void OnHoverEnter(DataContainer data)
        {
            if (_deckData.HasCard(data as CardData) is false)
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