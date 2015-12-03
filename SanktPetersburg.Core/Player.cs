using System.Collections.Generic;

namespace SanktPetersburg.Core
{
    public class Player
    {
        internal List<Card> CardsInHand; 
        internal List<Card> Cards;
        public int VictoryPoints;
        public int Coins;
        public string Name;

        public void BuyCard(Card card)
        {
            Coins -= card.Price;
            Cards.Add(card);
        }        
    }
}
