using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class FurShop : Craftsman, IUpgradedCard
    {
        public override Types Type
        {
            get { return Types.Upgrades; }
        }

        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToFurShop)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToFurShop(Card card)
        {
            return card.Name.Equals(Names.FurTrapper) 
                || card.Name.Equals(Names.Tzar);
        }
    }
}
