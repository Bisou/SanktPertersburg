using System;
using System.Linq;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.Core
{
    public interface IScoring
    {
        Player ProcessScoringPhase(Player player, GamePhases currentPhase);
        Player ProcessFinalScoringPhase(Player player);
        void InitializeWarehouseScoring(Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring);
    }

    internal class Scoring : IScoring
    {
        private const int PenaltyPointPerCardInHand = 5;
        private const int NumberOfCoinsNeededForOnePoint = 10;
        private Func<int> askUserHowManyPointsHeWantsToGainForWarehouseScoring;

        public void InitializeWarehouseScoring(Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring)
        {
            this.askUserHowManyPointsHeWantsToGainForWarehouseScoring = callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring;
        }

        public Player ProcessScoringPhase(Player player, GamePhases currentPhase)
        {
            switch (currentPhase)
            {
                case GamePhases.Craftsmen:
                    return ProcessScoringPhase<Craftsman>(player);
                case GamePhases.Buildings:
                    return ProcessScoringPhase<Building>(player);
                case GamePhases.Nobles:
                    return ProcessScoringPhase<Noble>(player);
                default:
                    return player;
            }
        }

        private Player ProcessScoringPhase<T>(Player player) where T : Card
        {
            player.Coins += player.Cards.OfType<T>().Sum(card => card.GetCoins());
            player.VictoryPoints += player.Cards.OfType<T>().Sum(card => card.GetPoints());
            //TODO: refactor this shit! why is it not in the Warehouse, theater and tax collector class?
            if (typeof(T) == typeof(Building))
            {
                player = ProcessWarehouseScoring(player);
                player = ProcessMariinskiyTheatreScoring(player);
            }
            if (typeof(T) == typeof(Noble))
            {
                player = ProcessTaxCollectorScoring(player);
            }
            return player;
        }

        private Player ProcessTaxCollectorScoring(Player player)
        {
            if (!player.Cards.Any(card => card.Name.Equals(Names.TaxCollector)))
            {
                return player;
            }
            var coins = player.Cards.OfType<Craftsman>().Count();
            player.Coins += coins;
            return player;
        }

        private Player ProcessMariinskiyTheatreScoring(Player player)
        {
            if (!player.Cards.Any(card => card.Name.Equals(Names.MariinskiyTheatre)))
            {
                return player;
            }
            var coins = player.Cards.OfType<Noble>().Count();
            player.Coins += coins;
            return player;
        }

        private Player ProcessWarehouseScoring(Player player)
        {
            var numberOfWarehouses = player.Cards.Count(card => card.Name.Equals(Names.Warehouse));
            if (numberOfWarehouses.Equals(0))
            {
                return player;
            }
            var maximumPoints = numberOfWarehouses * 5;
            int points;
            while (true)
            {
                points = askUserHowManyPointsHeWantsToGainForWarehouseScoring();
                if (points * 2 <= player.Coins && points <= maximumPoints && points >= 0)
                {
                    break;
                }
            }
            player.Coins -= points * 2;
            player.VictoryPoints += points;
            return player;
        }

        public Player ProcessFinalScoringPhase(Player player)
        {
            player.VictoryPoints += CalculateFinalPointsForDistinctNobles(player);
            player = CalculateFinalPointsForCoins(player);
            player.VictoryPoints -= CalculatePenaltyPointsForCardsInHand(player);
            player.VictoryPoints = CheckThatScoreIsNotNegative(player);
            return player;
        }

        private static int CalculateFinalPointsForDistinctNobles(Player player)
        {
            var numberOfDistinctNobles = player.Cards.OfType<Noble>().Distinct().Count();
            var points = 0;
            for (var i = 1; i <= numberOfDistinctNobles; i++)
            {
                points += i;
            }
            if (points >= 55)
            {
                points = 55;
            }
            return points;
        }

        private int CalculatePenaltyPointsForCardsInHand(Player player)
        {
            return PenaltyPointPerCardInHand * player.CardsInHand.Count;
        }

        private Player CalculateFinalPointsForCoins(Player player)
        {
            var numberOfPointsForCoins = (int)player.Coins / NumberOfCoinsNeededForOnePoint;
            player.VictoryPoints += numberOfPointsForCoins;
            player.Coins -= NumberOfCoinsNeededForOnePoint * numberOfPointsForCoins;
            return player;
        }

        private static int CheckThatScoreIsNotNegative(Player player)
        {
            return player.VictoryPoints < 0 ? 0 : player.VictoryPoints;
        }
    }
}
