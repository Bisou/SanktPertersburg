namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class UpgradedBuilding : Building, IUpgradedCard
    {
        public override CardTypes Type
        {
            get { return CardTypes.Upgrades; }
        }
    }
}
