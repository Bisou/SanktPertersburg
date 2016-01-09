using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Carpenter : Craftsman, IUpgradedCard
    {
        public override CardTypes CardType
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
            return card.Name.Equals(Names.Lumberjack) 
                || card.Name.Equals(Names.Tzar);
        }
    }
}
