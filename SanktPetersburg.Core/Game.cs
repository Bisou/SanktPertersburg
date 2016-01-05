using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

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

        internal void EndCurrentPhase()
        {
            CalculateScoring();
            SetNextPhase();
            RefillCardsToBuy();
            NoPlayerHasAlreadyPassedInTheNewPhase();
            NoObservatoryHasAlreadyBeenUsedInTheNewPhase();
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
            catch (ApplicationException exception)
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

        private void StartNewTurn()
        {
            GameTurn++;
            CardsToBuy.RemoveAll(card => card.IsDiscounted);
            CardsToBuy.ForEach(card => card.IsDiscounted = true);
        }

        private void CalculateFinalScoring()
        {
            Players = Players.Select(player => scoring.ProcessFinalScoringPhase(player)).ToList();
        }

        private void CalculateScoring()
        {
            Players = Players.Select(player => scoring.ProcessScoringPhase(player, CurrentPhase)).ToList();
        }

        //sortir une classe actions?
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
            if (boughtCard is IUpgradedCard)
            {
                CurrentPlayerPlaysUpgradedCard(boughtCard);
            }
            else
            {
                CurrentPlayerBuysCard(boughtCard);
            }
            CardsToBuy.RemoveAt(cardPosition);
        }

        private void CurrentPlayerPlaysUpgradedCard(Card upgradedCardToPlay)
        {
            var possibleCardsToUpgrade = CurrentPlayer.GetUpgradableCards(upgradedCardToPlay);
            var cardToUpgrade = PlayerChoosesCardToUpgrade(possibleCardsToUpgrade);
            CheckCardToUpgrade(upgradedCardToPlay, cardToUpgrade);
            CurrentPlayer.UpgradeCard(cardToUpgrade, upgradedCardToPlay);
        }

        private void CheckCardToUpgrade(Card cardToPlay, Card cardToUpgrade)
        {
            var typeOfCardToPlay = GetCardType(cardToPlay);
            if (typeOfCardToPlay != CardTypes.Upgrades)
            {
                throw new ApplicationException("This card is not an upgrade card!");
            }
            var typeOfCardToUpgrade = GetCardType(cardToUpgrade);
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
            CurrentPlayer.BuyCard(boughtCard);
            ChangePlayer();
        }

        public List<string> Features()
        {
            return new List<string>
            {
                "Does not contain the tokens for starting players yet",
                "Does not contain the upgrade cards yet",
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
            CurrentPlayer.PlayCardFromHand(cardToPlay);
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
            CurrentPlayer.Cards.OfType<Observatory>().First().HasBeenUsed = true;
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

        internal CardTypes GetCardType(Card card)
        {
            if (card is IUpgradedCard)
            {
                return CardTypes.Upgrades;
            }
            if (card is Craftsman)
            {
                return CardTypes.Craftsmen;
            }
            if (card is Building)
            {
                return CardTypes.Buildings;
            }
            if (card is Noble)
            {
                return CardTypes.Nobles;
            }
            throw new InvalidEnumArgumentException("Unknown card");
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
        }

        public void InitializeCallbacks(Func<int> callbackToAskUserHowManyPointsHeWantsToGainForWarehouseScoring,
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

        public bool CurrentPlayerCanUpgrade<cardType>() where cardType : Card
        {
            throw new NotImplementedException();
        }
    }
}