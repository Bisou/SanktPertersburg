using System;
using System.Linq;

namespace SanktPetersburg.Core
{
    public interface IScoring
    {
        Player ProcessScoringPhase(Player player, GamePhases currentPhase);
        Player ProcessFinalScoringPhase(Player player);
    }

    internal class Scoring : IScoring
    {
        private const int PenaltyPointPerCardInHand = 5;
        private const int NumberOfCoinsNeededForOnePoint = 10;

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
            player.Coins += player.Cards.OfType<T>().Sum(card => card.Coins);
            player.VictoryPoints += player.Cards.OfType<T>().Sum(card => card.GetPoints());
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
            return numberOfDistinctNobles * numberOfDistinctNobles;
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
