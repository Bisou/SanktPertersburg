using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public abstract class Card
    {
        public int Price { get; internal set; }
        public int Points { get; internal set; }
        public int Coins { get; internal set; }
        public string Name { get; internal set; }
        public bool IsDiscounted { get; internal set; }

        public virtual string NiceToString()
        {
            var discount = String.Empty;
            if (IsDiscounted)
            {
                discount = " (Discounted)";
            }
            return String.Format("{0}: Price is {1}{2}, Gains are {3} coins and {4} points", Name, Price, discount, Coins, Points);
        }

        public virtual int GetPoints()
        {
            return Points;
        }

        public virtual int GetCoins()
        {
            return Coins;
        }

        public virtual int GetDiscountForUpgrade()
        {
            return Price;
        }

        public virtual CardTypes CardType
        {
            get
            {
                return CardTypes.Unknown;
            }
        }

        public virtual List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            throw new NotImplementedException();
        }

        public bool IsNotUpgraded
        {
            get { return !(this is IUpgradedCard); }
        }

        public virtual int GetRealPrice(List<Card> playerCards, Card cardToUpgrade = null)
        {
            var priceToPay = Price;
            priceToPay = AddDiscountForSimilarCardsAlreadyBought(playerCards, priceToPay);
            priceToPay = AddDiscountForUpgradedCard(cardToUpgrade, priceToPay);
            priceToPay = AddDiscountForDiscountedCard(priceToPay);
            //TODO: override method in Building class and add this check only there
            if (this is Building && playerCards.OfType<Carpenter>().Any())
            {
                priceToPay--;
            }
            //TODO: override method in Noble class and add this check only there
            if (this is Noble && playerCards.OfType<Goldsmith>().Any())
            {
                priceToPay--;
            }
            priceToPay = CheckMinimumPrice(priceToPay);
            return priceToPay;
        }

        private int CheckMinimumPrice(int priceToPay)
        {
            if (priceToPay <= 0)
            {
                priceToPay = 1;
            }
            return priceToPay;
        }

        private int AddDiscountForSimilarCardsAlreadyBought(List<Card> playerCards, int discount)
        {
            discount -= playerCards.Count(card => card.Name.Equals(Name));
            return discount;
        }

        private int AddDiscountForDiscountedCard(int discount)
        {
            if (IsDiscounted)
            {
                discount--;
            }
            return discount;
        }

        private static int AddDiscountForUpgradedCard(Card cardToUpgrade, int discount)
        {
            if (cardToUpgrade != null)
            {
                discount -= cardToUpgrade.GetDiscountForUpgrade();
            }
            return discount;
        }

        //TODO : test and refactor
        public Color GetCardColor()
        {
            switch (CardType)
            {
                case CardTypes.Craftsmen:
                    return Color.Green;
                case CardTypes.Buildings:
                    return Color.Blue;
                case CardTypes.Nobles:
                    return Color.OrangeRed;
                case CardTypes.Upgrades:
                    return Color.DarkViolet;
                case CardTypes.Unknown:
                    return Color.Gray;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
