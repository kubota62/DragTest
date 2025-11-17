using Cysharp.Threading.Tasks;
using Systems.Addressable;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene.DragTest
{
    [System.Serializable]
    public class CardData
    {
        public int Id { get; private set; }
        
        public Color Color { get; private set; }
        
        public int Num { get; private set; }

        public CardData(int id, Color color, int num)
        {
            Id = id;
            Color = color;
            Num = num;
        }
    }
}