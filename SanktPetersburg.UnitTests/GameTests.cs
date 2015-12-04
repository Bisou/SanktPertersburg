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
        private Game game;

        public GameTests()
        {
            cardFactory = new CardFactory();
            game = new Game();
        }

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

        [TestMethod, Ignore]
        public void Craftmen_scoring_happens_at_the_end_of_the_craftsmen_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Buildings_scoring_happens_at_the_end_of_the_buildings_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Nobles_scoring_happens_at_the_end_of_the_nobles_phase()
        {
            throw new NotImplementedException();
        }
        
        [TestMethod]
        public void After_the_craftmen_phase_we_have_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;            

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Buildings);
        }
        
        [TestMethod]
        public void After_the_buildings_phase_we_have_the_nobles_phase()
        {

            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Nobles);
        }
        
        [TestMethod]
        public void After_the_nobles_phase_we_have_the_craftmen_phase()
        {

            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftmen);
        }

        [TestMethod]
        public void After_the_craftmen_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Craftmen;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        [TestMethod]
        public void After_the_buildings_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        [TestMethod]
        public void After_the_nobles_phase_we_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(4);
        }


        //TODO: after scoring, we refill the cards to buy
        //TODO: scoring occurs when all players passed
        //TODO: game ends after one pile is empty
    }
}
