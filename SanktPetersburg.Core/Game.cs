using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    public class Game
    {
        private const int MaxNumberOfCardsToBuy = 8;
        public List<Player> Players;
        public IDrawPile CraftsmenDrawPile;
        public IDrawPile BuildingsDrawPile;
        public IDrawPile NoblesDrawPile;
        public List<Card> CardsToBuy;
        internal GamePhases CurrentPhase;
        internal int GameTurn;
        internal IScoring scoring;
        public int CurrentPlayer;
        internal bool LastTurn;

        internal void EndCurrentPhase()
        {
            CalculateScoring();
            SetNextPhase();
            RefillCardsToBuy();
            NoPlayerHasAlreadyPassedInTheNewPhase();
            NoObservatoryHasAlreadyBeenUsedInTheNewPhase();
        }

        public string GetPhase()
        {
            return CurrentPhase.ToString();
        }

        private void NoPlayerHasAlreadyPassedInTheNewPhase()
        {
            Players.ForEach(player => player.HasPassed = false);
        }

        private void NoObservatoryHasAlreadyBeenUsedInTheNewPhase()
        {
            Players.ForEach(player => player.Cards.OfType<Observatory>().ToList().ForEach(observatory => observatory.HasBeenUsed = false));
        }

        private void RefillCardsToBuy()
        {
            for (int i = CardsToBuy.Count; i < MaxNumberOfCardsToBuy; i++)
            {
                DrawACardToBuy();
            }
        }

        public void DrawACardToBuy()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftsmen:
                    DrawACraftsmanToBuy();
                    break;
                case GamePhases.Buildings:
                    DrawABuildingToBuy();
                    break;
                case GamePhases.Nobles:
                    DrawANobleToBuy();
                    break;
            }
            CheckIfOneDrawPileIsEmpty();
        }

        private void CheckIfOneDrawPileIsEmpty()
        {
            if (CardsToBuy.Last() == null)
            {
                LastTurn = true;
            }
        }

        private void DrawACraftsmanToBuy()
        {
            CardsToBuy.Add(CraftsmenDrawPile.DrawCard());
        }

        private void DrawABuildingToBuy()
        {
            CardsToBuy.Add(BuildingsDrawPile.DrawCard());
        }

        private void DrawANobleToBuy()
        {
            CardsToBuy.Add(NoblesDrawPile.DrawCard());
        }

        private void SetNextPhase()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftsmen:
                    EndCraftsmenPhase();
                    return;
                case GamePhases.Buildings:
                    EndBuildingsPhase();
                    return;
                case GamePhases.Nobles:
                    EndNoblesPhase();
                    return;
            }
        }

        private void EndCraftsmenPhase()
        {
            CurrentPhase = GamePhases.Buildings;
        }

        private void EndBuildingsPhase()
        {
            CurrentPhase = GamePhases.Nobles;
        }

        private void EndNoblesPhase()
        {
            if (LastTurn)
            {
                CalculateFinalScoring();
                return;
            }
            StartNewTurn();
            CurrentPhase = GamePhases.Craftsmen;
        }

        private void StartNewTurn()
        {
            GameTurn++;
            CardsToBuy.RemoveAll(card => card.IsDiscounted);
            CardsToBuy.ForEach(card => card.IsDiscounted = true);
        }

        private void CalculateFinalScoring()
        {
            Players = Players.Select(player => scoring.ProcessFinalScoringPhase(player)).ToList();
        }

        private void CalculateScoring()
        {
            Players = Players.Select(player => scoring.ProcessScoringPhase(player, CurrentPhase)).ToList();
        }

        //sortir une classe actions?
        public void CurrentPlayerPasses()
        {
            Players.ElementAt(CurrentPlayer).HasPassed = true;
            if (Players.TrueForAll(player => player.HasPassed))
            {
                EndCurrentPhase();
                return;
            }
            ChangePlayer();
        }

        private void ChangePlayer()
        {
            CurrentPlayer++;
            if (CurrentPlayer >= Players.Count)
            {
                CurrentPlayer = 0;
            }
            Players.ElementAt(CurrentPlayer).HasPassed = false;
        }

        public void CurrentPlayerBuysCard(int cardPosition)
        {
            var boughtCard = CardsToBuy.ElementAt(cardPosition);
            CardsToBuy.RemoveAt(cardPosition);
            Players.ElementAt(CurrentPlayer).BuyCard(boughtCard);
            ChangePlayer();
        }

        public List<string> Features()
        {
            return new List<string>
            {
                "Does not contain the tokens for starting players yet",
                "Does not contain the upgrade cards yet",
                "Special buildings are not special yet (observatory...)",
                "Contains only the base game (no extension yet)"
            };
        }

        public void CurrentPlayerTakesCardInHand(int cardPosition)
        {
            var boughtCard = CardsToBuy.ElementAt(cardPosition);
            CardsToBuy.RemoveAt(cardPosition);
            Players.ElementAt(CurrentPlayer).TakeCardInHand(boughtCard);
            ChangePlayer();
        }

        public void CurrentPlayerPlaysCardFromHand(int cardPosition)
        {
            var cardToPlay = Players.ElementAt(CurrentPlayer).CardsInHand.ElementAt(cardPosition);
            Players.ElementAt(CurrentPlayer).PlayCardFromHand(cardToPlay);
        }
    }
}