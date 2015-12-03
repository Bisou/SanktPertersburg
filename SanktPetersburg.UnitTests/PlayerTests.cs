using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class PlayerTests
    {
        private Player player;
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
            var card = cardFactory.CreateTzar();
            var playerMoney = player.Coins;
            var playerPoints = player.VictoryPoints;
            var playerNumberOfCards = player.Cards.Count;

            player.BuyCard(card);

            Check.That(player.VictoryPoints).IsEqualTo(playerPoints);
            Check.That(player.Coins).IsEqualTo(playerMoney - card.Price);
            Check.That(player.Cards).HasSize(playerNumberOfCards + 1);
            Check.That(player.Cards).Contains(card);
        }

        [TestMethod, Ignore]
        public void Player_can_buy_a_card_at_a_cheaper_price_when_he_already_has_similar_cards()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_cannot_buy_a_card_at_a_cheaper_price_than_1()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_cannot_buy_a_card_when_he_has_no_money()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_can_take_a_card_in_hand()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_cannot_take_a_card_in_hand_when_he_already_has_3()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_can_play_a_card_from_his_hand()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Player_cannot_play_a_card_from_his_hand_when_he_has_no_money()
        {
            throw new NotImplementedException();
        }
        
        [TestMethod, Ignore]
        public void Player_can_pass_when_he_wants_to_do_nothing()
        {
            throw new NotImplementedException();
        }
    }
}
