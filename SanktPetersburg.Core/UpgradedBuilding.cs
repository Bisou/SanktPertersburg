using System;
using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class UpgradedBuilding : Building, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .OfType<Building>()
                    .Where(card => card.IsNotUpgraded)
                    .Where(IsNotAnUsedObservatory)
                    .Cast<Card>()
                    .ToList();
        }

        private static bool IsNotAnUsedObservatory(Card card)
        {
            return !(card is Observatory && ((Observatory)card).HasBeenUsed);
        }
    }
}
