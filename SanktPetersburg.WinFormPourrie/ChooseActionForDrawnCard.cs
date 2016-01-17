using System;
using System.Windows.Forms;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class ChooseActionForDrawnCard : Form
    {
        public ChooseActionForDrawnCard(Card card, Game game)
        {
            InitializeComponent();
            DrawnCardButton.Text = card.NiceToString();
            DrawnCardButton.BackColor = card.GetCardColor();
            if ((game.CurrentPlayer.CardsInHand.Count == 3 && !game.CurrentPlayer.HasInn)
                || game.CurrentPlayer.CardsInHand.Count == 4)
            {
                TakeButton.Enabled = false;
            }
        }

        public PlayerAction ReturnValue { get; set; }

        private void DiscardButton_Click(object sender, EventArgs e)
        {
            ReturnValue = PlayerAction.Discard;
            Close();
        }

        private void TakeButton_Click(object sender, EventArgs e)
        {
            ReturnValue = PlayerAction.Take;
            Close();
        }

        private void BuyButton_Click(object sender, EventArgs e)
        {
            ReturnValue = PlayerAction.Play;
            Close();
        }
    }
}
