using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class ScoringTests
    {
        private readonly CardFactory cardFactory = new CardFactory();
        private readonly Scoring scoring = new Scoring();

        
        #region Craftsmen Scoring
        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_when_we_have_no_card()
        {
            var playerWithNoCard = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };

            playerWithNoCard = scoring.ProcessScoringPhase(playerWithNoCard, GamePhases.Craftmen);

            Check.That(playerWithNoCard.Coins).IsEqualTo(4);
            Check.That(playerWithNoCard.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_cards_in_hand()
        {
            var playerWithOnlyCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { cardFactory.CreateLumberjack(), cardFactory.CreateShepherd() }
            };

            playerWithOnlyCardsInHand = scoring.ProcessScoringPhase(playerWithOnlyCardsInHand, GamePhases.Craftmen);

            Check.That(playerWithOnlyCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithOnlyCardsInHand.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_building_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateTheater(), cardFactory.CreateLibrary() },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessScoringPhase(playerWithBuildings, GamePhases.Craftmen);

            Check.That(playerWithBuildings.Coins).IsEqualTo(4);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateJudge(), cardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessScoringPhase(playerWithNobles, GamePhases.Craftmen);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_coins_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateLumberjack(), cardFactory.CreateShepherd() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Craftmen);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(10);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_points_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { cardFactory.CreateNewFarmer(), cardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Craftmen);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(10);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(8);
        }
        #endregion


        #region Final Scoring

        [TestMethod, Ignore]
        public void Final_scoring_earns_points_for_different_noble_cards()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_scoring_earns_no_more_points_for_same_noble_cards()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_scoring_removes_5_points_per_card_in_hand()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Final_score_cannot_be_negative()
        {
            throw new NotImplementedException();
        }

        #endregion



        //TODO: buildings scoring
        //TODO: nobles scoring
    }
}
