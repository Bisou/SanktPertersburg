namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Card
    {
        public int Price { get; set; }
        public int Points { get; set; }
        public int Coins { get; set; }
        public string Name { get; set; }

        public string NiceToString()
        {
            return string.Format("{0}: Price is {1}, Gains are {2} coins and {3} points", Name, Price, Coins, Points);
        }
    }


}
