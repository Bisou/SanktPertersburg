using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class UpgradedNoble : Noble, IUpgradedCard
    {
        public override CardTypes Type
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
