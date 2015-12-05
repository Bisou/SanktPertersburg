using System;
using System.Collections.Generic;
using System.Linq;
using FakeItEasy;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using Ploeh.AutoFixture;
using Ploeh.AutoFixture.AutoFakeItEasy;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameTests
    {
        private readonly Game game;
        private readonly IScoring scoring;
        private readonly IDrawPile craftmenDrawPile;
        private readonly IDrawPile buildingsDrawPile;
        private readonly IDrawPile noblesDrawPile;
        private IFixture fixture;

        public GameTests()
        {
            scoring = A.Fake<IScoring>();
            craftmenDrawPile = A.Fake<IDrawPile>();
            buildingsDrawPile = A.Fake<IDrawPile>();
            noblesDrawPile = A.Fake<IDrawPile>();
            game = new Game
            {
                scoring = scoring,
                CraftsmenDrawPile = craftmenDrawPile,
                BuildingsDrawPile = buildingsDrawPile,
                NoblesDrawPile = noblesDrawPile,
                CardsToBuy = new List<Card>(),
                Players = new List<Player> { new Player() }
            };
            fixture = new Fixture().Customize(new AutoFakeItEasyCustomization());
        }
        
        //TODO: after end of phase, we refill the cards to buy
        [TestMethod]
        public void We_draw_only_buildings_cards_to_get_back_to_8_cards_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftmen;
            game.CardsToBuy = new List<Card> {};

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(8));
            A.CallTo(() => noblesDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(game.CardsToBuy).HasSize(8);
        }
        
        [TestMethod]
        public void We_draw_only_nobles_cards_to_get_back_to_8_cards__at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.CardsToBuy = fixture.CreateMany<Card>(5).ToList() ;

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => noblesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(3));
            Check.That(game.CardsToBuy).HasSize(8);
        }
        
        [TestMethod]
        public void We_draw_only_craftmen_cards_to_get_back_to_8_cards__at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.CardsToBuy = fixture.CreateMany<Card>(2).ToList();

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(6));
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => noblesDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(game.CardsToBuy).HasSize(8);
        }

        //needed?
        [TestMethod, Ignore]
        public void After_the_end_of_a_phase_we_must_have_8_cards_to_buy()
        {
            throw new NotImplementedException();
        }
        
        //TODO: end of phase occurs when all players passed
        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_craftsmen_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_craftsmen_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_buildings_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_nobles_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_upgrade_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_buildings_phase()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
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
