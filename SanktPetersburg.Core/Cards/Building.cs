namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Building : Card
    {
        public override Types Type
        {
            get { return Types.Buildings; }
        }
    }
}
