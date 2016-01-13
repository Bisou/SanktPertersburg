using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class DisplayCardsForm : Form
    {
        private readonly List<Button> allButtons = new List<Button>();
        private const int DistanceBetweenTwoButtons = 15;
        public DisplayCardsForm()
        {
            InitializeComponent();
        }

        public void Display(List<Card> cards)
        {
            cards.ForEach(Display);
        }

        public void Display(Card card)
        {
            var button = CreateButtonToDisplayCard(card);
            var nextLocation = 0;
            if (allButtons.Any())
            {
                var lastButton = allButtons.Last();
                nextLocation = lastButton.Right;
            }
            nextLocation += DistanceBetweenTwoButtons;
            button.Location = new System.Drawing.Point(nextLocation, 151);
            Controls.Add(button);
            allButtons.Add(button);
            //TODO: make scrollbar work
            //TODO: display player description on top
            //TODO: display cards on many lines
        }

        private Button CreateButtonToDisplayCard(Card card)
        {
            var cardButton = new Button
            {
                Size = new System.Drawing.Size(134, 81),
                UseVisualStyleBackColor = true
            };
            Tools.DisplayCardInButton(card, cardButton);
            
            //cardButton.Click += new System.EventHandler(cardButton_Click);
            return cardButton;

        }
    }
}
