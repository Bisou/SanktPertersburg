using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameFactoryTests
    {
        [TestMethod]
        public void We_can_create_a_4_players_game()
        {
            var game = GameFactory.CreateGame(4);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(4);
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void We_cannot_create_a_game_with_more_than_4_players()
        {
            var game = GameFactory.CreateGame(5);

            Check.That(game).IsNull();
        }

        private static void CheckGameBasicProperties(Game game)
        {
            Check.That(game.CraftsmenDrawPile).IsNotNull();
            Check.That(game.BuildingsDrawPile).IsNotNull();
            Check.That(game.NoblesDrawPile).IsNotNull();
            Check.That(game.UpgradesDrawPile).IsNotNull();
            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftsmen);
            Check.That(game.scoring).IsInstanceOf<Scoring>();
            Check.That(game.LastTurn).IsFalse();
        }

        [TestMethod]
        public void We_can_create_a_3_players_game()
        {
            var game = GameFactory.CreateGame(3);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(3);
            Check.That(game.CardsToBuy).HasSize(6);
        }

        [TestMethod]
        public void We_can_create_a_2_players_game()
        {
            var game = GameFactory.CreateGame(2);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(2);
            Check.That(game.CardsToBuy).HasSize(4);
        }

        [TestMethod]
        public void We_can_create_a_1_player_game()
        {
            var game = GameFactory.CreateGame(1);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(1);
            Check.That(game.CardsToBuy).HasSize(2);
        }

        [TestMethod]
        public void In_a_solo_game_only_player_has_all_4_tokens()
        {
            var game = GameFactory.CreateGame(1);

            Check.That(game.CurrentPlayer.Tokens).HasSize(4);
            CheckAllFourTokensAreThere(game);
        }

        [TestMethod]
        public void In_a_2_players_game_tokens_are_correctly_distributed()
        {
            var game = GameFactory.CreateGame(2);

            Check.That(game.Players[0].Tokens).HasSize(2);
            Check.That(game.Players[1].Tokens).HasSize(2);
            CheckAllFourTokensAreThere(game);
        }

        [TestMethod]
        public void In_a_3_players_game_tokens_are_correctly_distributed()
        {
            var game = GameFactory.CreateGame(3);
            //TODO: check the rules
            Check.That(game.Players[0].Tokens).HasSize(2);
            Check.That(game.Players[1].Tokens).HasSize(1);
            Check.That(game.Players[2].Tokens).HasSize(1);
            CheckAllFourTokensAreThere(game);
        }

        [TestMethod]
        public void In_a_4_players_game_tokens_are_correctly_distributed()
        {
            var game = GameFactory.CreateGame(4);

            Check.That(game.Players[0].Tokens).HasSize(1);
            Check.That(game.Players[1].Tokens).HasSize(1);
            Check.That(game.Players[2].Tokens).HasSize(1);
            Check.That(game.Players[3].Tokens).HasSize(1);
            CheckAllFourTokensAreThere(game);
        }

        private static void CheckAllFourTokensAreThere(Game game)
        {
            var allTokens = game.Players.SelectMany(player => player.Tokens).ToList();
            Check.That(allTokens.Count(token => token.Type == TokenType.Craftsmen)).IsEqualTo(1);
            Check.That(allTokens.Count(token => token.Type == TokenType.Buildings)).IsEqualTo(1);
            Check.That(allTokens.Count(token => token.Type == TokenType.Nobles)).IsEqualTo(1);
            Check.That(allTokens.Count(token => token.Type == TokenType.Upgrades)).IsEqualTo(1);
        }

        [TestMethod]
        public void Tokens_are_randomly_distributed()
        {
            var games = new List<Game>
            {
                GameFactory.CreateGame(4),
                GameFactory.CreateGame(4),
                GameFactory.CreateGame(4),
                GameFactory.CreateGame(4)
            };

            var startingPlayers = games.Select(game => game.CurrentPlayer.Name);
            Check.That(startingPlayers.Distinct().Count()).IsGreaterThan(1);
        }
    }
}
