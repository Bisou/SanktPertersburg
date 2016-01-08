namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class PotjemkinVillage : Building
    {
        private const int UpgradeValue = 6;

        public override int GetDiscountForUpgrade()
        {
            return UpgradeValue;
        }
    }
}