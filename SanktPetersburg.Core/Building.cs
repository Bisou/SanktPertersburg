namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Building : Card
    {
        public override CardTypes Type
        {
            get { return CardTypes.Buildings; }
        }
    }
}
