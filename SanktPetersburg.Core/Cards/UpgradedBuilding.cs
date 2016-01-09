using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class UpgradedBuilding : Building, IUpgradedCard
    {
        public override CardTypes CardType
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
