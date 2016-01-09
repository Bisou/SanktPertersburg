using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class GameForm : Form
    {
        //TODO: choose card to upgrade
        //TODO: manage end of game
        //TODO: check if card can be bought/upgraded before enabling button
        //TODO: display real price
        private Game game;
        public GameForm(Game game)
        {
            InitializeComponent();
            this.game = game;
            game.InitializeCallbacks(ChoosePointsForWarehouse, ChooseDrawPile, ChooseActionForDrawnCard, ChooseCardToUpgrade);
            game.GameIsEnded += EndGame;
            DisplayGame();
        }

        private void DisplayGame()
        {
            var text = string.Format("We have {0} players", game.NumberOfPlayers);
            text += Environment.NewLine + string.Format("We are in the {0} phase", game.GetPhase());
            DescribeGame(text);
            CraftsmenDrawPileButton.Enabled = false;
            BuildingsDrawPileButton.Enabled = false;
            NoblesDrawPileButton.Enabled = false;
            UpgradesDrawPileButton.Enabled = false;
            switch (game.GetPhase())
            {
                case "Craftsmen":
                    CraftsmenDrawPileButton.Enabled = true;
                    break;
                case "Buildings":
                    BuildingsDrawPileButton.Enabled = true;
                    break;
                case "Nobles":
                    NoblesDrawPileButton.Enabled = true;
                    break;
                case "Upgrades":
                    UpgradesDrawPileButton.Enabled = true;
                    break;
            }
            PlayerDescription.Text = string.Format("CurrentPlayer is {0}", game.CurrentPlayer);
            CraftsmenDrawPileButton.Text = string.Format("Craftsmen ({0})", game.CraftsmenDrawPile.Count);
            BuildingsDrawPileButton.Text = string.Format("Buildings ({0})", game.BuildingsDrawPile.Count);
            NoblesDrawPileButton.Text = string.Format("Nobles ({0})", game.NoblesDrawPile.Count);
            UpgradesDrawPileButton.Text = string.Format("Upgrades ({0})", game.UpgradesDrawPile.Count);
            Card1Button.Text = "No Card";
            Card1Button.BackColor = Color.Gray;
            Card1Button.Enabled = false;
            Card2Button.Text = "No Card";
            Card2Button.BackColor = Color.Gray;
            Card2Button.Enabled = false;
            Card3Button.Text = "No Card";
            Card3Button.BackColor = Color.Gray;
            Card3Button.Enabled = false;
            Card4Button.Text = "No Card";
            Card4Button.BackColor = Color.Gray;
            Card4Button.Enabled = false;
            Card5Button.Text = "No Card";
            Card5Button.BackColor = Color.Gray;
            Card5Button.Enabled = false;
            Card6Button.Text = "No Card";
            Card6Button.BackColor = Color.Gray;
            Card6Button.Enabled = false;
            Card7Button.Text = "No Card";
            Card7Button.BackColor = Color.Gray;
            Card7Button.Enabled = false;
            Card8Button.Text = "No Card";
            Card8Button.BackColor = Color.Gray;
            Card8Button.Enabled = false;
            if (game.CardsToBuy.Count > 0)
            {
                Card1Button.Text = game.CardsToBuy.ElementAt(0).NiceToString();
                Card1Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(0));
                Card1Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 1)
            {
                Card2Button.Text = game.CardsToBuy.ElementAt(1).NiceToString();
                Card2Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(1));
                Card2Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 2)
            {
                Card3Button.Text = game.CardsToBuy.ElementAt(2).NiceToString();
                Card3Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(2));
                Card3Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 3)
            {
                Card4Button.Text = game.CardsToBuy.ElementAt(3).NiceToString();
                Card4Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(3));
                Card4Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 4)
            {
                Card5Button.Text = game.CardsToBuy.ElementAt(4).NiceToString();
                Card5Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(4));
                Card5Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 5)
            {
                Card6Button.Text = game.CardsToBuy.ElementAt(5).NiceToString();
                Card6Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(5));
                Card6Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 6)
            {
                Card7Button.Text = game.CardsToBuy.ElementAt(6).NiceToString();
                Card7Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(6));
                Card7Button.Enabled = true;
            }
            if (game.CardsToBuy.Count > 7)
            {
                Card8Button.Text = game.CardsToBuy.ElementAt(7).NiceToString();
                Card8Button.BackColor = GetCardColor(game.CardsToBuy.ElementAt(7));
                Card8Button.Enabled = true;
            }

            CardInHand1Button.Text = "No Card in hand";
            CardInHand1Button.BackColor = Color.Gray;
            CardInHand1Button.Enabled = false;
            CardInHand2Button.Text = "No Card in hand";
            CardInHand2Button.BackColor = Color.Gray;
            CardInHand2Button.Enabled = false;
            CardInHand3Button.Text = "No Card in hand";
            CardInHand3Button.BackColor = Color.Gray;
            CardInHand3Button.Enabled = false;
            CardInHand4Button.Text = "No Card in hand";
            CardInHand4Button.BackColor = Color.Gray;
            CardInHand4Button.Enabled = false;
            if (game.CurrentPlayer.CardsInHand.Count > 0)
            {
                CardInHand1Button.Text = game.CurrentPlayer.CardsInHand.ElementAt(0).NiceToString();
                CardInHand1Button.BackColor = GetCardColor(game.CurrentPlayer.CardsInHand.ElementAt(0));
                CardInHand1Button.Enabled = true;
            }
            if (game.CurrentPlayer.CardsInHand.Count > 1)
            {
                CardInHand2Button.Text = game.CurrentPlayer.CardsInHand.ElementAt(1).NiceToString();
                CardInHand2Button.BackColor = GetCardColor(game.CurrentPlayer.CardsInHand.ElementAt(1));
                CardInHand2Button.Enabled = true;
            }
            if (game.CurrentPlayer.CardsInHand.Count > 2)
            {
                CardInHand3Button.Text = game.CurrentPlayer.CardsInHand.ElementAt(2).NiceToString();
                CardInHand3Button.BackColor = GetCardColor(game.CurrentPlayer.CardsInHand.ElementAt(2));
                CardInHand3Button.Enabled = true;
            }
            if (game.CurrentPlayer.CardsInHand.Count > 3)
            {
                CardInHand4Button.Text = game.CurrentPlayer.CardsInHand.ElementAt(3).NiceToString();
                CardInHand4Button.BackColor = GetCardColor(game.CurrentPlayer.CardsInHand.ElementAt(3));
                CardInHand4Button.Enabled = true;
            }
            
            DrawButton.Visible = game.CurrentPlayerCanUseObservatory();
            BuyButton.Checked = true;
            TakeButton.Enabled = true;
            if (game.CurrentPlayer.CardsInHand.Count >= 4
                            || (game.CurrentPlayer.CardsInHand.Count == 3
                            && !game.CurrentPlayer.HasInn))
            {
                TakeButton.Enabled = false;
            }
        }

        private Color GetCardColor(Card card)
        {
            if (card == null)
            {
                return Color.Gray; 
            }
            switch (card.CardType)
            {
                case CardTypes.Craftsmen:
                    return Color.Green;
                case CardTypes.Buildings:
                    return Color.Blue;
                case CardTypes.Nobles:
                    return Color.OrangeRed;
                case CardTypes.Upgrades:
                    return Color.DarkViolet;
                case CardTypes.Unknown:
                    return Color.Gray;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void DescribeGame(string text)
        {
            GameDescriptionLabel.Text = text;
        }

        private static Card ChooseCardToUpgrade(List<Card> cardsThatCanBeUpgraded)
        {
            throw new NotImplementedException();
        }

        private int ChoosePointsForWarehouse()
        {
            while (true)
            {
                var askingForm = new ChooseWarehousePoints();
                askingForm.ShowDialog();
                var pointsString = askingForm.ReturnValue;
                int points;
                if (int.TryParse(pointsString, out points))
                {
                    return points;
                }
                MessageBox.Show("I did not understand how many points you wanted. Please try again");
            }
        }

        private PlayerAction ChooseActionForDrawnCard(Card card)
        {
            var askingForm = new ChooseActionForDrawnCard(card, game);
            askingForm.ShowDialog();
            return askingForm.ReturnValue;
        }

        private CardTypes ChooseDrawPile()
        {
            var askingForm = new ChooseDrawPile(game);
            askingForm.ShowDialog();
            return askingForm.ReturnValue;
        }

        private void EndGame(object sender, EventArgs e)
        {
            var textToDisplay = "The game is finished";

            for (var i = 0; i < game.NumberOfPlayers; i++)
            {
                var player = game.GetPlayer(i);
                textToDisplay += Environment.NewLine + string.Format("{0} has {1} points", player.Name, player.VictoryPoints);
            }
            MessageBox.Show(textToDisplay);
            Application.Exit();
        }

        private void Card1Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(0);
            DisplayGame();
        }

        private void PlayerClickedOnCard(int cardId)
        {
            try
            {
                if (BuyButton.Checked)
                {
                    game.CurrentPlayerBuysCard(cardId);
                }
                else
                {
                    game.CurrentPlayerTakesCardInHand(cardId);
                }
            }
            catch (ApplicationException exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void Card2Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(1);
            DisplayGame();
        }

        private void Card3Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(2);
            DisplayGame();
        }

        private void Card4Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(3);
            DisplayGame();
        }

        private void Card5Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(4);
            DisplayGame();
        }

        private void Card6Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(5);
            DisplayGame();
        }

        private void Card7Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(6);
            DisplayGame();
        }

        private void Card8Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCard(7);
            DisplayGame();
        }

        private void PassButton_Click(object sender, EventArgs e)
        {
            game.CurrentPlayerPasses();
            DisplayGame();
        }

        private void DrawButton_Click(object sender, EventArgs e)
        {
            game.CurrentPlayerUsesHisObservatory();
            DisplayGame();
        }

        private void CardInHand1Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCardInHand(0);
            DisplayGame();
        }

        private void CardInHand2Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCardInHand(1);
            DisplayGame();
        }

        private void CardInHand3Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCardInHand(2);
            DisplayGame();
        }

        private void CardInHand4Button_Click(object sender, EventArgs e)
        {
            PlayerClickedOnCardInHand(3);
            DisplayGame();
        }

        private void PlayerClickedOnCardInHand(int cardId)
        {
            try
            {
                game.CurrentPlayerPlaysCardFromHand(cardId);
            }
            catch (ApplicationException exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
