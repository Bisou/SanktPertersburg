using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Dockyard : Craftsman, IUpgradedCard
    {
        public override CardTypes CardType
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
            return card.Name.Equals(Names.ShipBuilder) 
                || card.Name.Equals(Names.Tzar);
        }
    }
}
