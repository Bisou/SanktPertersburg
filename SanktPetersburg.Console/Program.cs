using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.ConsoleApplication
{
    //TODO: check fix end of game
    //TODO: check if card can be bought/upgraded before doing action
    class Program
    {
        static Game game;

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Welcome to Sankt Petersburg Version 1");
            CreateGame();
            DisplayFeatures();
            while (true)
            {
                DisplayGame();
                AskForAction();
                var action = Console.ReadLine();
                PlayAction(action);
            }
        }

        private static void DisplayFeatures()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Specific rules for this game:");
            game.Features().ForEach(Console.WriteLine);
        }

        private static void PlayAction(string action)
        {
            if (action == "Pass")
            {
                game.CurrentPlayerPasses();
                WriteAction("You passed");
                return;
            }
            if (action == "Draw")
            {
                game.CurrentPlayerUsesHisObservatory();
                WriteAction("You used your observatory");
                return;
            }
            if (action.StartsWith("Buy"))
            {
                var cardIdText = action.Substring(4);
                int cardId;
                if (int.TryParse(cardIdText, out cardId))
                {
                    try
                    {
                        var cardName = game.CardsToBuy.ElementAt(cardId - 1).Name;
                        game.CurrentPlayerBuysCard(cardId - 1);
                        WriteAction(string.Format("You bought a {0}", cardName));
                    }
                    catch (ApplicationException exception)
                    {
                        WriteError(string.Format("{0}. Please try something else", exception.Message));
                    }
                    catch (Exception)
                    {
                        WriteError("I did not understand which card you wanted to buy. Please try again");
                    }

                }
                else
                {
                    WriteError("I did not understand which card you wanted to buy. Please try again");
                }
                return;
            }
            if (action.StartsWith("Take"))
            {
                var cardIdText = action.Substring(4);
                int cardId;
                if (int.TryParse(cardIdText, out cardId))
                {
                    try
                    {
                        var cardName = game.CardsToBuy.ElementAt(cardId - 1).Name;
                        game.CurrentPlayerTakesCardInHand(cardId - 1);
                        WriteAction(string.Format("You took a {0} in hand", cardName));

                    }
                    catch (ApplicationException exception)
                    {
                        WriteError(string.Format("{0}. Please try something else", exception.Message));
                    }
                    catch (Exception)
                    {
                        WriteError("I did not understand which card you wanted to take. Please try again");
                    }

                }
                else
                {
                    WriteError("I did not understand which card you wanted to take. Please try again");
                }
                return;
            }
            if (action.StartsWith("Play"))
            {
                var cardIdText = action.Substring(4);
                int cardId;
                if (int.TryParse(cardIdText, out cardId))
                {
                    try
                    {
                        var cardName = game.CurrentPlayer.CardsInHand.ElementAt(cardId - 1).Name;
                        game.CurrentPlayerPlaysCardFromHand(cardId - 1);
                        WriteAction(string.Format("You played a {0} from your hand", cardName));
                    }
                    catch (ApplicationException exception)
                    {
                        WriteError(string.Format("{0}. Please try something else", exception.Message));
                    }
                    catch (Exception)
                    {
                        WriteError("I did not understand which card you wanted to play. Please try again");
                    }

                }
                else
                {
                    WriteError("I did not understand which card you wanted to play. Please try again");
                }
                return;
            }
            WriteError("I did not understand what you wanted to do. Please try again");
        }

        private static PlayerAction ChooseActionForDrawnCard(Card card)
        {
            while (true)
            {
                WriteAction(string.Format("You drew a {0}", card));
                WriteAction("What do you want to do with it? Type 'Buy' to buy it. Type 'Take' to take it in hand. Type 'Discard' to discard it.");
                var action = Console.ReadLine();
                switch (action.Trim())
                {
                    case "Buy":
                        return PlayerAction.Play;
                    case "Take":
                        return PlayerAction.Take;
                    case "Discard":
                        return PlayerAction.Discard;
                    default:
                        WriteError("I did not understand what you wanted to do with the drawn card. Please try again");
                        break;
                }
            }
        }

        private static CardTypes ChooseDrawPile()
        {
            while (true)
            {
                WriteAction("From which pile do you want to draw your card? Type 'Craftmen', 'Buildings', 'Nobles' or 'Upgrades'.");
                var drawPile = Console.ReadLine();
                switch (drawPile.Trim())
                {
                    case "Craftmen":
                        return CardTypes.Craftsmen;
                    case "Buildings":
                        return CardTypes.Buildings;
                    case "Nobles":
                        return CardTypes.Nobles;
                    case "Upgrades":
                        return CardTypes.Upgrades;
                    default:
                        WriteError("I did not understand from which draw pile you wanted to draw. Please try again");
                        break;
                }
            }
        }

        private static void WriteError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
        }

        private static void WriteAction(string action)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(action);
        }

        private static void AskForAction()
        {
            var possibleActions = new StringBuilder();
            possibleActions.Append("What do you want to do? ");
            possibleActions.Append(
                "Type 'Pass' for passing. Type 'Buy #' to buy the card number #. Type 'Take #' to take the card number # in hand. Type 'Play #' to play the card number # from your hand.");
            if (game.CurrentPlayerCanUseObservatory())
            {
                possibleActions.Append(" Type 'Draw' to use your Observatory.");
            }
            WriteAction(possibleActions.ToString());
        }

        private static void CreateGame()
        {
            game = null;
            while (game == null)
            {
                WriteAction("How many players will play?");
                int numberOfPlayers;
                if (!int.TryParse(Console.ReadLine(), out numberOfPlayers))
                {
                    WriteError("This is not a number. Please try again");
                    continue;
                }
                game = GameFactory.CreateGame(numberOfPlayers);
                if (game == null)
                {
                    WriteError(string.Format("We cannot create a game for {0} players", numberOfPlayers));
                }
            }
            game.InitializeCallbacks(ChoosePointsForWarehouse,
                ChooseDrawPile,
                ChooseActionForDrawnCard,
                ChooseCardToUpgrade);
            game.GameIsEnded += EndGame;
        }

        private static Card ChooseCardToUpgrade(List<Card> cardsThatCanBeUpgraded)
        {
            while (true)
            {
                WriteAction("Which card do you want to upgrade? Type its number to upgrade it");
                DisplayListOfCards(cardsThatCanBeUpgraded);
                var cardIdText = Console.ReadLine();
                int cardId;
                if (int.TryParse(cardIdText, out cardId))
                {
                    try
                    {
                        return cardsThatCanBeUpgraded.ElementAt(cardId - 1);
                    }
                    catch (ApplicationException exception)
                    {
                        WriteError(string.Format("{0}. Please try something else", exception.Message));
                    }
                    catch (Exception)
                    {
                        WriteError("I did not understand which card you wanted to upgrade. Please try again");
                    }
                }
                else
                {
                    WriteError("I did not understand which card you wanted to upgrade. Please try again");
                }
            }
        }

        private static void EndGame(object sender, EventArgs e)
        {
            WriteAction("The game is finished");
            for (var i = 0; i < game.NumberOfPlayers; i++)
            {
                var player = game.GetPlayer(i);
                WriteAction(string.Format("{0} has {1} points", player.Name, player.VictoryPoints));
            }
            Console.ReadLine();
            Environment.Exit(0);
        }

        private static int ChoosePointsForWarehouse()
        {
            while (true)
            {
                WriteAction("How many points do you want to gain with your warehouse(s)?");
                var pointsString = Console.ReadLine();
                int points;
                if (Int32.TryParse(pointsString, out points))
                {
                    return points;
                }
                WriteError("I did not understand how many points you wanted. Please try again");
            }
        }

        private static void DisplayGame()
        {
            Console.ForegroundColor = GetPhaseColor(game.GetPhase());
            Console.WriteLine("We have {0} players", game.NumberOfPlayers);
            Console.WriteLine("We are in the {0} phase", game.GetPhase());
            Console.WriteLine("We have {0} cards to buy", game.CardsToBuy.Count);
            Console.WriteLine("CurrentPlayer is {0}", game.CurrentPlayer);
            DisplayListOfCards(game.CardsToBuy);
        }

        private static void DisplayListOfCards(List<Card> cardsToDisplay)
        {
            var cardId = 1;
            cardsToDisplay.ForEach(card => DisplayCard(card, ref cardId));
        }

        private static ConsoleColor GetPhaseColor(string phase)
        {
            switch (phase)
            {
                case "Craftsmen":
                    return ConsoleColor.DarkGreen;
                case "Buildings":
                    return ConsoleColor.DarkCyan;
                case "Nobles":
                    return ConsoleColor.DarkYellow;
                case "Upgrades":
                    return ConsoleColor.Magenta;
                default:
                    return ConsoleColor.Gray;
            }
        }

        private static void DisplayCard(Card card, ref int cardId)
        {
            Console.WriteLine("({0}) - {1}. This card will cost you {2} coins.", cardId, card.NiceToString(), card.GetRealPrice(game.CurrentPlayer.Cards));
            cardId++;
        }

    }
}
