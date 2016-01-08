using System;
using System.Collections.Generic;
using System.Linq;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.Core
{
    public interface IDrawPile
    {
        Card DrawCard();
        event EventHandler IsEmpty;
        void AddCard(Card card);
        int Count { get; }
    }

    public class DrawPile : IDrawPile
    {
        internal readonly List<Card> Cards = new List<Card>();
        public event EventHandler IsEmpty;

        //Lookatallcards (for extension when looking in discard pile)

        public void AddCard(Card card)
        {
            Cards.Add(card);
        }
        
        public int Count
        {
            get { return Cards.Count; } 
        }

        public Card DrawCard()
        {
            if (Count == 0)
            {                
                throw new ApplicationException("the draw pile is empty");
            }
            var random = new Random();
            var cardId = random.Next(Count);
            var card = Cards.ElementAt(cardId);
            Cards.RemoveAt(cardId);
            if (Count == 0)
            {
                RaiseIsEmptyEvent();
            }
            return card;
        }

        private void RaiseIsEmptyEvent()
        {
            if (IsEmpty != null)
            {
                IsEmpty(this, EventArgs.Empty);
            }
        }
    }
}
