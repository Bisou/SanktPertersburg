using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class UpgradedNoble : Noble, IUpgradedCard
    {
        public override CardTypes CardType
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .OfType<Noble>()
                    .Where(card => card.IsNotUpgraded)
                    .Cast<Card>()
                    .ToList();
        }
    }
}
