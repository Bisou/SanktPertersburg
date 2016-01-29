using System;
using System.Collections.Generic;
using System.Linq;

namespace SanktPetersburg.Core
{
    internal static class TokenFactory
    {
        public static List<Token> CreateRandomTokenList()
        {
            var tokenList = CreateTokenList();
            var numberOfTokens = tokenList.Count;
            var randomTokenList = new List<Token>();
            var random = new Random();
            for (var i = 0; i < numberOfTokens; i++)
            {
                var tokenId = random.Next(tokenList.Count);
                randomTokenList.Add(tokenList.ElementAt(tokenId));
                tokenList.RemoveAt(tokenId); 
            }
            return randomTokenList;
        }

        private static List<Token> CreateTokenList()
        {
            return new List<Token>
            {
                CreateCraftsmanToken(),
                CreateBuildingToken(),
                CreateNobleToken(),
                CreateUpgradeToken()
            };
        }

        private static Token CreateCraftsmanToken()
        {
            return new Token { Type = TokenType.Craftsmen };
        }

        private static Token CreateBuildingToken()
        {
            return new Token { Type = TokenType.Buildings };
        }

        private static Token CreateNobleToken()
        {
            return new Token { Type = TokenType.Nobles };
        }

        private static Token CreateUpgradeToken()
        {
            return new Token { Type = TokenType.Upgrades };
        }
    }
}