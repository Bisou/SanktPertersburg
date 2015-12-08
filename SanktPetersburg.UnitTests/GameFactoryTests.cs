using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class GameFactoryTests
    {
        private readonly GameFactory gameFactory;

        public GameFactoryTests()
        {
            gameFactory = new GameFactory();
        }

        [TestMethod]
        public void We_can_create_a_4_players_game()
        {
            var game = gameFactory.CreateGame(4);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(4);
            Check.That(game.CardsToBuy).HasSize(8);
        }

        [TestMethod]
        public void We_cannot_create_a_game_with_more_than_4_players()
        {
            var game = gameFactory.CreateGame(5);

            Check.That(game).IsNull();
        }

        private static void CheckGameBasicProperties(Game game)
        {
            Check.That(game.CraftsmenDrawPile).IsNotNull();
            Check.That(game.BuildingsDrawPile).IsNotNull();
            Check.That(game.NoblesDrawPile).IsNotNull();
            //Check.That(game.UpgradeDrawPile).IsNotNull();
            Check.That(game.CurrentPhase).IsEqualTo(GamePhases.Craftsmen);
            Check.That(game.scoring).IsInstanceOf<Scoring>();
            Check.That(game.LastTurn).IsFalse();
            Check.That(game.DiscountedCardsToBuy).HasSize(0);
        }

        [TestMethod]
        public void We_can_create_a_3_players_game()
        {
            var game = gameFactory.CreateGame(3);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(3);
            Check.That(game.CardsToBuy).HasSize(6);
        }

        [TestMethod]
        public void We_can_create_a_2_players_game()
        {
            var game = gameFactory.CreateGame(2);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(2);
            Check.That(game.CardsToBuy).HasSize(4);
        }

        [TestMethod]
        public void We_can_create_a_1_player_game()
        {
            var game = gameFactory.CreateGame(1);
            CheckGameBasicProperties(game);
            Check.That(game.Players).HasSize(1);
            Check.That(game.CardsToBuy).HasSize(2);
            //TODO: check the right value
        }
    }
}
