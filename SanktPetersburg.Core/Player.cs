using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    public class Player
    {
        internal List<Card> CardsInHand; 
        internal List<Card> Cards;
        public int VictoryPoints;
        public int Coins;
        public string Name;
        public bool HasPassed;

        public void BuyCard(Card card)
        {
            Coins -= card.Price;
            Cards.Add(card);
        }

        public override string ToString()
        {
            var cardList = Cards
                .GroupBy(card => card.Name)
                .OrderBy(group => group.First().GetType().ToString())
                .ThenBy(group => group.First().Name)
                .Aggregate("", (accu, group) => accu + string.Format("{0} {1}, ", group.Count().ToString(), group.Key));
            if (Cards.Count > 0)
            {
                cardList = cardList.Substring(0, cardList.Length - 2);
            }
            var description = string.Format("Player {0} ({1} coins, {2} points) has {3} cards:{4}", Name, Coins,
                VictoryPoints, Cards.Count, cardList);
            return description;
        }
    }
}
