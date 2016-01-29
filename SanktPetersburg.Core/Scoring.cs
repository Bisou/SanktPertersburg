using System;
using System.Linq;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.Core
{
    public interface IScoring
    {
        Player ProcessScoringPhase(Player player, GamePhases currentPhase);
        int GetPointsForFinalScoring(Player player);
        void InitializeWarehouseScoring(Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring);
    }

    internal class Scoring : IScoring
    {
        private const int PenaltyPointPerCardInHand = 5;
        private const int NumberOfCoinsNeededForOnePoint = 10;
        private Func<int> askUserHowManyPointsHeWantsToGainForWarehouseScoring;

        public void InitializeWarehouseScoring(Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring)
        {
            askUserHowManyPointsHeWantsToGainForWarehouseScoring = callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring;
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
            player.Coins += player.Cards.OfType<T>().Sum(card => card.GetCoins(player));
            player.VictoryPoints += player.Cards.OfType<T>().Sum(card => card.GetPoints(player));
            //TODO: refactor this shit! why is it not in the Warehouse class?
            //simply override GetPoints
            if (typeof(T) == typeof(Building))
            {
                player = ProcessWarehouseScoring(player);
            }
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

        public int GetPointsForFinalScoring(Player player)
        {
            var victoryPoints = player.VictoryPoints;
            victoryPoints += CalculateFinalPointsForDistinctNobles(player);
            victoryPoints += CalculateFinalPointsForCoins(player);
            victoryPoints -= CalculatePenaltyPointsForCardsInHand(player);
            victoryPoints = CheckThatScoreIsNotNegative(victoryPoints);
            return victoryPoints;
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

        private static int CalculatePenaltyPointsForCardsInHand(Player player)
        {
            return PenaltyPointPerCardInHand * player.CardsInHand.Count;
        }

        private static int CalculateFinalPointsForCoins(Player player)
        {
            return player.Coins / NumberOfCoinsNeededForOnePoint;
        }

        private static int CheckThatScoreIsNotNegative(int victoryPoints)
        {
            return victoryPoints < 0 ? 0 : victoryPoints;
        }
    }
}
