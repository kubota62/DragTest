using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class FieldView2 : MonoBehaviour, IDropFieldView
    {
        [SerializeField]
        Image _image;
        
        Color _originalColor;
        DeckData _deckData = new();

        private void Awake()
        {
            _originalColor = _image.color;
        }
        
        public Transform GetFieldObjectRoot()
        {
            return this.transform;
        }
        
        public void OnDrop(CardData data)
        {
            // イージングでバウンス感を出す
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(1.3f, 0.1f).SetEase(Ease.OutQuad));
            seq.Append(transform.DOScale(1f, 0.15f).SetEase(Ease.OutBounce));
        }

        public void OnRemove(CardData data)
        {
        }

        public void OnHoverEnter(CardData data)
        {
            _image.color = Color.white;
        }

        public void OnHoverExit(CardData data)
        {
            _image.color = _originalColor;
        }
    }
}