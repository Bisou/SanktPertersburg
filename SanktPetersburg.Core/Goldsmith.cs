using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Goldsmith : Craftsman, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToGoldsmith)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToGoldsmith(Card card)
        {
            return card.Name.Equals(CardNames.GoldMiner) 
                || card.Name.Equals(CardNames.Tzar);
        }
    }
}
