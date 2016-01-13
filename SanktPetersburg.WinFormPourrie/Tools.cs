using System.Drawing;
using System.Windows.Forms;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public static class Tools
    {
        public static void DisplayCardInButton(Card card, Button button)
        {
            if (card == null)
            {
                button.Text = "No Card";
                button.BackColor = Color.Gray;
                button.Enabled = false;
            }
            else
            {
                button.Text = card.NiceToString();
                button.BackColor = card.GetCardColor();
                button.Enabled = true;
            }
        }
    }
}