using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using SanktPetersburg.Core.Cards;
using SanktPetersburg.Core.Images;

namespace SanktPetersburg.Core
{
    public class Game
    {
        private const int MaxNumberOfCardsToBuy = 8;
        internal List<Player> Players;
        public IDrawPile CraftsmenDrawPile;
        public IDrawPile BuildingsDrawPile;
        public IDrawPile NoblesDrawPile;
        public IDrawPile UpgradesDrawPile;
        public List<Card> CardsToBuy;
        internal GamePhases CurrentPhase;
        internal int GameTurn;
        internal IScoring scoring;
        public int CurrentPlayerId;
        internal bool LastTurn;
        public event EventHandler GameIsEnded;
        internal Func<List<Card>, Card> PlayerChoosesCardToUpgrade;
        internal Func<Card, PlayerAction> PlayerChoosesActionForDrawnCard;
        internal Func<CardTypes> PlayerChoosesDrawPileForObservatory;

        private void RaiseGameIsEndedEvent()
        {
            if (GameIsEnded != null)
            {
                GameIsEnded(this, EventArgs.Empty);
            }
        }

        public Image GetBoardImage()
        {
            return ImagesFactory.CreateImage("Board");
        }

        public Image GetCraftsmanDrawpileImage()
        {
            return ImagesFactory.CreateImage("Back-Craftsman");
        }

        public Image GetBuildingDrawpileImage()
        {
            return ImagesFactory.CreateImage("Back-Building");
        }

        public Image GetNobleDrawpileImage()
        {
            return ImagesFactory.CreateImage("Back-Noble");
        }

        public Image GetUpgradeDrawpileImage()
        {
            return ImagesFactory.CreateImage("Back-Upgrade");
        }

        public int NumberOfPlayers
        {
            get
            {
                return Players.Count;
            } 
        }

        public Player CurrentPlayer
        {
            get
            {
                return Players.ElementAt(CurrentPlayerId);
            } 
        }

        public Player GetPlayer(int playerId)
        {
            return Players.ElementAt(playerId);
        }

        public List<Player> GetAllPlayers()
        {
            return Players;
        }

        internal void EndCurrentPhase()
        {
            CalculateScoring();
            SetNextPhase();
            RefillCardsToBuy();
            NoPlayerHasAlreadyPassedInTheNewPhase();
            NoObservatoryHasAlreadyBeenUsedInTheNewPhase();
            SetStartingPlayer();
        }

        public string GetPhase()
        {
            return CurrentPhase.ToString();
        }

        private void NoPlayerHasAlreadyPassedInTheNewPhase()
        {
            Players.ForEach(player => player.HasPassed = false);
        }

        private void NoObservatoryHasAlreadyBeenUsedInTheNewPhase()
        {
            Players.ForEach(player => player.Cards.OfType<Observatory>().ToList().ForEach(observatory => observatory.HasBeenUsed = false));
        }

        private void RefillCardsToBuy()
        {
            try
            {
                for (int i = CardsToBuy.Count; i < MaxNumberOfCardsToBuy; i++)
                {
                    DrawACardToBuy();
                }
            }
            catch (ApplicationException)
            {
                //No more cards to draw
            }
        }

        public void DrawACardToBuy()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftsmen:
                    DrawACraftsmanToBuy();
                    break;
                case GamePhases.Buildings:
                    DrawABuildingToBuy();
                    break;
                case GamePhases.Nobles:
                    DrawANobleToBuy();
                    break;
                case GamePhases.Upgrades:
                    DrawAnUpgradeToBuy();
                    break;
            }
        }
        
        private void DrawACraftsmanToBuy()
        {
            CardsToBuy.Add(CraftsmenDrawPile.DrawCard());
        }

        private void DrawABuildingToBuy()
        {
            CardsToBuy.Add(BuildingsDrawPile.DrawCard());
        }

        private void DrawANobleToBuy()
        {
            CardsToBuy.Add(NoblesDrawPile.DrawCard());
        }

        private void DrawAnUpgradeToBuy()
        {
            CardsToBuy.Add(UpgradesDrawPile.DrawCard());
        }

        private void SetNextPhase()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftsmen:
                    EndCraftsmenPhase();
                    return;
                case GamePhases.Buildings:
                    EndBuildingsPhase();
                    return;
                case GamePhases.Nobles:
                    EndNoblesPhase();
                    return;
                case GamePhases.Upgrades:
                    EndUpgradesPhase();
                    return;
            }
        }

        private void EndCraftsmenPhase()
        {
            CurrentPhase = GamePhases.Buildings;
        }

        private void EndBuildingsPhase()
        {
            CurrentPhase = GamePhases.Nobles;
        }

        private void EndNoblesPhase()
        {
            CurrentPhase = GamePhases.Upgrades;
        }
        
        private void EndUpgradesPhase()
        {
            if (LastTurn)
            {
                CalculateFinalScoring();
                RaiseGameIsEndedEvent();
                return;
            }
            StartNewTurn();
            CurrentPhase = GamePhases.Craftsmen;
        }

        internal void StartNewTurn()
        {
            GameTurn++;
            CardsToBuy.RemoveAll(card => card.IsDiscounted);
            CardsToBuy.ForEach(card => card.IsDiscounted = true);
            GiveTokensToPlayerOnTheLeft();
        }

        private void GiveTokensToPlayerOnTheLeft()
        {
            var lastTokens = Players.First().Tokens;
            for (int i = 0; i < Players.Count - 1; i++)
            {
                Players.ElementAt(i).Tokens = Players.ElementAt(i + 1).Tokens;
            }
            Players.Last().Tokens = lastTokens;
        }

        private void CalculateFinalScoring()
        {
            Players.ForEach(player => player.VictoryPoints = scoring.GetPointsForFinalScoring(player));
        }

        private void CalculateScoring()
        {
            Players = Players.Select(player => scoring.ProcessScoringPhase(player, CurrentPhase)).ToList();
        }

        //TODO: sortir une classe actions... ou une enum
        public void CurrentPlayerPasses()
        {
            CurrentPlayer.HasPassed = true;
            if (Players.TrueForAll(player => player.HasPassed))
            {
                EndCurrentPhase();
                return;
            }
            ChangePlayer();
        }

        private void ChangePlayer()
        {
            CurrentPlayerId++;
            if (CurrentPlayerId >= Players.Count)
            {
                CurrentPlayerId = 0;
            }
            CurrentPlayer.HasPassed = false;
        }

        public void CurrentPlayerBuysCard(int cardPosition)
        {
            var boughtCard = CardsToBuy.ElementAt(cardPosition);
            CurrentPlayerBuysCard(boughtCard);
            CardsToBuy.RemoveAt(cardPosition);
            ChangePlayer();
        }

        private void CurrentPlayerBuysUpgradedCard(IUpgradedCard upgradedCardToPlay)
        {
            var possibleCardsToUpgrade = upgradedCardToPlay.GetUpgradableCards(CurrentPlayer.Cards);
            var cardToUpgrade = PlayerChoosesCardToUpgrade(possibleCardsToUpgrade);
            CheckCardToUpgrade((Card)upgradedCardToPlay, cardToUpgrade);
            CurrentPlayer.UpgradeCard(cardToUpgrade, (Card)upgradedCardToPlay);
        }

        private void CheckCardToUpgrade(Card cardToPlay, Card cardToUpgrade)
        {
            var typeOfCardToPlay = cardToPlay.CardType;
            if (typeOfCardToPlay != CardTypes.Upgrades)
            {
                throw new ApplicationException("This card is not an upgrade card!");
            }
            var typeOfCardToUpgrade = cardToUpgrade.CardType;
            if (typeOfCardToUpgrade == CardTypes.Upgrades)
            {
                throw new ApplicationException("You cannot upgrade an upgrade card!");
            }
            if (cardToPlay is Building && !(cardToUpgrade is Building))
            {
                throw new ApplicationException("You can only upgrade a building into a " + cardToPlay.Name);
            }
            if (cardToPlay is Noble && !(cardToUpgrade is Noble))
            {
                throw new ApplicationException("You can only upgrade a noble into a " + cardToPlay.Name);
            }
        }

        private void CurrentPlayerBuysCard(Card boughtCard)
        {
            var upgradedCard = boughtCard as IUpgradedCard;
            if (upgradedCard != null)
            {
                CurrentPlayerBuysUpgradedCard(upgradedCard);
            }
            else
            {
                CurrentPlayer.BuyCard(boughtCard);
            }
        }

        public List<string> Features()
        {
            return new List<string>
            {
                "Does not contain the Tokens for starting players yet",
                "Contains only the base game (no extension yet)"
            };
        }

        public void CurrentPlayerTakesCardInHand(int cardPosition)
        {
            var card = CardsToBuy.ElementAt(cardPosition);
            CardsToBuy.RemoveAt(cardPosition);
            CurrentPlayerTakesCardInHand(card);
        }

        private void CurrentPlayerTakesCardInHand(Card card)
        {
            CurrentPlayer.TakeCardInHand(card);
            ChangePlayer();
        }

        public void CurrentPlayerPlaysCardFromHand(int cardPosition)
        {
            var cardToPlay = CurrentPlayer.CardsInHand.ElementAt(cardPosition);
            CurrentPlayerBuysCard(cardToPlay);
            CurrentPlayer.RemoveCardFromHand(cardToPlay);
        }
        
        public void CurrentPlayerUsesHisObservatory()
        {
            Card cardDrawn;
            while (true)
            {
                var cardType = PlayerChoosesDrawPileForObservatory();
                var drawPile = GetDrawPile(cardType);
                if (drawPile.Count > 1)
                {
                    cardDrawn = DrawCardOfTheChoosenType(cardType);
                    break;
                }
            }

            while (true)
            {
                try
                {
                    var action = PlayerChoosesActionForDrawnCard(cardDrawn);
                    CurrentPlayerPerformsAction(action, cardDrawn);
                    break;
                }
                catch (Exception)
                {
                    //Pas génial ça
                }
            }
            CurrentPlayer.Cards.OfType<Observatory>().First(observatory => !observatory.HasBeenUsed).HasBeenUsed = true;
        }

        private Card DrawCardOfTheChoosenType(CardTypes cardType)
        {
            var drawPile = GetDrawPile(cardType);
            if (drawPile == null)
            {
                return null;
            }
            return drawPile.DrawCard();
        }

        private IDrawPile GetDrawPile(CardTypes cardType)
        {
            switch (cardType)
            {
                case CardTypes.Craftsmen:
                    return CraftsmenDrawPile;
                case CardTypes.Buildings:
                    return BuildingsDrawPile;
                case CardTypes.Nobles:
                    return NoblesDrawPile;
                case CardTypes.Upgrades:
                    return UpgradesDrawPile;
            }
            return null;
        }

        private void CurrentPlayerPerformsAction(PlayerAction action, Card cardDrawn)
        {
            switch (action)
            {
                case PlayerAction.Discard:
                    break;
                case PlayerAction.Play:
                    CurrentPlayerBuysCard(cardDrawn);
                    break;
                case PlayerAction.Take:
                    CurrentPlayerTakesCardInHand(cardDrawn);
                    break;
            }
        }

        internal void InitializeEvents()
        {
            CraftsmenDrawPile.IsEmpty += OneDrawPileIsEmpty;
            BuildingsDrawPile.IsEmpty += OneDrawPileIsEmpty;
            NoblesDrawPile.IsEmpty += OneDrawPileIsEmpty;
            UpgradesDrawPile.IsEmpty += OneDrawPileIsEmpty;
        }

        public void InitializeCallbacks(
            Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring,
            Func<CardTypes> callbackToAskUserWhichDrawPileToUseForObservatory,
            Func<Card, PlayerAction> callbackToAskUserWhichActionToDoWithDrawnCard,
            Func<List<Card>, Card> callbackToAskUserWhichCardToUpgrade)
        {
            
            scoring.InitializeWarehouseScoring(callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring);
            PlayerChoosesDrawPileForObservatory = callbackToAskUserWhichDrawPileToUseForObservatory;
            PlayerChoosesActionForDrawnCard = callbackToAskUserWhichActionToDoWithDrawnCard;
            PlayerChoosesCardToUpgrade = callbackToAskUserWhichCardToUpgrade;
        }

        private void OneDrawPileIsEmpty(object sender, EventArgs e)
        {
            LastTurn = true;
        }

        public bool CurrentPlayerCanUseObservatory()
        {
            return CurrentPhase.Equals(GamePhases.Buildings) 
                && CurrentPlayer.CanUseObservatory();
        }


        //TODO: extract an actionmanager class?
        internal void SetStartingPlayer()
        {
            //TODO: return only exits the lambda so we do useless computing for 0.0001 seconds
            var activeToken = GetActiveTokenForPhase();
            var activePlayer = 0;
            Players.ForEach(player =>
            {
                if (player.Tokens.Any(token => token.Equals(activeToken)))
                {
                    CurrentPlayerId = activePlayer;
                    return;
                }
                activePlayer++;
            });
        }

        private Token GetActiveTokenForPhase()
        {
            switch (CurrentPhase)
            {
                case GamePhases.Craftsmen:
                    return new Token {Type = TokenType.Craftsmen};
                case GamePhases.Buildings:
                    return new Token { Type = TokenType.Buildings };
                case GamePhases.Nobles:
                    return new Token { Type = TokenType.Nobles };
                case GamePhases.Upgrades:
                    return new Token { Type = TokenType.Upgrades };
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}