using System;
using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    public class Player
    {
        //Public????
        public List<Card> CardsInHand; 
        internal List<Card> Cards;
        public int VictoryPoints;
        public int Coins;
        public string Name;
        public bool HasPassed;

        public bool HasInn
        {
            get { return Cards.Any(card => card.Name.Equals(CardNames.Inn)); } 
        }

        public void BuyCard(Card card)
        {
            var price = GetRealPrice(card);
            BuyCard(card, price);
        }

        private void BuyCard(Card card, int price)
        {
            if (Coins < price)
            {
                throw new ApplicationException("You do not have enough money to buy this card");
            }
            Coins -= price;
            Cards.Add(card);
        }

        private int GetRealPrice(Card cardToBuy, Card cardToUpgrade = null)
        {
            var discount = Cards.Count(card => card.Name.Equals(cardToBuy.Name));
            if (cardToUpgrade != null)
            {
                discount += cardToUpgrade.GetDiscountForUpgrade();
            }
            if (cardToBuy.IsDiscounted)
            {
                discount++;
            }
            if (discount >= cardToBuy.Price)
            {
                return 1;
            }
            return cardToBuy.Price - discount;
        }

        public override string ToString()
        {
            var cardList = Cards
                .GroupBy(card => card.Name)
                .OrderBy(group => group.First().GetType().ToString())
                .ThenBy(group => group.First().Name)
                .Aggregate("", (accu, group) => accu + string.Format("{0} {1}, ", group.Count().ToString(), group.Key));
            if (Cards.Count > 0)
            {
                cardList = cardList.Substring(0, cardList.Length - 2);
            }
            var cardInHandList = CardsInHand
                .GroupBy(card => card.Name)
                .OrderBy(group => group.First().GetType().ToString())
                .ThenBy(group => group.First().Name)
                .Aggregate("", (accu, group) => accu + string.Format("{0} {1}, ", group.Count().ToString(), group.Key));
            if (CardsInHand.Count > 0)
            {
                cardInHandList = cardInHandList.Substring(0, cardInHandList.Length - 2);
            } 
            var description = string.Format("Player {0} ({1} coins, {2} points) has {3} cards: {4} and {5} cards in hand: {6}", Name, Coins,
                VictoryPoints, Cards.Count, cardList, CardsInHand.Count, cardInHandList);
            return description;
        }

        public void TakeCardInHand(Card takenCard)
        {
            if (CardsInHand.Count >= GetMaxCardsInHand())
            {
                throw new ApplicationException("You cannot have more than three cards in hand");
            }
            takenCard.IsDiscounted = false;
            CardsInHand.Add(takenCard);
        }

        private int GetMaxCardsInHand()
        {
            var maxCardsInHand = 3;
            if (Cards.Any(card => card.Name.Equals(CardNames.Inn)))
            {
                maxCardsInHand++;
            }
            return maxCardsInHand;
        }

        public void PlayCardFromHand(Card card)
        {
            if (!CardsInHand.Contains(card))
            {
                throw new ApplicationException("You do not have this card in your hand");
            }
            BuyCard(card);
            CardsInHand.Remove(card);
        }

        internal bool CanUseObservatory()
        {
            return Cards.OfType<Observatory>().Any(observatory => !observatory.HasBeenUsed);
        }

        public void UpgradeCard(Card cardToUpgrade, Card cardToPlay)
        {
            //TODO: add a Pricer Class?
            var price = GetRealPrice(cardToPlay, cardToUpgrade);
            BuyCard(cardToPlay, price);
            Cards.Remove(cardToUpgrade);
        }

        //TODO: move it to IUpgradedCard class (and take the list of cards of the player as argument
        public List<Card> GetUpgradableCards(Card upgradedCard)
        {
            if (upgradedCard is Craftsman)
            {
                return Cards.OfType<Craftsman>().Where(IsNotUpgraded).Cast<Card>().ToList();
            }
            if (upgradedCard is Building)
            {
                return Cards.OfType<Building>().Where(IsNotUpgraded).Cast<Card>().ToList();
            }
            if (upgradedCard is Noble)
            {
                return Cards.OfType<Noble>().Where(IsNotUpgraded).Cast<Card>().ToList();
            }
            throw new NotImplementedException();
        }

        private bool IsNotUpgraded(Card card)
        {
            return !(card is IUpgradedCard);
        }
    }
}
