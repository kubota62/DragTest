using Cysharp.Threading.Tasks;
using Systems.Addressable;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class CardView1 : MonoBehaviour, IFieldObjectView
    {
        private static readonly string AssressablePath = "Assets/Prefabs/Views/Field1/CardView 1.prefab";
        
        [SerializeField]
        Image _image;
        
        [SerializeField]
        TMP_Text _text;
        
        [SerializeReference] 
        CardData _cardData;
        
        public Vector3 GetSize() => _image.rectTransform.sizeDelta;
        
        public void SetCardData(CardData cardData)
        {
            _cardData = cardData;
            _image.color = _cardData.Coler;
            _text.text = $"x{_cardData.Num}";
        }

        public void SetParent(Transform parent)
        {
            this.transform.SetParent(parent);
            this.transform.localPosition = Vector3.zero;
            this.transform.localScale = Vector3.one;
        }

        public void OnBeginDrag(CardData data, PointerEventData eventData)
        {
            SetScale(new(1.3f, 1.3f, 1f));
        }

        public void OnDrag(CardData data, PointerEventData eventData)
        {
        }

        public void OnEndDrag(CardData data, PointerEventData eventData)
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