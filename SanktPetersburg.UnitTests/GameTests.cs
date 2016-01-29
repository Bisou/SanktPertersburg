using System;
using System.Collections.Generic;
using System.Linq;
using FakeItEasy;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using Ploeh.AutoFixture;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameTests : TestsBase
    {
        private readonly Game game;
        private readonly IScoring scoring;
        private readonly IDrawPile craftmenDrawPile;
        private readonly IDrawPile buildingsDrawPile;
        private readonly IDrawPile noblesDrawPile;
        private readonly IDrawPile upgradesDrawPile;
        private bool eventRaised;

        public GameTests()
        {
            scoring = A.Fake<IScoring>();
            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, A<GamePhases>.Ignored)).ReturnsLazily(
                (Player player, GamePhases phase) => player);
            craftmenDrawPile = A.Fake<IDrawPile>();
            buildingsDrawPile = A.Fake<IDrawPile>();
            noblesDrawPile = A.Fake<IDrawPile>();
            upgradesDrawPile = A.Fake<IDrawPile>();
            game = new Game
            {
                scoring = scoring,
                CraftsmenDrawPile = craftmenDrawPile,
                BuildingsDrawPile = buildingsDrawPile,
                NoblesDrawPile = noblesDrawPile,
                UpgradesDrawPile = upgradesDrawPile,
                CardsToBuy = new List<Card>(),
                Players = new List<Player> { new Player { Cards = new List<Card>(), CardsInHand = new List<Card>(), Tokens = TokenFactory.CreateRandomTokenList() } },
                CurrentPlayerId = 0
            };
        }

        #region Player Basic Actions

        [TestMethod]
        public void Player_can_buy_a_card()
        {
            game.CardsToBuy.Add(CardFactory.CreateMarket());
            game.CardsToBuy.Add(CardFactory.CreateWarehouse());
            game.CardsToBuy.Add(CardFactory.CreateAcademy());
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;

            game.CurrentPlayerBuysCard(2);

            Check.That(game.CardsToBuy).HasSize(2);
            Check.That(game.CardsToBuy.Any(card => card.Name.Equals(Names.Academy))).IsFalse();
            Check.That(game.Players.First().Cards).HasSize(1);
            Check.That(game.Players.First().Cards.First().Name).IsEqualTo(Names.Academy);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(7);
        }

        [TestMethod]
        public void Player_can_take_a_card_in_hand()
        {
            game.CardsToBuy.Add(CardFactory.CreateMarket());
            game.CardsToBuy.Add(CardFactory.CreateWarehouse());
            game.CardsToBuy.Add(CardFactory.CreateAcademy());
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;

            game.CurrentPlayerTakesCardInHand(2);

            Check.That(game.CardsToBuy).HasSize(2);
            Check.That(game.CardsToBuy.Any(card => card.Name.Equals(Names.Academy))).IsFalse();
            Check.That(game.Players.First().Cards).HasSize(0);
            Check.That(game.Players.First().CardsInHand).HasSize(1);
            Check.That(game.Players.First().CardsInHand.First().Name).IsEqualTo(Names.Academy);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(30);
        }

        [TestMethod]
        public void Player_can_play_a_card_from_his_hand()
        {
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;
            game.CurrentPlayer.CardsInHand = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateWriter(), CardFactory.CreateLumberjack() };

            game.CurrentPlayerPlaysCardFromHand(1);

            var cardsStillInHand = game.GetPlayer(currentPlayer).CardsInHand;
            var cardsPlayed = game.GetPlayer(currentPlayer).Cards;
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(cardsStillInHand.Any(card => card.Name.Equals(Names.Writer))).IsFalse();
            Check.That(cardsPlayed).HasSize(1);
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(cardsPlayed.First().Name).IsEqualTo(Names.Writer);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(26);
        }

        [TestMethod]
        public void Player_cannot_play_a_card_from_his_hand_when_he_has_no_money()
        {
            game.CurrentPlayer.Coins = 0;
            game.CurrentPlayer.CardsInHand = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateWriter(), CardFactory.CreateLumberjack() };

            Check.ThatCode(() => game.CurrentPlayerPlaysCardFromHand(1)).Throws<ApplicationException>();
        }

        [TestMethod]
        public void A_card_played_from_the_player_s_hand_can_be_cheaper_when_the_player_already_has_identical_cards()
        {
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;
            game.CurrentPlayer.CardsInHand = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateWriter(), CardFactory.CreateLumberjack() };
            game.CurrentPlayer.Cards = new List<Card> { CardFactory.CreateWriter() };

            game.CurrentPlayerPlaysCardFromHand(1);

            var cardsStillInHand = game.GetPlayer(currentPlayer).CardsInHand;
            var cardsPlayed = game.GetPlayer(currentPlayer).Cards;
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(cardsStillInHand.Any(card => card.Name.Equals(Names.Writer))).IsFalse();
            Check.That(cardsPlayed).HasSize(2);
            Check.That(cardsPlayed.Count(card => card.Name.Equals(Names.Writer))).IsEqualTo(2);
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(27);
        }

        [TestMethod]
        public void Player_can_buy_a_discounted_card()
        {
            game.CardsToBuy.Add(CardFactory.CreateMarket());
            game.CardsToBuy.Add(CardFactory.CreateWarehouse());
            game.CardsToBuy.Add(CardFactory.CreateAcademy());
            game.CardsToBuy.Single(card => card.Name.Equals(Names.Academy)).IsDiscounted = true;
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;

            game.CurrentPlayerBuysCard(2);

            Check.That(game.CardsToBuy).HasSize(2);
            Check.That(game.CardsToBuy.Any(card => card.Name.Equals(Names.Academy))).IsFalse();
            Check.That(game.Players.First().Cards).HasSize(1);
            Check.That(game.Players.First().Cards.First().Name).IsEqualTo(Names.Academy);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(8);
        }

        [TestMethod]
        public void Player_cannot_buy_a_card_that_does_not_exist()
        {
            game.CardsToBuy.Add(CardFactory.CreateMarket());
            game.CardsToBuy.Add(CardFactory.CreateWarehouse());
            game.CardsToBuy.Add(CardFactory.CreateAcademy());

            Check.ThatCode(() => game.CurrentPlayerBuysCard(5)).Throws<ArgumentOutOfRangeException>();

            Check.That(game.CardsToBuy).HasSize(3);
            Check.That(game.CardsToBuy.Any(card => card.Name.Equals(Names.Academy))).IsTrue();
            Check.That(game.Players.First().Cards).HasSize(0);
        }

        [TestMethod]
        public void Player_can_pass()
        {
            game.Players = fixture.CreateMany<Player>().ToList();
            var playerId = game.CurrentPlayerId;
            game.CurrentPlayer.HasPassed = false;

            game.CurrentPlayerPasses();

            Check.That(game.GetPlayer(playerId).HasPassed).IsTrue();
        }

        [TestMethod]
        public void When_a_player_begins_his_turn_he_has_not_passed_yet()
        {
            game.Players = fixture.CreateMany<Player>(3).ToList();
            game.CurrentPlayerId = 2;
            game.GetPlayer(0).HasPassed = true;

            game.CurrentPlayerPasses();

            Check.That(game.GetPlayer(0).HasPassed).IsFalse();
        }

        [TestMethod]
        public void Current_player_changes_after_an_action()
        {
            game.Players = new List<Player> { new Player(), new Player { Cards = new List<Card>(), Coins = 23 } };
            game.CurrentPlayerId = 0;
            game.CardsToBuy = new List<Card> { CardFactory.CreateLumberjack() };
            game.CurrentPlayer.HasPassed = false;

            game.CurrentPlayerPasses();
            Check.That(game.CurrentPlayerId).IsEqualTo(1);

            game.CurrentPlayerBuysCard(0);
            Check.That(game.CurrentPlayerId).IsEqualTo(0);
        }

        #endregion

        #region Using Observatory

        [TestMethod]
        public void When_drawing_a_card_player_can_draw_from_the_craftmen_drawpile()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Once);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_draw_from_the_buildings_drawpile()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => buildingsDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Buildings;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            A.CallTo(() => buildingsDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Once);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_draw_from_the_nobles_drawpile()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => noblesDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Nobles;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            A.CallTo(() => noblesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Once);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_draw_from_the_upgrades_drawpile()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => upgradesDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Upgrades;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            A.CallTo(() => upgradesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Once);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_choose_to_play_the_drawn_card()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            game.Players.First().Coins = 5;
            var playerId = game.CurrentPlayerId;
            A.CallTo(() => craftmenDrawPile.DrawCard()).Returns(CardFactory.CreateLumberjack());
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Play;

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.GetPlayer(playerId).Cards).HasSize(2);
            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(2);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_choose_to_play_an_upgraded_card()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory(), CardFactory.CreateLumberjack() };
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            A.CallTo(() => upgradesDrawPile.DrawCard()).Returns(CardFactory.CreateCarpenter());
            A.CallTo(() => upgradesDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Upgrades;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Play;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.OfType<Craftsman>().Single();

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.GetPlayer(playerId).Cards).HasSize(2);
            Check.That(game.GetPlayer(playerId).Cards.OfType<Craftsman>()).HasSize(1);
            Check.That(game.GetPlayer(playerId).Cards.OfType<Observatory>()).HasSize(1);
            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(9);
        }
        [TestMethod]
        public void When_drawing_a_card_player_can_choose_to_take_the_drawn_card_in_hand()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            game.Players.First().CardsInHand = new List<Card>();
            var playerId = game.CurrentPlayerId;
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Take;

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.GetPlayer(playerId).CardsInHand).HasSize(1);
        }

        [TestMethod]
        public void When_drawing_a_card_player_can_choose_to_discard_the_drawn_card()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            Check.ThatCode(() => game.CurrentPlayerUsesHisObservatory()).DoesNotThrow();
            //TODO: check that discard pile has grown
        }

        [TestMethod]
        public void Player_can_use_his_observatory_during_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };

            Check.That(game.CurrentPlayerCanUseObservatory()).IsTrue();
        }

        [TestMethod]
        public void Player_cannot_use_his_observatory_to_draw_the_last_card_from_a_pile()
        {
            var callsToChooseDrawPile = 0;
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => craftmenDrawPile.Count).Returns(1);
            A.CallTo(() => noblesDrawPile.Count).Returns(2);
            game.PlayerChoosesDrawPileForObservatory = () =>
            {
                callsToChooseDrawPile++;
                if (callsToChooseDrawPile <= 1)
                {
                    return CardTypes.Craftsmen;
                }
                return CardTypes.Nobles;
            };
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            A.CallTo(() => noblesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Once);
            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(callsToChooseDrawPile).IsEqualTo(2);
        }

        [TestMethod]
        public void Player_cannot_use_his_observatory_during_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };

            Check.That(game.CurrentPlayerCanUseObservatory()).IsFalse();
        }

        [TestMethod]
        public void Player_cannot_use_his_observatory_during_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };

            Check.That(game.CurrentPlayerCanUseObservatory()).IsFalse();
        }

        [TestMethod]
        public void Player_cannot_use_his_observatory_during_upgrade_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };

            Check.That(game.CurrentPlayerCanUseObservatory()).IsFalse();
        }

        [TestMethod]
        public void When_a_player_draws_a_card_it_uses_one_observatory()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.Players.First().Cards.OfType<Observatory>().Any(observatory => observatory.HasBeenUsed))
                .IsTrue();
        }

        [TestMethod]
        public void When_a_player_draws_a_card_it_uses_only_one_observatory()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory(), CardFactory.CreateObservatory() };
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.Players.First().Cards.OfType<Observatory>().Count(observatory => observatory.HasBeenUsed))
                .IsEqualTo(1);
        }

        [TestMethod]
        public void When_a_player_draws_a_card_it_uses_one_unused_observatory()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory(), CardFactory.CreateObservatory() };
            game.Players.First().Cards.OfType<Observatory>().First().HasBeenUsed = true;
            A.CallTo(() => craftmenDrawPile.Count).Returns(32);
            game.PlayerChoosesDrawPileForObservatory = () => CardTypes.Craftsmen;
            game.PlayerChoosesActionForDrawnCard = card => PlayerAction.Discard;

            game.CurrentPlayerUsesHisObservatory();

            Check.That(game.Players.First().Cards.OfType<Observatory>().Count(observatory => observatory.HasBeenUsed))
                .IsEqualTo(2);
        }

        [TestMethod]
        public void After_the_end_of_the_buildings_phase_an_used_observatory_becomes_unused()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().Cards = new List<Card> { CardFactory.CreateObservatory() };
            game.Players.First().Cards.OfType<Observatory>().Single().HasBeenUsed = true;

            game.EndCurrentPhase();

            Check.That(game.Players.First().Cards.OfType<Observatory>().Single().HasBeenUsed).IsFalse();
        }

        #endregion

        #region Upgrading a card

        [TestMethod]
        public void When_playing_an_upgraded_building_player_will_buy_it()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateMarket() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 20;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Cards.Select(card => card.Name)).Contains(Names.Bank);
        }

        [TestMethod]
        public void When_playing_an_upgraded_building_player_cannot_select_an_upgraded_building_to_upgrade()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateBank() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 20;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };

            Check.ThatCode(() => game.CurrentPlayerBuysCard(0)).Throws<ApplicationException>();
        }

        [TestMethod]
        public void When_playing_an_upgraded_building_player_must_discard_the_building_to_upgrade()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateMarket() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 20;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Cards.Select(card => card.Name)).ContainsExactly(Names.Bank);
            Check.That(game.GetPlayer(playerId).Cards).HasSize(1);
        }

        [TestMethod]
        public void When_upgrading_a_building_player_must_pay_only_the_difference()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateMarket() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(2);
        }

        [TestMethod]
        public void Upgrading_a_craftman_is_cheaper_if_player_already_has_the_same_card()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateShepherd(), CardFactory.CreateWeaver() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.First();
            game.CardsToBuy = new List<Card> { CardFactory.CreateWeaver() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(8);
        }

        [TestMethod]
        public void Upgrading_a_building_is_cheaper_if_it_is_discounted()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateMarket() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = type => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void Upgrading_a_building_cannot_be_cheaper_than_1_coin()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateAcademy() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = type => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(9);
        }

        [TestMethod]
        public void Potjemkin_village_is_worth_6_for_upgrade()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreatePotjemkinVillage() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = type => game.CurrentPlayer.Cards.Single();
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void When_playing_an_upgraded_building_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateAcademy(), 
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateObservatory(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateAcademy(),  
                CardFactory.CreateObservatory(),
                CardFactory.CreateWarehouse()
            });
        }

        [TestMethod]
        public void Player_cannot_upgrade_an_used_observatory()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateAcademy(), 
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateWarehouse()
            };
            var observatory = CardFactory.CreateObservatory();
            observatory.HasBeenUsed = true;
            game.Players.First().Cards.Add(observatory);
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateAcademy(),  
                CardFactory.CreateWarehouse()
            });
        }

        [TestMethod]
        public void When_playing_an_upgraded_noble_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateWriter(),
                CardFactory.CreateAdmiral(), 
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateObservatory(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateWriter(),
                CardFactory.CreateSecretary()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateAbbot() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateWriter(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateWriter(),
                CardFactory.CreateSecretary()
            });
        }

        [TestMethod]
        public void When_playing_a_carpenter_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateAcademy(), 
                CardFactory.CreateTzar(),
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateObservatory(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateCarpenter() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateTzar(), 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateLumberjack(),
            });
        }

        [TestMethod]
        public void When_playing_a_goldsmith_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateGoldMiner(), 
                CardFactory.CreateTzar(),
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateObservatory(),
                CardFactory.CreateGoldMiner(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateGoldsmith() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateGoldMiner(), 
                CardFactory.CreateTzar(),
                CardFactory.CreateGoldMiner(),
            });
        }

        [TestMethod]
        public void When_playing_a_weaver_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateAcademy(), 
                CardFactory.CreateTzar(),
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateShepherd(),
                CardFactory.CreateObservatory(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateShepherd(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateWeaver() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateTzar(), 
                CardFactory.CreateShepherd(),
                CardFactory.CreateShepherd(),
            });
        }

        [TestMethod]
        public void When_playing_a_fur_shop_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateFurTrapper(), 
                CardFactory.CreateFurShop(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateLumberjack(),
                CardFactory.CreateObservatory(),
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateTzar(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateFurShop() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateFurTrapper(), 
                CardFactory.CreateFurTrapper(),
                CardFactory.CreateTzar(),
            });
        }

        [TestMethod]
        public void When_playing_a_dockyard_player_is_proposed_only_the_possible_cards()
        {
            game.Players.First().Cards = new List<Card>
            {
                CardFactory.CreateAcademy(), 
                CardFactory.CreateTzar(),
                CardFactory.CreateChurchOfTheSaviorOnBlood(), 
                CardFactory.CreateAdministrator(), 
                CardFactory.CreateShipBuilder(),
                CardFactory.CreateObservatory(),
                CardFactory.CreateShipBuilder(),
                CardFactory.CreateLumberjack(),
                CardFactory.CreateWarehouse()
            };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            List<Card> cardsToUpgrade = null;
            game.PlayerChoosesCardToUpgrade = cardList =>
            {
                cardsToUpgrade = cardList;
                return game.CurrentPlayer.Cards.First();
            };
            game.CardsToBuy = new List<Card> { CardFactory.CreateDockyard() };
            game.CardsToBuy.Single().IsDiscounted = true;

            game.CurrentPlayerBuysCard(0);

            Check.That(cardsToUpgrade).ContainsExactly(new List<Card>
            {
                CardFactory.CreateTzar(), 
                CardFactory.CreateShipBuilder(),
                CardFactory.CreateShipBuilder(),
            });
        }

        [TestMethod]
        public void Player_can_upgrade_a_craftsman()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateLumberjack() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.First();
            game.CardsToBuy = new List<Card> { CardFactory.CreateCarpenter() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(9);
        }

        [TestMethod]
        public void Player_can_upgrade_a_noble()
        {
            game.Players.First().Cards = new List<Card> { CardFactory.CreateSecretary() };
            game.Players.First().CardsInHand = new List<Card>();
            game.Players.First().Coins = 10;
            var playerId = game.CurrentPlayerId;
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.First();
            game.CardsToBuy = new List<Card> { CardFactory.CreateAbbot() };

            game.CurrentPlayerBuysCard(0);

            Check.That(game.GetPlayer(playerId).Coins).IsEqualTo(9);
        }

        [TestMethod]
        public void Player_can_play_an_upgraded_card_from_his_hand()
        {
            var currentPlayer = game.CurrentPlayerId;
            game.CurrentPlayer.Coins = 30;
            game.CurrentPlayer.CardsInHand = new List<Card> { CardFactory.CreateBank(), CardFactory.CreateWriter(), CardFactory.CreateLumberjack() };
            game.CurrentPlayer.Cards = new List<Card> { CardFactory.CreateMarket() };
            game.PlayerChoosesCardToUpgrade = cards => game.CurrentPlayer.Cards.Single();

            game.CurrentPlayerPlaysCardFromHand(0);

            var cardsStillInHand = game.GetPlayer(currentPlayer).CardsInHand;
            var cardsPlayed = game.GetPlayer(currentPlayer).Cards;
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(cardsStillInHand.Any(card => card.Name.Equals(Names.Bank))).IsFalse();
            Check.That(cardsPlayed).HasSize(1);
            Check.That(cardsStillInHand).HasSize(2);
            Check.That(cardsPlayed.First().Name).IsEqualTo(Names.Bank);
            Check.That(game.GetPlayer(currentPlayer).Coins).Equals(22);
        }


        #endregion

        #region Craftsmen Phase

        [TestMethod]
        public void First_player_of_the_craftsmen_phase_is_the_one_with_the_craftsman_token()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
            {
                new Player{Tokens = new List<Token>{nobleToken}},
                new Player{Tokens = new List<Token>{upgradeToken}},
                new Player{Tokens = new List<Token>{craftsmanToken}},
                new Player{Tokens = new List<Token>{buildingToken}}
            };

            game.CurrentPhase = GamePhases.Craftsmen;
            game.CurrentPlayerId = 0;

            game.SetStartingPlayer();

            Check.That(game.CurrentPlayerId).IsEqualTo(2);
        }

        [TestMethod]
        public void Craftmen_scoring_happens_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftsmen)).MustHaveHappened();
        }

        [TestMethod]
        public void Craftmen_scoring_happens_once_per_player_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("alpha"), 
                PlayerFactory.CreatePlayer("beta"), 
                PlayerFactory.CreatePlayer("gamma")
            };
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftsmen)).MustHaveHappened(Repeated.Exactly.Times(3));
        }

        [TestMethod]
        public void Buildings_scoring_does_not_happen_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Nobles_scoring_does_not_happen_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_craftmen_phase_we_have_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Buildings);
        }

        [TestMethod]
        public void After_the_craftmen_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        [TestMethod]
        public void We_draw_only_buildings_cards_to_get_back_to_8_cards_at_the_end_of_the_craftsmen_phase()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.CardsToBuy = fixture.CreateMany<Card>(2).ToList();

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(6));
            A.CallTo(() => noblesDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => upgradesDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void After_the_end_of_the_craftmen_phase_no_player_has_already_passed()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.Players.First().HasPassed = true;

            game.EndCurrentPhase();

            Check.That(game.Players.First().HasPassed).IsFalse();
        }

        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_craftsmen_phase()
        {
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("1"),
                PlayerFactory.CreatePlayer("2"),
                PlayerFactory.CreatePlayer("3")
            };
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.CurrentPlayerId = 2;
            game.CurrentPhase = GamePhases.Craftsmen;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Buildings);
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_craftsmen_phase()
        {
            game.Players = fixture.CreateMany<Player>(4).ToList();
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.GetPlayer(2).HasPassed = false;
            game.CurrentPlayerId = 3;
            game.CurrentPhase = GamePhases.Craftsmen;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftsmen);
        }

        #endregion

        #region Buildings Phase

        [TestMethod]
        public void We_set_the_starting_player_at_the_beginning_of_the_phase()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
            {
                new Player{Tokens = new List<Token>{nobleToken}, Cards = new List<Card>()},
                new Player{Tokens = new List<Token>{upgradeToken}, Cards = new List<Card>()},
                new Player{Tokens = new List<Token>{craftsmanToken}, Cards = new List<Card>()},
                new Player{Tokens = new List<Token>{buildingToken}, Cards = new List<Card>()}
            };
            game.CurrentPhase = GamePhases.Craftsmen;
            game.CurrentPlayerId = 0;

            game.EndCurrentPhase();

            Check.That(game.CurrentPlayerId).IsEqualTo(3);
        }

        [TestMethod]
        public void First_player_of_the_buildings_phase_is_the_one_with_the_building_token()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
            {
                new Player{Tokens = new List<Token>{nobleToken}},
                new Player{Tokens = new List<Token>{upgradeToken}},
                new Player{Tokens = new List<Token>{craftsmanToken}},
                new Player{Tokens = new List<Token>{buildingToken}}
            };
            game.CurrentPhase = GamePhases.Buildings;
            game.CurrentPlayerId = 0;

            game.SetStartingPlayer();

            Check.That(game.CurrentPlayerId).IsEqualTo(3);
        }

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
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("One"),
                PlayerFactory.CreatePlayer("Two"),
                PlayerFactory.CreatePlayer("Three"),
                PlayerFactory.CreatePlayer("Four")
            };
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustHaveHappened(Repeated.Exactly.Times(4));
        }

        [TestMethod]
        public void Craftmen_scoring_does_not_happen_at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftsmen)).MustNotHaveHappened();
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

        [TestMethod]
        public void We_draw_only_nobles_cards_to_get_back_to_8_cards__at_the_end_of_the_buildings_phase()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.CardsToBuy = fixture.CreateMany<Card>(6).ToList();

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => noblesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(2));
            A.CallTo(() => upgradesDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void After_the_end_of_the_buildings_phase_no_player_has_already_passed()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.Players.First().HasPassed = true;

            game.EndCurrentPhase();

            Check.That(game.Players.First().HasPassed).IsFalse();
        }

        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_buildings_phase()
        {
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("1"),
                PlayerFactory.CreatePlayer("2"),
                PlayerFactory.CreatePlayer("3")
            };
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.CurrentPlayerId = 2;
            game.CurrentPhase = GamePhases.Buildings;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Nobles);
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_buildings_phase()
        {
            game.Players = fixture.CreateMany<Player>(4).ToList();
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.GetPlayer(2).HasPassed = false;
            game.CurrentPlayerId = 3;
            game.CurrentPhase = GamePhases.Buildings;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Buildings);
        }

        #endregion

        #region Nobles Phase

        [TestMethod]
        public void First_player_of_the_nobles_phase_is_the_one_with_the_noble_token()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
            {
                new Player{Tokens = new List<Token>{nobleToken}},
                new Player{Tokens = new List<Token>{upgradeToken}},
                new Player{Tokens = new List<Token>{craftsmanToken}},
                new Player{Tokens = new List<Token>{buildingToken}}
            };
            game.CurrentPhase = GamePhases.Nobles;
            game.CurrentPlayerId = 1;

            game.SetStartingPlayer();

            Check.That(game.CurrentPlayerId).IsEqualTo(0);
        }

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
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("Un"),
                PlayerFactory.CreatePlayer("Deux")
            };
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustHaveHappened(Repeated.Exactly.Twice);
        }

        [TestMethod]
        public void Craftmen_scoring_does_not_happen_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftsmen)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Buildings_scoring_does_not_happen_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_nobles_phase_we_have_the_upgrades_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Upgrades);
        }

        [TestMethod]
        public void After_the_nobles_phase_we_do_not_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
        }

        [TestMethod]
        public void We_draw_only_upgrades_cards_to_get_back_to_8_cards_at_the_end_of_the_nobles_phase()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.CardsToBuy = fixture.Build<Noble>().CreateMany(2).Cast<Card>().ToList();

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => noblesDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => upgradesDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(6));
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void After_the_end_of_the_nobles_phase_no_player_has_already_passed()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.Players.First().HasPassed = true;

            game.EndCurrentPhase();

            Check.That(game.Players.First().HasPassed).IsFalse();
        }

        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_nobles_phase()
        {
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("1"),
                PlayerFactory.CreatePlayer("2"),
                PlayerFactory.CreatePlayer("3")
            };
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.CurrentPlayerId = 2;
            game.CurrentPhase = GamePhases.Nobles;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Upgrades);
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_nobles_phase()
        {
            game.Players = fixture.CreateMany<Player>(4).ToList();
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.GetPlayer(2).HasPassed = false;
            game.CurrentPlayerId = 3;
            game.CurrentPhase = GamePhases.Nobles;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Nobles);
        }

        #endregion

        #region Upgrades Phase

        [TestMethod]
        public void First_player_of_the_upgrades_phase_is_the_one_with_the_upgrade_token()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
            {
                new Player{Tokens = new List<Token>{nobleToken}},
                new Player{Tokens = new List<Token>{upgradeToken}},
                new Player{Tokens = new List<Token>{craftsmanToken}},
                new Player{Tokens = new List<Token>{buildingToken}}
            };
            game.CurrentPhase = GamePhases.Upgrades;
            game.CurrentPlayerId = 3;

            game.SetStartingPlayer();

            Check.That(game.CurrentPlayerId).IsEqualTo(1);
        }

        [TestMethod]
        public void Craftmen_scoring_does_not_happen_at_the_end_of_the_upgrades_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Craftsmen)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Buildings_scoring_does_not_happen_at_the_end_of_the_upgrades_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Buildings)).MustNotHaveHappened();
        }

        [TestMethod]
        public void Nobles_scoring_does_not_happen_at_the_end_of_the_upgrades_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;

            game.EndCurrentPhase();

            A.CallTo(() => scoring.ProcessScoringPhase(A<Player>.Ignored, GamePhases.Nobles)).MustNotHaveHappened();
        }

        [TestMethod]
        public void After_the_upgrades_phase_we_have_the_craftmen_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;

            game.EndCurrentPhase();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftsmen);
        }

        [TestMethod]
        public void We_draw_only_craftmen_cards_to_get_back_to_8_cards_at_the_end_of_the_upgrades_phase()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.CardsToBuy = new List<Card> { CardFactory.CreateBank(), CardFactory.CreateMarket() };

            game.EndCurrentPhase();

            A.CallTo(() => craftmenDrawPile.DrawCard()).MustHaveHappened(Repeated.Exactly.Times(6));
            A.CallTo(() => buildingsDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => noblesDrawPile.DrawCard()).MustNotHaveHappened();
            A.CallTo(() => upgradesDrawPile.DrawCard()).MustNotHaveHappened();
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void After_the_end_of_the_upgrades_phase_no_player_has_already_passed()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.Players.First().HasPassed = true;

            game.EndCurrentPhase();

            Check.That(game.Players.First().HasPassed).IsFalse();
        }

        [TestMethod]
        public void Once_all_players_have_passed_we_end_the_upgrades_phase()
        {
            game.Players = new List<Player>
            {
                PlayerFactory.CreatePlayer("1"),
                PlayerFactory.CreatePlayer("2"),
                PlayerFactory.CreatePlayer("3")
            };
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.Players.ForEach(player => player.Cards = new List<Card>());
            game.CurrentPlayerId = 2;
            game.CurrentPhase = GamePhases.Upgrades;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftsmen);
        }

        [TestMethod]
        public void If_all_players_except_one_have_passed_we_do_not_end_the_upgrades_phase()
        {
            game.Players = fixture.CreateMany<Player>(4).ToList();
            game.Players.Take(2).ToList().ForEach(player => player.HasPassed = true);
            game.GetPlayer(2).HasPassed = false;
            game.CurrentPlayerId = 3;
            game.CurrentPhase = GamePhases.Upgrades;

            game.CurrentPlayerPasses();

            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Upgrades);
        }

        #endregion

        #region End of Turn

        [TestMethod]
        public void After_the_upgrades_phase_we_begin_a_new_turn()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.GameTurn = 3;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(4);
        }

        [TestMethod]
        public void All_cards_to_buy_become_discounted_at_the_end_of_the_turn()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.CardsToBuy = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateHospital(), CardFactory.CreateAdministrator() };

            game.EndCurrentPhase();

            Check.That(game.CardsToBuy).HasSize(8);
            Check.That(game.CardsToBuy.Count(card => card.IsDiscounted)).IsEqualTo(3);
        }

        [TestMethod]
        public void All_discounted_cards_to_buy_are_discarded_at_the_end_of_the_turn()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.CardsToBuy = fixture.CreateMany<Card>(5).ToList();
            game.CardsToBuy.ForEach(card => card.IsDiscounted = true);

            game.EndCurrentPhase();

            Check.That(game.CardsToBuy.Count(card => card.IsDiscounted)).IsEqualTo(0);
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void All_tokens_are_passed_to_the_next_player_at_the_end_of_the_turn()
        {
            var nobleToken = new Token { Type = TokenType.Nobles };
            var craftsmanToken = new Token { Type = TokenType.Craftsmen };
            var upgradeToken = new Token { Type = TokenType.Upgrades };
            var buildingToken = new Token { Type = TokenType.Buildings };
            game.Players = new List<Player>
           {
               new Player{Tokens = new List<Token>{nobleToken}},
               new Player{Tokens = new List<Token>{craftsmanToken, upgradeToken}},
               new Player{Tokens = new List<Token>{buildingToken}}
           };

            game.StartNewTurn();

            Check.That(game.Players.ElementAt(0).Tokens).ContainsExactly(new List<Token> { craftsmanToken, upgradeToken });
            Check.That(game.Players.ElementAt(1).Tokens).ContainsExactly(new List<Token> { buildingToken });
            Check.That(game.Players.ElementAt(2).Tokens).ContainsExactly(new List<Token> { nobleToken });
        }

        #endregion

        #region End of Game

        [TestMethod]
        public void The_final_scoring_is_done_after_the_upgrades_phase_of_the_last_turn()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.GameTurn = 3;
            game.Players = new List<Player> { PlayerFactory.CreatePlayer("Ricky"), PlayerFactory.CreatePlayer("Martin") };
            game.LastTurn = true;

            game.EndCurrentPhase();

            Check.That(game.GameTurn).IsEqualTo(3);
            A.CallTo(() => scoring.GetPointsForFinalScoring(A<Player>.Ignored)).MustHaveHappened(Repeated.Exactly.Twice);
        }

        [TestMethod]
        public void The_last_turn_happens_when_the_craftmen_draw_pile_is_empty()
        {
            game.CurrentPhase = GamePhases.Craftsmen;
            game.LastTurn = false;
            game.CraftsmenDrawPile = new DrawPile();
            game.CraftsmenDrawPile.AddCard(CardFactory.CreateLumberjack());
            game.InitializeEvents();

            game.DrawACardToBuy();

            Check.That(game.LastTurn).IsTrue();
        }

        [TestMethod]
        public void The_last_turn_happens_when_the_buildings_draw_pile_is_empty()
        {
            game.CurrentPhase = GamePhases.Buildings;
            game.LastTurn = false;
            game.BuildingsDrawPile = new DrawPile();
            game.BuildingsDrawPile.AddCard(CardFactory.CreateMarket());
            game.InitializeEvents();

            game.DrawACardToBuy();

            Check.That(game.LastTurn).IsTrue();
        }

        [TestMethod]
        public void The_last_turn_happens_when_the_nobles_draw_pile_is_empty()
        {
            game.CurrentPhase = GamePhases.Nobles;
            game.LastTurn = false;
            game.NoblesDrawPile = new DrawPile();
            game.NoblesDrawPile.AddCard(CardFactory.CreateAdministrator());
            game.InitializeEvents();

            game.DrawACardToBuy();

            Check.That(game.LastTurn).IsTrue();
        }

        [TestMethod]
        public void The_last_turn_happens_when_the_upgrades_draw_pile_is_empty()
        {
            game.CurrentPhase = GamePhases.Upgrades;
            game.LastTurn = false;
            game.UpgradesDrawPile = new DrawPile();
            game.UpgradesDrawPile.AddCard(CardFactory.CreateBank());
            game.InitializeEvents();

            game.DrawACardToBuy();

            Check.That(game.LastTurn).IsTrue();
        }

        [TestMethod]
        public void Ending_the_final_scoring_raises_the_game_is_ended_event()
        {
            game.GameIsEnded += CatchGameIsEndedEvent;
            game.CurrentPhase = GamePhases.Upgrades;
            game.LastTurn = true;

            game.EndCurrentPhase();

            Check.That(eventRaised).IsTrue();
        }

        private void CatchGameIsEndedEvent(object sender, EventArgs e)
        {
            eventRaised = true;
        }

        #endregion

    }
}
