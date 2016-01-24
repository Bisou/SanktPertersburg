using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Carpenter : UpgradedCraftsman
    {
        public override List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            return playerCards
                    .Where(CardCanBeUpgradedToCarpenter)
                    .ToList();
        }

        private static bool CardCanBeUpgradedToCarpenter(Card card)
        {
            return card.Name.Equals(Names.Lumberjack) 
                || card.Name.Equals(Names.Tzar);
        }

        public override string NiceToString()
        {
            return string.Format("{0}, gives a 1 coin discount for buildings", base.NiceToString());
        }

        protected override int GetDiscountFor(Card cardToBuy)
        {
            if (cardToBuy is Building)
            {
                return 1;
            }
            return base.GetDiscountFor(cardToBuy);
        }
    }
}
