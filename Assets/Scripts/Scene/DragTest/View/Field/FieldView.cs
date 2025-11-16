using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Scene.DragTest
{
    public class FieldView : MonoBehaviour, IDropFieldView
    {
        [SerializeField]
        Image _image;
        
        Color _originalColor;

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
            transform.DOScale(1.1f, 0.1f)
                .SetEase(Ease.OutBack)
                .OnComplete(() => {
                    transform.DOScale(1f, 0.15f).SetEase(Ease.InOutQuad);
                });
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