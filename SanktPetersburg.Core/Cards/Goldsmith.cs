using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Goldsmith : UpgradedCraftsman
    {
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

        protected override int GetDiscountFor(Card cardToBuy)
        {
            if (cardToBuy is Noble)
            {
                return 1;
            }
            return base.GetDiscountFor(cardToBuy);
        }
    }
}
