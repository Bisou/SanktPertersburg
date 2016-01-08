using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Carpenter : Craftsman, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; } 
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToCarpenter)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToCarpenter(Card card)
        {
            return card.Name.Equals(CardNames.Lumberjack) 
                || card.Name.Equals(CardNames.Tzar);
        }
    }
}
