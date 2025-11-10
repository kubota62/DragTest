using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class CardView2 : MonoBehaviour, IDragObjectViewController, IFieldObjectView
    {
        private static readonly string AssressablePath = "Assets/Prefabs/Views/Field2/CardView 2.prefab";
        
        Image _image;
        
        [SerializeReference] 
        CardData _cardData;

        public static async UniTask<CardView2> Create(CardData cardData)
        {
            var obj = await Addressables.InstantiateAsync(AssressablePath).ToUniTask();
            var cardView =  obj.AddComponent<CardView2>();
            cardView.SetCardData(cardData);

            return cardView;
        }

        void Awake()
        {
            _image = GetComponent<Image>();
        }
        
        public void SetCardData(CardData cardData)
        {
            _cardData = cardData;
            _image.color = _cardData.Coler;
        }

        public void SetParent(Transform parent)
        {
            this.transform.SetParent(parent);
            this.transform.localPosition = Vector3.zero;
            this.transform.localScale = Vector3.one;
        }

        public void OnBeginDrag(DataContainer data, PointerEventData eventData)
        {
            SetScale(new(1.3f, 1.3f, 1f));
        }

        public void OnDrag(DataContainer data, PointerEventData eventData)
        {
        }

        public void OnEndDrag(DataContainer data, PointerEventData eventData)
        {
            SetScaleDefault();
        }

        public void SetScale(Vector3 scale)
        {
            transform.localScale = scale;
        }

        public void SetScaleDefault()
        {
            transform.localScale = Vector3.one;
        }
    }
}