namespace SanktPetersburg.Core
{
    [Equals, ToString]
    public class Token
    {
        public TokenType Type { get; internal set; }
    }
}
