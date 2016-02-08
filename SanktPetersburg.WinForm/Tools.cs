using System;
using System.Windows.Forms;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinForm
{
    public static class Tools
    {
        public static void DisplayCardInButton(Card cardToDisplay, Button buttonForNormalCard, ToolTip tooltip, Button buttonForDiscountedCard)
        {
            if (cardToDisplay == null)
            {
                buttonForNormalCard.Visible = false;
                buttonForDiscountedCard.Visible = false;
                return;
            }
            if (cardToDisplay.IsDiscounted)
            {
                buttonForNormalCard.Visible = false;
                DisplayCardInButton(cardToDisplay, buttonForDiscountedCard, tooltip);
            }
            else
            {
                buttonForDiscountedCard.Visible = false;
                DisplayCardInButton(cardToDisplay, buttonForNormalCard, tooltip);
            }
        }

        public static void DisplayCardInButton(Card cardToDisplay, Button buttonForDisplay, ToolTip tooltip)
        {
            if (cardToDisplay == null)
            {
                buttonForDisplay.Visible = false;
                return;
            }
            buttonForDisplay.Visible = true;
            tooltip.SetToolTip(buttonForDisplay, cardToDisplay.NiceToString());
            try
            {
                buttonForDisplay.BackgroundImage = cardToDisplay.GetCardImage();
                buttonForDisplay.Text = "";
            }
            catch (Exception)
            {
                buttonForDisplay.BackColor = cardToDisplay.GetCardColor();
                buttonForDisplay.Text = cardToDisplay.Name;
            }
            //TODO: add image & remove text
        }
    }
}