using System.Collections.Generic;
using System.Drawing;

namespace SanktPetersburg.Core.Cards
{
    public interface ICard
    {
        int Price { get; }
        int Points { get; }
        int Coins { get; }
        string Name { get; }
        bool IsDiscounted { get; }
        CardTypes CardType { get; }
        bool IsNotUpgraded { get; }
        string NiceToString();
        bool CanBeBoughtBy(Player player);
        int GetPoints(Player player);
        int GetCoins(Player player);
        int GetDiscountForUpgrade();
        int GetRealPrice(List<Card> playerCards, Card cardToUpgrade = null);
        Color GetCardColor();
    }
}