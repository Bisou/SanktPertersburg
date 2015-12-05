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

        public void AddCraftsmanToBuy()
        {
            CardsToBuy.Add(CraftsmenDrawPile.DrawCard());
        }

        public void AddBuildingToBuy()
        {
            CardsToBuy.Add(BuildingsDrawPile.DrawCard());
        }

        public void AddNobleToBuy()
        {
            CardsToBuy.Add(NoblesDrawPile.DrawCard());
        }

        internal void EndCurrentPhase()
        {
            CalculateScoring();
            SetNextPhase();
            RefillCardsToBuy();
        }

        private void RefillCardsToBuy()
        {
            for (int i = CardsToBuy.Count; i < MaxNumberOfCardsToBuy; i++)
            {
                DrawACardToBuy();
            }
        }

        private void DrawACardToBuy()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftmen:
                    DrawACraftsmanToBuy();
                    return;
                case GamePhases.Buildings:
                    DrawABuildingToBuy();
                    return;
                case GamePhases.Nobles:
                    DrawANobleToBuy();
                    return;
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
                case GamePhases.Craftmen:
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

        private void CalculateScoring()
        {
            Players = Players.Select(player => scoring.ProcessScoringPhase(player, CurrentPhase)).ToList();
        }

        private void EndBuildingsPhase()
        {
            CurrentPhase = GamePhases.Nobles; 
        }

        private void EndNoblesPhase()
        {
            GameTurn++;
            CurrentPhase = GamePhases.Craftmen;
        }

        //TODO: extract scoring class
        public void CraftsmenScoring()
        {
            throw new System.NotImplementedException();
        }

        public void BuildingsScoring()
        {
            throw new System.NotImplementedException();
        }

        public void NoblesScoring()
        {
            throw new System.NotImplementedException();
        }

        public void FinalScoring()
        {
            throw new System.NotImplementedException();
        }
    }
}