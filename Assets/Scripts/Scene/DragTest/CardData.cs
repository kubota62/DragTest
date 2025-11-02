using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    [System.Serializable]
    public class CardData : DataContainer
    {
        public Color Coler { get; private set; }

        public CardData(int id, Color color) : base(id)
        {
            Coler = color;
        }
    }
}