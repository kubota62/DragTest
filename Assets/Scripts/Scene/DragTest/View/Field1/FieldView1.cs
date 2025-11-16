using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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
        
        public Transform GetFieldObjectRoot()
        {
            return this.transform;
        }
        
        public void OnDrop(CardData data)
        {// プルンと1.2倍に大きくして戻る
            transform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 10, 1f);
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