using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework.Constraints;
using UnityEngine;

namespace Scene.DragTest
{
    [System.Serializable]
    public class DeckData
    {
        public List<CardData> Cards { get; private set; } = new List<CardData>();

        public DeckData() : this(new List<CardData>())
        {
        }

        public DeckData(IEnumerable<CardData> cards) : this(cards.ToList())
        {
        }
        
        public DeckData(List<CardData> cards)
        {
            Cards = cards;
        }

        public string ToString()
        {
            StringBuilder builder = new();
            for (int i = 0; i < Cards.Count; i++)
            {
                builder.AppendLine($"Id:{Cards[i].Id} Num:{Cards[i].Num}");
            }
            return builder.ToString();
        }

        public bool HasCard(CardData checkCard)
        {
            return Cards.Any(card => card.Id == checkCard.Id);
        }
        
        public void AddCard(CardData addCard)
        {
            // すでにデッキにあるので枚数追加
            for (int i = 0; i < Cards.Count; i++)
            {
                if (Cards[i].Id == addCard.Id)
                {
                    Cards[i] = new CardData(Cards[i].Id, Cards[i].Coler, Cards[i].Num + addCard.Num);
                    return;
                }
            }

            // デッキに含まれていないのでカード自体の追加
            Cards.Add(addCard);
        }

        public void RemoveCard(CardData removeCard)
        {
            // すでにデッキにあるので枚数削減
            for (int i = 0; i < Cards.Count; i++)
            {
                if (Cards[i].Id == removeCard.Id && Cards[i].Num > removeCard.Num)
                {
                    Cards[i] = new CardData(Cards[i].Id, Cards[i].Coler, Cards[i].Num - removeCard.Num);
                    return;
                }
            }

            // カードの削除
            Cards.RemoveAll(card => card.Id == removeCard.Id);
        }
    }
}