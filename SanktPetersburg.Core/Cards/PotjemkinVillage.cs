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
        
        public override string NiceToString()
        {
            return string.Format("{0}, is worth {1} for upgrade", base.NiceToString(), UpgradeValue);
        }
    }
}