using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SanktPetersburg.Core;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class ChooseActionForDrawnCard : Form
    {
        public ChooseActionForDrawnCard(Card card, Game game)
        {
            InitializeComponent();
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
