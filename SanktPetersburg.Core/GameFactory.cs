using System.Collections.Generic;
using System.Linq;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.Core
{
    public static class GameFactory
    {
        public static Game CreateGame(int numberOfPlayers, bool addUpgradeCards = true)
        {
            if (NumberOfPlayersIsNotValid(numberOfPlayers))
            {
                return null;
            }

            var game = new Game
            {
                Players = new List<Player>(),
                CardsToBuy = new List<Card>(),
                CurrentPhase = GamePhases.Craftsmen,
                scoring = new Scoring(),
                LastTurn = false
            };

            AddPlayers(numberOfPlayers, game);
            AddCards(game);
            DrawFirstCards(numberOfPlayers, game);
            game.InitializeEvents();
            game.SetStartingPlayer();
            return game;
        }

        private static bool NumberOfPlayersIsNotValid(int numberOfPlayers)
        {
            return numberOfPlayers > 4 || numberOfPlayers < 1;
        }

        private static void DrawFirstCards(int numberOfPlayers, Game game)
        {
            for (var i = 0; i < numberOfPlayers * 2; i++)
            {
                game.DrawACardToBuy();
            }
        }

        private static void AddCards(Game game)
        {
            game.CraftsmenDrawPile = CardFactory.CreateCraftsmenDrawPile();
            game.BuildingsDrawPile = CardFactory.CreateBuildingsDrawPile();
            game.NoblesDrawPile = CardFactory.CreateNoblesDrawPile();
            game.UpgradesDrawPile = CardFactory.CreateUpgradesDrawPile();
        }

        private static void AddPlayers(int numberOfPlayers, Game game)
        {
            for (var i = 0; i < numberOfPlayers; i++)
            {
                game.Players.Add(PlayerFactory.CreatePlayer(i.ToString()));
            }
            AddTokensToPlayers(game.Players);
        }

        private static void AddTokensToPlayers(List<Player> players)
        {
            var tokenList = TokenFactory.CreateRandomTokenList();
            var playerCounter = 0;
            tokenList.ForEach(token =>
            {
                players.ElementAt(playerCounter).Tokens.Add(token);
                playerCounter = (playerCounter + 1) % players.Count();
            });
        }
    }
}
