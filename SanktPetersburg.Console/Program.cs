using System;
using SanktPetersburg.Core;

namespace SanktPetersburg.ConsoleApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Sankt Petersburg Version 1");
            var game = CreateGame();
            while (true)
            {
                DisplayGame(game);
                AskForAction();
                var action = Console.ReadLine();
                PlayAction(game, action);
            }
        }

        private static void PlayAction(Game game, string action)
        {
            if (action == "Pass")
            {
                game.CurrentPlayerPasses();
                return;
            }
            if (action.StartsWith("Buy"))
            {
                var cardIdText = action.Substring(4);
                int cardId;
                if (int.TryParse(cardIdText, out cardId))
                {
                    game.CurrentPlayerBuysCard(cardId);
                }
                else
                {
                    Console.WriteLine("I did not understand which card you wanted to buy. Please try again");
                }
                return;
            }
            Console.WriteLine("I did not understand what you wanted to do. Please try again");
        }

        private static void AskForAction()
        {
            Console.WriteLine("What do you want to do? Type 'Pass' for passing. Type 'Buy #' to buy the card number #");
        }

        private static Game CreateGame()
        {
            Game game = null;
            while (game == null)
            {
                Console.WriteLine("How many players will play?");
                int numberOfPlayers;
                if (!int.TryParse(Console.ReadLine(), out numberOfPlayers))
                {
                    Console.WriteLine("This is not a number. Please try again");
                    continue;
                }
                var gameFactory = new GameFactory();
                game = gameFactory.CreateGame(numberOfPlayers);
                if (game == null)
                {
                    Console.WriteLine("We cannot create a game for {0} players", numberOfPlayers);
                }
            }
            return game;
        }

        private static void DisplayGame(Game game)
        {
            Console.WriteLine("We have {0} players", game.Players.Count);
            Console.WriteLine("We are in the {0} phase", game.GetPhase());
            Console.WriteLine("We have {0} cards to buy", game.CardsToBuy.Count);
            int cardId = 1;
            game.CardsToBuy.ForEach(card => DisplayCard(card, ref cardId));
        }

        private static void DisplayCard(Card card, ref int cardId)
        {
            Console.WriteLine("({4}) - {0}: Price is {1}, Gains are {2} coins and {3} points", card.Name, card.Price, card.Coins, card.Points, cardId);
            cardId++;
        }
    }
}
