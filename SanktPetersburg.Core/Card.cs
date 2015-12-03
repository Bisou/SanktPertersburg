namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Card
    {
        public int Price { get; set; }
        public int Points { get; set; }
        public int Coins { get; set; }
        public string Name { get; set; }
    }
}
