namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class UpgradedCraftsman : Craftsman, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }
    }
}
