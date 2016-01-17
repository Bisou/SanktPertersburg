using System;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Observatory : Building
    {
        public bool HasBeenUsed { get; set; }

        public override int GetPoints()
        {
            if (HasBeenUsed)
            {
                return 0;
            }
            return base.GetPoints();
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