using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class PlayerFactoryTests
    {
        private readonly PlayerFactory playerFactory;

        public PlayerFactoryTests()
        {
            playerFactory = new PlayerFactory();
        }

        [TestMethod]
        public void We_can_create_a_player()
        {
            var player = playerFactory.CreatePlayer("Black Jack");
            
            Check.That(player.VictoryPoints).IsEqualTo(0);
            Check.That(player.Coins).IsEqualTo(25);
            Check.That(player.Cards).HasSize(0);
            Check.That(player.Name).IsEqualTo("Black Jack");
            Check.That(player.CardsInHand).HasSize(0);
            Check.That(player.HasPassed).IsFalse();
        }
    }
}
