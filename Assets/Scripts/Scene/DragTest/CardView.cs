using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class CardView : MonoBehaviour, IDragObjectView
    {
        Image _image;
        
        [SerializeReference] 
        CardData _cardData;

        public static async UniTask<CardView> Create(CardData cardData, Transform parent)
        {
            var obj = await Addressables.InstantiateAsync("Assets/Prefabs/CardView.prefab", parent).ToUniTask();
            var cardView =  obj.GetComponent<CardView>();
            cardView.SetCardData(cardData);

            return cardView;
        }

        void Awake()
        {
            _image = GetComponent<Image>();

            SetMyRandomColor();
        }
        
        public void SetCardData(CardData cardData)
        {
            _cardData = cardData;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            SetScale(new(1.3f, 1.3f, 1f));
        }

        public void OnDrag(PointerEventData eventData)
        {
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            SetScaleDefault();
        }

        void SetMyRandomColor()
        {
            _image.color = new Color(
                Random.value, // R（0〜1）
                Random.value, // G
                Random.value, // B
                1f // Alpha（不透明）
            );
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