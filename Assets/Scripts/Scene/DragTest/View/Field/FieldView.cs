using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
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
        
        public void OnAdd(CardData data)
        {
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