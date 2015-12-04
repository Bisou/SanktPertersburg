using System.Collections.Generic;

namespace SanktPetersburg.Core
{
    public class Game
    {
        public List<Player> Players;
        public DrawPile CraftsmenDrawPile;
        public DrawPile BuildingsDrawPile;
        public DrawPile NoblesDrawPile;
        public List<Card> CardsToBuy;
        internal GamePhases CurrentPhase;
        internal int GameTurn = 0;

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