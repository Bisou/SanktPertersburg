using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Weaver : Craftsman, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToWeaver)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToWeaver(Card card)
        {
            return card.Name.Equals(CardNames.Shepherd) 
                || card.Name.Equals(CardNames.Tzar);
        }
    }
}
