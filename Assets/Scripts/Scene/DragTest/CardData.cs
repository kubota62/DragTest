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
        public Vector3 Coler { get; private set; }
        
        public CardData(int id, Vector3 color)
        {
            Id = id;
            Coler = color;
        }
    }
}