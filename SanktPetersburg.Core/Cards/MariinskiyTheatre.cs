using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class MariinskiyTheatre : UpgradedBuilding
    {
        public override int GetCoins(Player player)
        {
            return player.Cards.OfType<Noble>().Count();
        }

        public override string NiceToString()
        {
            return string.Format("{0}, earns 1 coin per noble", base.NiceToString());
        }
    }
}