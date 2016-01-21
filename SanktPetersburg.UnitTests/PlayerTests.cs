using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using Ploeh.AutoFixture;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class PlayerTests : TestsBase
    {
        private readonly Player player;

        public PlayerTests()
        {
            player = PlayerFactory.CreatePlayer("Black Jack");
        }

        [TestMethod]
        public void Player_can_buy_a_card()
        {
            var card = CardFactory.CreateLumberjack();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.Cards = new List<Card>();

            player.BuyCard(card);

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(47);
            Check.That(player.Cards).HasSize(1);
            Check.That(player.Cards).Contains(card);
        }

        [TestMethod]
        public void Player_can_be_described()
        {
            var tzar = CardFactory.CreateTzar();
            player.Coins = 5;
            player.VictoryPoints = 6;
            player.Cards = new List<Card> { tzar };

            var description = player.ToString();

            Check.That(description).IsEqualTo("Player Black Jack (5 coins, 6 points) has 1 cards: 1 Tzar and Carpenter and 0 cards in hand: ");
        }

        [TestMethod]
        public void Player_with_no_card_can_be_described()
        {
            player.Name = "Loser";
            player.Coins = 0;
            player.VictoryPoints = 0;
            player.Cards = new List<Card>();

            var description = player.ToString();

            Check.That(description).IsEqualTo("Player Loser (0 coins, 0 points) has 0 cards:  and 0 cards in hand: ");
        }

        [TestMethod]
        public void Player_with_many_cards_can_be_described()
        {
            player.Name = "Winner";
            player.Coins = 5;
            player.VictoryPoints = 6;
            player.Cards = new List<Card>
            {
                CardFactory.CreateWriter(),
                CardFactory.CreateMarket(),
                CardFactory.CreateWriter(),
                CardFactory.CreateFurTrapper()
            };
            player.CardsInHand = new List<Card>
            {
                CardFactory.CreateMistressOfCeremonies(),
                CardFactory.CreateNewFarmer(),
                CardFactory.CreateLibrary()
            };

            var description = player.ToString();

            Check.That(description).IsEqualTo("Player Winner (5 coins, 6 points) has 4 cards: 1 Market, 1 Fur Trapper, 2 Writer and 3 cards in hand: 1 Library, 1 New Farmer, 1 Mistress of Ceremonies");
        }

        [TestMethod]
        public void Player_can_buy_a_card_at_a_cheaper_price_when_he_already_has_similar_cards()
        {
            var card = CardFactory.CreateShepherd();
            player.Coins = 8;
            player.Cards = new List<Card> { CardFactory.CreateShepherd(), CardFactory.CreateShepherd() };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(5);
        }

        [TestMethod]
        public void Player_cannot_buy_a_card_at_a_cheaper_price_than_1()
        {
            var card = CardFactory.CreateLumberjack();
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack() 
            };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(7);
        }

        [TestMethod]
        public void Player_cannot_buy_a_discounted_card_at_a_cheaper_price_than_1()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack() 
            };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(7);
        }

        [TestMethod]
        public void Player_have_a_discount_for_upgraded_nobles_with_a_goldsmith()
        {
            var admiral = CardFactory.CreateAdmiral();//18-4 = 14 sous - 1 goldsmith = 13
            player.Coins = 15;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateGoldsmith(),
                CardFactory.CreateWriter()
            };

            player.UpgradeCard(CardFactory.CreateWriter(), admiral);

            Check.That(player.Coins).IsEqualTo(2);
        }

        [TestMethod]
        public void Player_can_combine_many_discounts_on_upgraded_nobles()
        {
            var admiral = CardFactory.CreateAdmiral();//18-4 = 14 sous - 1 goldsmith = 13 - 1 discount = 12
            admiral.IsDiscounted = true;
            player.Coins = 15;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateGoldsmith(),
                CardFactory.CreateWriter()
            };

            player.UpgradeCard(CardFactory.CreateWriter(), admiral);

            Check.That(player.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void Player_have_a_discount_for_upgraded_buildings_with_a_carpenter()
        {
            var bank = CardFactory.CreateBank();//13-5 = 8 sous - 1 goldsmith = 7
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateCarpenter(),
                CardFactory.CreateMarket()
            };

            player.UpgradeCard(CardFactory.CreateMarket(), bank);

            Check.That(player.Coins).IsEqualTo(1);
        }

        [TestMethod]
        public void Player_can_combine_many_discounts_on_upgraded_buildings()
        {
            var bank = CardFactory.CreateBank();//13-5 = 8 sous - 1 carpenter = 7 -1 discount = 6
            bank.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                CardFactory.CreateCarpenter(),
                CardFactory.CreateMarket()
            };

            player.UpgradeCard(CardFactory.CreateMarket(), bank);

            Check.That(player.Coins).IsEqualTo(2);
        }

        [TestMethod]
        public void Player_pays_less_to_buy_a_discounted_card()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> ();

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(6);
        }

        [TestMethod]
        public void A_discounted_card_is_no_more_discounted_once_bought()
        {
            var discountedCard = CardFactory.CreateLumberjack();
            discountedCard.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> ();

            player.BuyCard(discountedCard);

            Check.That(player.Cards.Count(card => card.IsDiscounted)).IsEqualTo(0);
        }

        [TestMethod]
        public void Player_cannot_buy_a_card_when_he_has_not_enough_money()
        {
            var card = CardFactory.CreateAcademy();
            player.Coins = 2;

            Check.ThatCode(() => player.BuyCard(card)).Throws<ApplicationException>();
        }

        [TestMethod]
        public void Player_can_take_a_card_in_hand()
        {
            var card = CardFactory.CreateLumberjack();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card>();
            player.Cards = new List<Card>();

            player.TakeCardInHand(card);

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(50);
            Check.That(player.Cards).HasSize(0);
            Check.That(player.CardsInHand).HasSize(1);
            Check.That(player.CardsInHand).Contains(card);
        }

        [TestMethod]
        public void Player_cannot_take_a_card_in_hand_when_he_already_has_3()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(3).ToList();

            Check.ThatCode(() => player.TakeCardInHand(card)).Throws<ApplicationException>();

            Check.That(player.CardsInHand).HasSize(3);
        }

        [TestMethod]
        public void Player_with_an_inn_can_take_4_cards_in_hand()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(3).ToList();
            player.Cards = new List<Card> { CardFactory.CreateInn() };

            Check.ThatCode(() => player.TakeCardInHand(card)).DoesNotThrow();

            Check.That(player.CardsInHand).HasSize(4);
        }

        [TestMethod]
        public void Player_with_an_inn_cannot_take_a_card_in_hand_when_he_already_has_4()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(4).ToList();
            player.Cards = new List<Card> { CardFactory.CreateInn() };

            Check.ThatCode(() => player.TakeCardInHand(card)).Throws<ApplicationException>();

            Check.That(player.CardsInHand).HasSize(4);
        }
        
        [TestMethod]
        public void A_discounted_card_taken_in_hand_is_not_discounted_any_more()
        {
            var card = CardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = new List<Card>();

            player.TakeCardInHand(card);

            Check.That(player.CardsInHand.Single().IsDiscounted).IsFalse();
        }
        
        [TestMethod]
        public void Player_can_remove_a_card_from_his_hand()
        {
            var lumberjack = CardFactory.CreateLumberjack();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card>();

            player.RemoveCardFromHand(lumberjack);

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(50);
            Check.That(player.Cards).HasSize(0);
            Check.That(player.CardsInHand).HasSize(0);
        }

        [TestMethod]
        public void Player_cannot_remove_a_card_from_his_hand_when_he_has_not_this_card()
        {
            var lumberjack = CardFactory.CreateLumberjack();
            var goldMiner = CardFactory.CreateGoldMiner();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card>();

            Check.ThatCode(() => player.RemoveCardFromHand(goldMiner)).Throws<ApplicationException>();
        }

        [TestMethod]
        public void Player_with_an_observatory_can_draw_a_card()
        {
            player.Cards = new List<Card> { CardFactory.CreateObservatory() };

            Check.That(player.CanUseObservatory()).IsTrue();
        }
        
        [TestMethod]
        public void Player_with_an_used_observatory_cannot_draw_a_card()
        {
            var observatory = CardFactory.CreateObservatory();
            observatory.HasBeenUsed = true;
            player.Cards = new List<Card> { observatory };

            Check.That(player.CanUseObservatory()).IsFalse();
        }

        [TestMethod]
        public void Player_without_an_observatory_cannot_draw_a_card()
        {
            player.Cards = new List<Card>();

            Check.That(player.CanUseObservatory()).IsFalse();
        }
        
    }
}
