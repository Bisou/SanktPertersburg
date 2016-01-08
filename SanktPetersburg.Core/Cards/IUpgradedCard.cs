using System.Collections.Generic;

namespace SanktPetersburg.Core.Cards
{
    public interface IUpgradedCard
    {
        List<Card> GetUpgradableCards(List<Card> playerCards);
    }
}