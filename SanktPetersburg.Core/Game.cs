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