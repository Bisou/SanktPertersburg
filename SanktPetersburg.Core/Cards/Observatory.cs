using System;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Observatory : Building
    {
        public bool HasBeenUsed { get; set; }

        public override int GetPoints(Player player)
        {
            if (HasBeenUsed)
            {
                return 0;
            }
            return base.GetPoints(player);
        }

        public override string NiceToString()
        {
            var niceToString = base.NiceToString()
                               + ", allows player to draw a card";
            
            if (HasBeenUsed)
            {
                niceToString += " (already used)";
            }
            return niceToString;
        }
    }
}