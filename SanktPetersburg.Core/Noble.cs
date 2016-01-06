namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Noble : Card
    {
        public override CardTypes Type
        {
            get { return CardTypes.Nobles; }
        }
    }
}
