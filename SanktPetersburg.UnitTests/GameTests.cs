using System;
using System.Collections.Generic;
using System.Linq;
using FakeItEasy;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameTests
    {
        private readonly Game game;
        private readonly IScoring scoring;

        public GameTests()
        {
            scoring = A.Fake<IScoring>();
            game = new Game
            {
                scoring = scoring,
                Players = new List<Player> { new Player() }
            };
        }
        
        //TODO: after end of phase, we refill the cards to buy
        [TestMethod, Ignore]
        public void We_draw_only_buildings_cards_at_the_end_of_the_craftsmen_phase()
        {
            throw new NotImplementedException();
        }
        
        //TODO: end of phase occurs when all players passed
        [TestMethod, Ignore]
        public void Once_all_players_have_passed_we_end_the_craftsmen_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Once_all_players_have_passed_we_end_the_buildings_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Once_all_players_have_passed_we_end_the_nobles_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Once_all_players_have_passed_we_end_the_upgrade_phase()
        {
            throw new NotImplementedException();
        }

        #region Craftsmen Phase

        [TestMethod]
        public void Craftmen_scoring_happens_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftmen)).MustHaveHappened();
        }

        [TestMethod]
        public void Craftmen_scoring_happens_once_per_player_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;
            game.Players = new List<Player> { new Player(), new Player(), new Player() };
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftmen)).MustHaveHappened(Repeated.Exactly.Times(3));
        }

        [TestMethod]
        public void Buildings_scoring_does_not_happen_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Nobles_scoring_does_not_happen_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_craftmen_phase_we_have_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Buildings);
        }
        
        [TestMethod]
        public void After_the_craftmen_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Craftmen;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        #endregion

        #region Buildings Phase

        [TestMethod]
        public void Buildings_scoring_happens_at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustHaveHappened();
        }

        [TestMethod]
        public void Buildings_scoring_happens_once_per_player_at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players = new List<Player> { new Player(), new Player(), new Player(), new Player() };
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustHaveHappened(Repeated.Exactly.Times(4));
        }

        [TestMethod]
        public void Craftmen_scoring_does_not_happen_at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftmen)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Nobles_scoring_does_not_happen_at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_buildings_phase_we_have_the_nobles_phase()
        {

            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Nobles);
        }

        [TestMethod]
        public void After_the_buildings_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        #endregion

        #region Nobles Phase

        [TestMethod]
        public void Nobles_scoring_happens_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustHaveHappened();
        }

        [TestMethod]
        public void Nobles_scoring_happens_once_per_player_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.Players = new List<Player> { new Player(), new Player() };
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustHaveHappened(Repeated.Exactly.Twice);
        }

        [TestMethod]
        public void Craftmen_scoring_does_not_happen_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftmen)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Buildings_scoring_does_not_happen_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_nobles_phase_we_have_the_craftmen_phase()
        {

            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftmen);
        }

        [TestMethod]
        public void After_the_nobles_phase_we_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(4);
        }

        #endregion


        
        

        //TODO: game ends after one pile is empty
    }
}
