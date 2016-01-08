namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Craftsman : Card
    {
        public override Types Type
        {
            get { return Types.Craftsmen; }
        }
    }
}
