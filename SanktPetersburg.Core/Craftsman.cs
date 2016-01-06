namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Craftsman : Card
    {
        public override CardTypes Type
        {
            get { return CardTypes.Craftsmen; }
        }
    }
}
