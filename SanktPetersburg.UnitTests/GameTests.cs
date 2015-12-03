using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameTests
    {
        private CardFactory cardFactory;

        public GameTests()
        {
            cardFactory = new CardFactory();
        }

        #region Craftsmen Scoring
        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_nothing_when_we_have_no_card()
        {
            var game = new Game();
            var playerWithNoCard = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()                
            };
            game.Players = new List<Player>{ playerWithNoCard };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(4);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(6);
        }

        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_nothing_for_cards_in_hand()
        {
            var game = new Game();
            var playerWithOnlyCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>{ cardFactory.CreateLumberjack(), cardFactory.CreateShepherd() }
            };
            game.Players = new List<Player> { playerWithOnlyCardsInHand };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(4);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(6);
        }

        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_nothing_for_building_cards()
        {
            var game = new Game();
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateTheater(), cardFactory.CreateLibrary() },
                CardsInHand = new List<Card>()
            };
            game.Players = new List<Player> { playerWithBuildings };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(4);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(6);
        }

        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_nothing_for_noble_cards()
        {
            var game = new Game();
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateJudge(), cardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };
            game.Players = new List<Player> { playerWithNobles };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(4);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(6);
        }

        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_coins_for_craftsmen_cards()
        {
            var game = new Game();
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateLumberjack(), cardFactory.CreateShepherd() },
                CardsInHand = new List<Card>()
            };
            game.Players = new List<Player> { playerWithCraftsmen };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(10);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(6);
        }

        [TestMethod, Ignore]
        public void Craftsmen_scoring_earns_points_for_craftsmen_cards()
        {
            var game = new Game();
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateNewFarmer(), cardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };
            game.Players = new List<Player> { playerWithCraftsmen };

            game.CraftsmenScoring();

            Check.That(game.Players.Single().Coins).IsEqualTo(10);
            Check.That(game.Players.Single().VictoryPoints).IsEqualTo(8);
        }
        #endregion


        #region Final Scoring

        [TestMethod, Ignore]
        public void Final_scoring_earns_points_for_different_noble_cards()
        {
            throw  new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_scoring_earns_no_more_points_for_same_noble_cards()
        {
            throw  new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_scoring_removes_5_points_per_card_in_hand()
        {
            throw  new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_score_cannot_be_negative()
        {
            throw  new NotImplementedException();
        }
        
        #endregion

        //TODO: buildings scoring
        //TODO: nobles scoring
        //TODO: after scoring, we refill the cards to buy
        //TODO: game ends after one pile is empty
        //TODO: scoring occurs when all players passed
    }
}
