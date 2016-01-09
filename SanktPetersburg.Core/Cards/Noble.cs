namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Noble : Card
    {
        public override CardTypes CardType
        {
            get { return CardTypes.Nobles; }
        }
    }
}
