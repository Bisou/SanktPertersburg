using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Goldsmith : Craftsman, IUpgradedCard
    {
        public override Types Type
        {
            get { return Types.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToGoldsmith)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToGoldsmith(Card card)
        {
            return card.Name.Equals(Names.GoldMiner) 
                || card.Name.Equals(Names.Tzar);
        }
    }
}
