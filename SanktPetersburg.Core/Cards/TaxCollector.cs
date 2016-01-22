using System.Linq;

namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class TaxCollector : UpgradedNoble
    {
        public override int GetCoins(Player player)
        {
            return  player.Cards.OfType<Craftsman>().Count();
        }

        public override string NiceToString()
        {
            return string.Format("{0}, earns 1 coin per craftsman", base.NiceToString());
        }
    }
}