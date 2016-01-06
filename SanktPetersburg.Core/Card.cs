using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public abstract class Card
    {
        public int Price { get; set; }
        public int Points { get; set; }
        public int Coins { get; set; }
        public string Name { get; set; }
        public bool IsDiscounted { get; set; }

        public string NiceToString()
        {
            var discount = string.Empty;
            if (IsDiscounted)
            {
                discount = " (Discounted)";
            }
            return string.Format("{0}: Price is {1}{2}, Gains are {3} coins and {4} points", Name, Price, discount, Coins, Points);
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

        public virtual CardTypes Type
        {
            get
            {                
                return CardTypes.Unknown;
            }
        }

        public List<Card> GetUpgradableCards(List<Card> playerCards)
        {
            if (this is Craftsman)
            {
                return playerCards.OfType<Craftsman>().Where(card => card.IsNotUpgraded).Cast<Card>().ToList();
            }
            if (this is Building)
            {
                return playerCards.OfType<Building>().Where(card => card.IsNotUpgraded).Cast<Card>().ToList();
            }
            if (this is Noble)
            {
                return playerCards.OfType<Noble>().Where(card => card.IsNotUpgraded).Cast<Card>().ToList();
            }
            throw new NotImplementedException();
        }

        public bool IsNotUpgraded
        {
            get { return !(this is IUpgradedCard); } 
        }
    }
}
