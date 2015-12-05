using System;
using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    public interface IDrawPile
    {
        Card DrawCard();
    }

    public class DrawPile : IDrawPile
    {
        internal readonly List<Card> Cards = new List<Card>();

        //Lookatallcards (for extension when looking in discard pile)

        public void AddCard(Card card)
        {
            Cards.Add(card);
        }

        public void AddCards(Card card, int numberOfCards)
        {
            for (var i = 0; i < numberOfCards; i++)
            {
                AddCard(card);   
            }
        }
        
        public int Count
        {
            get { return Cards.Count; }
        }

        public Card DrawCard()
        {
            if (Count == 0)
            {                
                return null;
            }
            var random = new Random();
            var cardId = random.Next(Count);
            var card = Cards.ElementAt(cardId);
            Cards.RemoveAt(cardId);
            return card;
        }
    }
}
