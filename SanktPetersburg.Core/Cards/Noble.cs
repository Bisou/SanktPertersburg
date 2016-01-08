namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Noble : Card
    {
        public override Types Type
        {
            get { return Types.Nobles; }
        }
    }
}
