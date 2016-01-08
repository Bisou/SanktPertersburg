using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Dockyard : Craftsman, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToDockyard)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToDockyard(Card card)
        {
            return card.Name.Equals(CardNames.ShipBuilder) 
                || card.Name.Equals(CardNames.Tzar);
        }
    }
}
