namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Craftsman : Card
    {
        public override CardTypes CardType
        {
            get { return CardTypes.Craftsmen; }
        }
    }
}
