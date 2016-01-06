namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class UpgradedNoble : Noble, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }
    }
}
