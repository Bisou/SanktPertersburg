using System.Collections.Generic;

namespace SanktPetersburg.Core
{
    internal static class PlayerFactory
    {
        internal static Player CreatePlayer(string name)
        {
            return new Player
            {
                Name = name,
                HasPassed = false,
                VictoryPoints = 0,
                Coins = 25,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };
        }
    }
}
