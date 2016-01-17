using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Goldsmith : Craftsman, IUpgradedCard
    {
        public override CardTypes CardType
        {
            get { return CardTypes.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToGoldsmith)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToGoldsmith(Card card)
        {
            return card.Name.Equals(Names.GoldMiner) 
                || card.Name.Equals(Names.Tzar);
        }

        public override string NiceToString()
        {
            return string.Format("{0}, gives a 1 coin discount for nobles", base.NiceToString());
        }
    }
}
