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

        public List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .OfType<Noble>()
                    .Where(card => card.IsNotUpgraded)
                    .Cast<Card>()
                    .ToList();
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
