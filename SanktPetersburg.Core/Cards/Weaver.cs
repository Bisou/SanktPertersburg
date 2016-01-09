using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Weaver : Craftsman, IUpgradedCard
    {
        public override CardTypes CardType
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
            return card.Name.Equals(Names.Shepherd) 
                || card.Name.Equals(Names.Tzar);
        }
    }
}
