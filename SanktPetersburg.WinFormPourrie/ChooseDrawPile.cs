using System;
using System.Windows.Forms;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class ChooseDrawPile : Form
    {
        public ChooseDrawPile(Game game)
        {
            InitializeComponent();
            CraftsmenButton.Text = string.Format("Craftmen ({0})", game.CraftsmenDrawPile.Count);
            CraftsmenButton.Enabled = game.CraftsmenDrawPile.Count > 1;
            BuildingsButton.Text = string.Format("Buildings ({0})", game.BuildingsDrawPile.Count);
            BuildingsButton.Enabled = game.BuildingsDrawPile.Count > 1;
            NoblesButton.Text = string.Format("Nobles ({0})", game.NoblesDrawPile.Count);
            NoblesButton.Enabled = game.NoblesDrawPile.Count > 1;
            UpgradesButton.Text = string.Format("Upgrades ({0})", game.UpgradesDrawPile.Count);
            UpgradesButton.Enabled = game.UpgradesDrawPile.Count > 1;
        }

        public CardTypes ReturnValue { get; set; }

        private void CraftsmenButton_Click(object sender, EventArgs e)
        {
            ReturnValue = CardTypes.Craftsmen;
            Close();
        }

        private void BuildingsButton_Click(object sender, EventArgs e)
        {
            ReturnValue = CardTypes.Buildings;
            Close();
        }

        private void NoblesButton_Click(object sender, EventArgs e)
        {
            ReturnValue = CardTypes.Nobles;
            Close();
        }

        private void UpgradesButton_Click(object sender, EventArgs e)
        {
            ReturnValue = CardTypes.Upgrades;
            Close();
        }
    }
}
