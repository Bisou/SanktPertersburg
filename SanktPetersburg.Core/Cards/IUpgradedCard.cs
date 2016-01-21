using System.Collections.Generic;

namespace SanktPetersburg.Core.Cards
{
    public interface IUpgradedCard : ICard
    {
        List<Card> GetUpgradableCards(List<Card> playerCards);
    }
}