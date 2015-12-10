using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using Ploeh.AutoFixture;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class PlayerTests : TestsBase
    {
        private readonly Player player;
        private readonly CardFactory cardFactory;

        public PlayerTests()
        {
            var playerFactory = new PlayerFactory();
            player = playerFactory.CreatePlayer("Black Jack");
            cardFactory = new CardFactory();
        }

        [TestMethod]
        public void Player_can_buy_a_card()
        {
            var card = cardFactory.CreateLumberjack();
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
            var tzar = cardFactory.CreateTzar();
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
                cardFactory.CreateWriter(),
                cardFactory.CreateMarket(),
                cardFactory.CreateWriter(),
                cardFactory.CreateFurTrapper()
            };
            player.CardsInHand = new List<Card>
            {
                cardFactory.CreateMistressOfCeremonies(),
                cardFactory.CreateNewFarmer(),
                cardFactory.CreateLibrary()
            };

            var description = player.ToString();

            Check.That(description).IsEqualTo("Player Winner (5 coins, 6 points) has 4 cards: 1 Market, 1 Fur Trapper, 2 Writer and 3 cards in hand: 1 Library, 1 New Farmer, 1 Mistress of Ceremonies");
        }

        [TestMethod]
        public void Player_can_buy_a_card_at_a_cheaper_price_when_he_already_has_similar_cards()
        {
            var card = cardFactory.CreateShepherd();
            player.Coins = 8;
            player.Cards = new List<Card> { cardFactory.CreateShepherd(), cardFactory.CreateShepherd() };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(5);
        }

        [TestMethod]
        public void Player_cannot_buy_a_card_at_a_cheaper_price_than_1()
        {
            var card = cardFactory.CreateLumberjack();
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack() 
            };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(7);
        }

        [TestMethod]
        public void Player_cannot_buy_a_discounted_card_at_a_cheaper_price_than_1()
        {
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> 
            { 
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack(),
                cardFactory.CreateLumberjack() 
            };

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(7);
        }

        [TestMethod]
        public void Player_pays_less_to_buy_a_discounted_card()
        {
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.Coins = 8;
            player.Cards = new List<Card> ();

            player.BuyCard(card);

            Check.That(player.Coins).IsEqualTo(6);
        }

        [TestMethod]
        public void Player_cannot_buy_a_card_when_he_has_not_enough_money()
        {
            var card = cardFactory.CreateAcademy();
            player.Coins = 2;

            Check.ThatCode(() => player.BuyCard(card)).Throws<ApplicationException>();
        }

        [TestMethod]
        public void Player_can_take_a_card_in_hand()
        {
            var card = cardFactory.CreateLumberjack();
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
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(3).ToList();

            Check.ThatCode(() => player.TakeCardInHand(card)).Throws<ApplicationException>();

            Check.That(player.CardsInHand).HasSize(3);
        }

        [TestMethod]
        public void Player_with_an_inn_can_take_4_cards_in_hand()
        {
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(3).ToList();
            player.Cards = new List<Card> { cardFactory.CreateInn() };

            Check.ThatCode(() => player.TakeCardInHand(card)).DoesNotThrow();

            Check.That(player.CardsInHand).HasSize(4);
        }

        [TestMethod]
        public void Player_with_an_inn_cannot_take_a_card_in_hand_when_he_already_has_4()
        {
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = fixture.CreateMany<Card>(4).ToList();
            player.Cards = new List<Card> { cardFactory.CreateInn() };

            Check.ThatCode(() => player.TakeCardInHand(card)).Throws<ApplicationException>();

            Check.That(player.CardsInHand).HasSize(3);
        }

        
        [TestMethod]
        public void A_discounted_card_taken_in_hand_is_not_discounted_any_more()
        {
            var card = cardFactory.CreateLumberjack();
            card.IsDiscounted = true;
            player.CardsInHand = new List<Card>();

            player.TakeCardInHand(card);

            Check.That(player.CardsInHand.Single().IsDiscounted).IsFalse();
        }
        
        [TestMethod]
        public void Player_can_play_a_card_from_his_hand()
        {
            var lumberjack = cardFactory.CreateLumberjack();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card>();

            player.PlayCardFromHand(lumberjack);

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(47);
            Check.That(player.Cards).HasSize(1);
            Check.That(player.CardsInHand).HasSize(0);
            Check.That(player.Cards).Contains(lumberjack);
        }

        [TestMethod]
        public void Player_cannot_play_a_card_from_his_hand_when_he_has_not_this_card()
        {
            var lumberjack = cardFactory.CreateLumberjack();
            var goldMiner = cardFactory.CreateGoldMiner();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card>();

            Check.ThatCode(() => player.PlayCardFromHand(goldMiner)).Throws<ApplicationException>();

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(50);
            Check.That(player.Cards).HasSize(0);
            Check.That(player.CardsInHand).HasSize(1);
            Check.That(player.CardsInHand).Contains(lumberjack);
        }

        [TestMethod]
        public void Player_cannot_play_a_card_from_his_hand_when_he_has_no_money()
        {
            var lumberjack = cardFactory.CreateLumberjack();
            player.Coins = 2;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card>();

            Check.ThatCode(() => player.PlayCardFromHand(lumberjack)).Throws<ApplicationException>();

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(2);
            Check.That(player.Cards).HasSize(0);
            Check.That(player.CardsInHand).HasSize(1);
            Check.That(player.CardsInHand).Contains(lumberjack);
        }
        
        [TestMethod]
        public void A_card_played_from_the_player_s_hand_can_be_cheaper_when_the_player_already_has_identical_cards()
        {
            var lumberjack = cardFactory.CreateLumberjack();
            player.Coins = 50;
            player.VictoryPoints = 10;
            player.CardsInHand = new List<Card> { lumberjack };
            player.Cards = new List<Card> { cardFactory.CreateLumberjack() };

            player.PlayCardFromHand(lumberjack);

            Check.That(player.VictoryPoints).IsEqualTo(10);
            Check.That(player.Coins).IsEqualTo(48);
            Check.That(player.Cards).HasSize(2);
            Check.That(player.CardsInHand).HasSize(0);
            Check.That(player.Cards.Count(card => card.Name.Equals(CardNames.Lumberjack))).IsEqualTo(2);
        }

        [TestMethod]
        public void Player_with_an_observatory_can_draw_a_card()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            var card = player.DrawCard<Craftsman>();
            throw new NotImplementedException();
        }

        [TestMethod]
        public void Player_without_an_observatory_cannot_draw_a_card()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            var card = player.DrawCard<Craftsman>();
            throw new NotImplementedException();
        }

        [TestMethod]
        public void Player_with_an_observatory_can_choose_to_play_the_drawn_card()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            var card = player.DrawCard<Craftsman>();
            throw new NotImplementedException();
        }

        [TestMethod]
        public void Player_with_an_observatory_can_choose_to_take_the_drawn_card_in_hand()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            var card = player.DrawCard<Craftsman>();
            throw new NotImplementedException();
        }
    
        [TestMethod]
        public void Player_with_an_observatory_can_choose_to_discard_the_drawn_card()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            var card = player.DrawCard<Craftsman>();
            throw new NotImplementedException();
        }
    }
}
