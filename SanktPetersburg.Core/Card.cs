namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Card
    {
        public int Price { get; set; }
        public int Points { get; set; }
        public int Coins { get; set; }
        public string Name { get; set; }
        public bool IsDiscounted { get; set; }

        public string NiceToString()
        {
            var discount = string.Empty;
            if (IsDiscounted)
            {
                discount = " (Discounted)";
            }
            return string.Format("{0}: Price is {1}{2}, Gains are {3} coins and {4} points", Name, Price, discount, Coins, Points);
        }

        public virtual int GetPoints()
        {
            return Points;
        }
    }


}
