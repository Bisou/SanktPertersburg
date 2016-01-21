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

        public List<Card> GetUpgradableCards(List<Card> playerCards)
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

        public override bool CanBeBoughtBy(Player player)
        {
            var upgradableCards = GetUpgradableCards(player.Cards);
            if (!upgradableCards.Any())
            {
                return false;
            }
            var bestUpgradeCard = upgradableCards.Aggregate((best, card) => card.GetDiscountForUpgrade() > best.GetDiscountForUpgrade() ? card : best);
            if (player.Coins < GetRealPrice(player.Cards, bestUpgradeCard))
            {
                return false;
            }
            return true;
        }
    }
}
