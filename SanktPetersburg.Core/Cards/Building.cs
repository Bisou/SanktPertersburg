namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Building : Card
    {
        public override CardTypes CardType
        {
            get { return CardTypes.Buildings; }
        }
    }
}
