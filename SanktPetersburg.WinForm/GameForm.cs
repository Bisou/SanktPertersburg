using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinForm
{
    public partial class GameForm : Form
    {
        //TODO: display real price

        private readonly Game game;
        private List<Button> cardsToBuyButtons;
        private List<Button> discountedCardsToBuyButtons;
        private List<Button> cardsInHandButtons;

        public GameForm(Game game)
        {
            this.game = game;
            InitializeComponent();
            InitializeButtons();
            InitializePlayerDescription();
            game.InitializeCallbacks(ChoosePointsForWarehouse, ChooseDrawPile, ChooseActionForDrawnCard, ChooseCardToUpgrade);
            game.GameIsEnded += EndGame;
            DisplayGame();
        }

        private void InitializePlayerDescription()
        {
            //TODO: add players
            //PlayerDescriptionTab.TabPages.Clear();
            //game.GetAllPlayers().ForEach(player => PlayerDescriptionTab.TabPages.Add(string.Format("Player {0}", player.Name)));
        }

        private void InitializeButtons()
        {
            cardsToBuyButtons = new List<Button>
            {
                CardToBuy1Button, CardToBuy2Button, CardToBuy3Button, CardToBuy4Button, CardToBuy5Button, CardToBuy6Button, CardToBuy7Button, CardToBuy8Button
            };
            discountedCardsToBuyButtons = new List<Button>
            {
                DiscountedCardToBuy1Button, DiscountedCardToBuy2Button, DiscountedCardToBuy3Button, DiscountedCardToBuy4Button, DiscountedCardToBuy5Button, DiscountedCardToBuy6Button, DiscountedCardToBuy7Button, DiscountedCardToBuy8Button
            };
            cardsInHandButtons = new List<Button>
            {
                CardInHand1Button, CardInHand2Button, CardInHand3Button, CardInHand4Button
            };

            CraftsmenDrawPileButton.BackgroundImage = game.GetCraftsmanDrawpileImage();
            BuildingsDrawPileButton.BackgroundImage = game.GetBuildingDrawpileImage();
            NoblesDrawPileButton.BackgroundImage = game.GetNobleDrawpileImage();
            UpgradesDrawPileButton.BackgroundImage = game.GetUpgradeDrawpileImage();
            BoardPanel.BackgroundImage = game.GetBoardImage();
        }

        private void DisplayGame()
        {
            var text = string.Format("We have {0} players", game.NumberOfPlayers);
            text += Environment.NewLine + string.Format("We are in the {0} phase", game.GetPhase());
            DescribeGame(text);
            PlayerDescriptionOld.Text = string.Format("CurrentPlayer is {0}", game.CurrentPlayer);
            DisplayDrawPiles();

            DisplayCardsToBuy();

            DisplayCardsInHand();

            DisplayAndEnableButtons();
        }

        private void DisplayAndEnableButtons()
        {
            DrawButton.Visible = game.CurrentPlayerCanUseObservatory();
            BuyButton.Checked = true;
            TakeButton.Visible = true;
            //TODO: move condition to Player class
            if (game.CurrentPlayer.CardsInHand.Count >= 4
                || (game.CurrentPlayer.CardsInHand.Count == 3
                    && !game.CurrentPlayer.HasInn))
            {
                TakeButton.Visible = false;
            }
        }

        private void DisplayDrawPiles()
        {
            CraftsmenDrawPileButton.Visible = game.CraftsmenDrawPile.Count > 0;
            BuildingsDrawPileButton.Visible = game.BuildingsDrawPile.Count > 0;
            NoblesDrawPileButton.Visible = game.NoblesDrawPile.Count > 0;
            UpgradesDrawPileButton.Visible = game.UpgradesDrawPile.Count > 0;
            ToolTips.SetToolTip(CraftsmenDrawPileButton, string.Format("Craftsmen ({0})", game.CraftsmenDrawPile.Count));
            ToolTips.SetToolTip(BuildingsDrawPileButton, string.Format("Buildings ({0})", game.BuildingsDrawPile.Count));
            ToolTips.SetToolTip(NoblesDrawPileButton, string.Format("Nobles ({0})", game.NoblesDrawPile.Count));
            ToolTips.SetToolTip(UpgradesDrawPileButton, string.Format("Upgrades ({0})", game.UpgradesDrawPile.Count));
        }

        private void DisplayCardsToBuy()
        {
            Card cardToDisplay = null;
            for (var i = 7; i >= 0; i--)
            {
                if (game.CardsToBuy.Count > i)
                {
                    cardToDisplay = game.CardsToBuy.ElementAt(i);
                }
                Tools.DisplayCardInButton(cardToDisplay, cardsToBuyButtons.ElementAt(i), ToolTips, discountedCardsToBuyButtons.ElementAt(i));
                if (cardToDisplay != null)
                {
                    if (TakeButton.Checked || cardToDisplay.CanBeBoughtBy(game.CurrentPlayer))
                    {
                        EnableButton(cardsToBuyButtons.ElementAt(i));
                    }
                    else
                    {
                        DisableButton(cardsToBuyButtons.ElementAt(i));
                    }
                }
            }
        }

        private void EnableButton(Button button)
        {
            button.FlatAppearance.BorderSize = 3;
            button.FlatAppearance.BorderColor = Color.Chartreuse;
        }

        private void DisableButton(Button button)
        {
            button.FlatAppearance.BorderSize = 0;
        }

        private void DisplayCardsInHand()
        {
            Card cardToDisplay = null;
            for (var i = 3; i >= 0; i--)
            {
                if (game.CurrentPlayer.CardsInHand.Count > i)
                {
                    cardToDisplay = game.CurrentPlayer.CardsInHand.ElementAt(i);
                }
                Tools.DisplayCardInButton(cardToDisplay, cardsInHandButtons.ElementAt(i), ToolTips);
            }
        }

        private void DescribeGame(string text)
        {
            PlayersSummary.Text = text;
        }

        private static Card ChooseCardToUpgrade(List<Card> cardsThatCanBeUpgraded)
        {
            var chooseCardToUpgradeForm = new ChooseCardToupgrade();
            chooseCardToUpgradeForm.Initialize(cardsThatCanBeUpgraded);
            chooseCardToUpgradeForm.ShowDialog();
            var cardName = chooseCardToUpgradeForm.ReturnValue;
            return cardsThatCanBeUpgraded.First(card => card.Name.Equals(cardName));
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
                if (BuyButton.Checked && game.CardsToBuy.ElementAt(cardId).CanBeBoughtBy(game.CurrentPlayer))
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

        private void PlayerDescription_Click(object sender, EventArgs e)
        {
            var playerDescription = new DisplayPlayer();
            playerDescription.Display(game.CurrentPlayer);
            playerDescription.Show();
        }

        private void TakeButton_Click(object sender, EventArgs e)
        {

        }

        private void BuyButton_Click(object sender, EventArgs e)
        {

        }

        private void GameForm_SizeChanged(object sender, EventArgs e)
        {
            RedrawBoard();
            RedrawDrawPiles();
            RedrawCardsToBuy();
            RedrawPlayerDescription();
            RedrawActionButtons();
            RedrawGameSummary();
        }

        private void RedrawActionButtons()
        {
            GameSummaryPanel.Location = new Point(GameSummaryPanel.Left, GameSummaryPanel.Bottom + 1);
            GameSummaryPanel.Width = GameSummaryPanel.Width;
            GameSummaryPanel.Height = BoardPanel.Height / 3;
        }

        private void RedrawGameSummary()
        {
            GameSummaryPanel.Location = new Point(BoardPanel.Width + 1, 0);
            GameSummaryPanel.Width = Width - BoardPanel.Width;
            GameSummaryPanel.Height = BoardPanel.Height * 2 / 3;
        }

        private void RedrawPlayerDescription()
        {
            PlayerDescriptionTab.Height = Height - BoardPanel.Height;
            //PlayerDescriptionTab.Width = Width;
        }

        private void RedrawCardsToBuy()
        {
            var cardWidth = GetNewSize(50);
            var cardHeight = GetNewSize(77);
            cardsToBuyButtons.ForEach(cardButton =>
            {
                cardButton.Width = cardWidth;
                cardButton.Height = cardHeight;
            });
            CardToBuy1Button.Location = GetNewLocation(46, 202);
            CardToBuy2Button.Location = GetNewLocation(112, 202);
            CardToBuy3Button.Location = GetNewLocation(177, 202);
            CardToBuy4Button.Location = GetNewLocation(242, 202);
            CardToBuy5Button.Location = GetNewLocation(304, 202);
            CardToBuy6Button.Location = GetNewLocation(372, 202);
            CardToBuy7Button.Location = GetNewLocation(436, 202);
            CardToBuy8Button.Location = GetNewLocation(502, 202);
            discountedCardsToBuyButtons.ForEach(cardButton =>
            {
                cardButton.Width = cardWidth;
                cardButton.Height = cardHeight;
            });
            DiscountedCardToBuy1Button.Location = GetNewLocation(46, 288);
            DiscountedCardToBuy2Button.Location = GetNewLocation(112, 288);
            DiscountedCardToBuy3Button.Location = GetNewLocation(177, 288);
            DiscountedCardToBuy4Button.Location = GetNewLocation(242, 288);
            DiscountedCardToBuy5Button.Location = GetNewLocation(304, 288);
            DiscountedCardToBuy6Button.Location = GetNewLocation(372, 288);
            DiscountedCardToBuy7Button.Location = GetNewLocation(436, 288);
            DiscountedCardToBuy8Button.Location = GetNewLocation(502, 288);
        }

        private void RedrawDrawPiles()
        {
            var drawPileWidth = GetNewSize(80);
            var drawPileHeight = GetNewSize(50);
            CraftsmenDrawPileButton.Width = drawPileWidth;
            CraftsmenDrawPileButton.Height = drawPileHeight;
            CraftsmenDrawPileButton.Location = GetNewLocation(151, 77);
            BuildingsDrawPileButton.Width = drawPileWidth;
            BuildingsDrawPileButton.Height = drawPileHeight;
            BuildingsDrawPileButton.Location = GetNewLocation(256, 77);
            NoblesDrawPileButton.Width = drawPileWidth;
            NoblesDrawPileButton.Height = drawPileHeight;
            NoblesDrawPileButton.Location = GetNewLocation(360, 77);
            UpgradesDrawPileButton.Width = drawPileWidth;
            UpgradesDrawPileButton.Height = drawPileHeight;
            UpgradesDrawPileButton.Location = GetNewLocation(464, 77);
        }

        private Point GetNewLocation(int referenceX, int referencY)
        {
            return new Point(GetNewSize(referenceX), GetNewSize(referencY));
        }

        private int GetNewSize(int referenceSize)
        {
            return referenceSize * BoardPanel.Width / 600;
        }

        private void RedrawBoard()
        {
            var boardWidth = Width * 2 / 3;
            var boardHeight = Height * 2 / 3;
            var boardRatio = 1.441;
            var idealBoardHeight = boardWidth / boardRatio;
            if (boardHeight >= idealBoardHeight)
            {
                boardHeight = (int)idealBoardHeight;
            }
            else
            {
                boardWidth = (int)(boardHeight * boardRatio);
            }
            BoardPanel.Width = boardWidth;
            BoardPanel.Height = boardHeight;
        }
    }
}
