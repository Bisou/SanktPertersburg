using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using SanktPetersburg.Core.Images;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public abstract class Card : ICard
    {
        public int Price { get; internal set; }
        public int Points { get; internal set; }
        public int Coins { get; internal set; }
        public string Name { get; internal set; }
        public bool IsDiscounted { get; internal set; }

        public virtual string NiceToString()
        {
            var discount = string.Empty;
            if (IsDiscounted)
            {
                discount = " (Discounted)";
            }
            var gains = string.Empty;
            if (Coins != 0 && Points != 0)
            {
                gains = string.Format(", Gains are {0} coins and {1} points", Coins, Points);            
            }
            else if (Coins != 0)
            {
                gains = string.Format(", Gains are {0} coins", Coins);     
            }
            else if (Points != 0)
            {
                gains = string.Format(", Gains are {0} points", Points);
            }
            return string.Format("{0}: Price is {1}{2}{3}", Name, Price, discount, gains);
        }

        public virtual bool CanBeBoughtBy(Player player)
        {
            if (player.Coins < GetRealPrice(player.Cards))
            {
                return false;
            }
            return true;
        }

        public virtual int GetPoints(Player player)
        {
            return Points;
        }

        public virtual int GetCoins(Player player)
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

        //public virtual List<Card> GetUpgradableCards(List<Card> playerCards)
        //{
        //    throw new NotImplementedException();
        //}

        public bool IsNotUpgraded
        {
            get { return !(this is IUpgradedCard); }
        }

        public virtual int GetRealPrice(List<Card> playerCards, Card cardToUpgrade = null)
        {
            var priceToPay = Price;
            priceToPay = AddDiscountForCardsAlreadyBought(playerCards, priceToPay);
            priceToPay = AddDiscountForUpgradedCard(cardToUpgrade, priceToPay);
            priceToPay = AddDiscountForDiscountedCard(priceToPay);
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

        private int AddDiscountForCardsAlreadyBought(List<Card> playerCards, int discount)
        {
            discount -= playerCards.Sum(card => card.GetDiscountFor(this));
            return discount;
        }

        protected virtual int GetDiscountFor(Card cardToBuy)
        {
            return cardToBuy.Name.Equals(Name) ? 1 : 0;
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

        public Image GetCardImage()
        {
            //TODO: add trim
            var cardImage = ImagesFactory.CreateImage(Name.Replace(" ", ""));
            return cardImage;
        }
    }
}
