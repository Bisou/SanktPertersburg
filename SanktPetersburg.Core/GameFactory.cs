using System;
using System.Collections.Generic;

namespace SanktPetersburg.Core
{
    public class GameFactory
    {
        public Game CreateGame(int numberOfPlayers)
        {
            if (NumberOfPlayersIsNotValid(numberOfPlayers))
            {
                return null;
            }

            var game = new Game
            {
                Players = new List<Player>(),
                CardsToBuy = new List<Card>(),
                DiscountedCardsToBuy = new List<Card>(),
                CurrentPhase = GamePhases.Craftsmen,
                scoring = new Scoring(),
                LastTurn = false
            };

            AddPlayers(numberOfPlayers, game);

            AddCards(game);

            DrawFirstCards(numberOfPlayers, game);

            return game;
        }

        private static bool NumberOfPlayersIsNotValid(int numberOfPlayers)
        {
            return numberOfPlayers > 4 || numberOfPlayers < 1;
        }

        private static void DrawFirstCards(int numberOfPlayers, Game game)
        {
            for (var i = 0; i < numberOfPlayers*2; i++)
            {
                game.DrawACardToBuy();
            }
        }

        private static void AddCards(Game game)
        {
            var cardFactory = new CardFactory();
            game.CraftsmenDrawPile = cardFactory.CreateCraftsmenDrawPile();
            game.BuildingsDrawPile = cardFactory.CreateBuildingsDrawPile();
            game.NoblesDrawPile = cardFactory.CreateNoblesDrawPile();
            //game.UpgradesDrawPile = cardFactory.CreateUpgradesDrawPile();
        }

        private static void AddPlayers(int numberOfPlayers, Game game)
        {
            var playerFactory = new PlayerFactory();
            for (var i = 0; i < numberOfPlayers; i++)
            {
                game.Players.Add(playerFactory.CreatePlayer(i.ToString()));
            }
        }
    }
}
