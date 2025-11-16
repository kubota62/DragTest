using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class DragCardView : MonoBehaviour, IDragObjectView
    {
        private static readonly string AssressablePath = "Assets/Prefabs/Views/Field/CardView.prefab";
        
        [SerializeField] 
        Image _image;
        
        [SerializeReference] 
        CardData _cardData;

        public static async UniTask<CardView> Create(CardData cardData)
        {
            var obj = await Addressables.InstantiateAsync(AssressablePath).ToUniTask();
            var cardView = obj.GetComponent<CardView>();
            cardView.SetCardData(cardData);

            return cardView;
        }

        void Awake()
        {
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
            SetCardData(data as CardData);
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