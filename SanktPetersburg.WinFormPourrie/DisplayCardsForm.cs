using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class DisplayCardsForm : Form
    {
        protected readonly List<Button> AllButtons = new List<Button>();
        private const int DistanceBetweenTwoButtons = 15;
        private const int CardsVerticalLocation = 50;
        public DisplayCardsForm()
        {
            InitializeComponent();
        }

        public void Display(List<Card> cards, int cardsVerticalLocation = CardsVerticalLocation)
        {
            cards
                .OrderBy(card => card.CardType)
                .ThenBy(card => card.Coins)
                .ToList()
                .ForEach(card => Display(card, cardsVerticalLocation));
        }

        protected void SetTopDescription(string description)
        {
            topDescription.Text = description;
        }

        public void Display(Card card, int cardsVerticalLocation = CardsVerticalLocation)
        {
            var button = CreateButtonToDisplayCard(card);
            var nextLocation = 0;
            if (AllButtons.Any(x => x.Top.Equals(cardsVerticalLocation)))
            {
                var lastButton = AllButtons.Last(x => x.Top.Equals(cardsVerticalLocation));
                nextLocation = lastButton.Right;
            }
            nextLocation += DistanceBetweenTwoButtons;
            button.Location = new System.Drawing.Point(nextLocation, cardsVerticalLocation);
            Controls.Add(button);
            AllButtons.Add(button);
            //TODO: display cards on many lines
        }

        protected virtual Button CreateButtonToDisplayCard(Card card)
        {
            var cardButton = new Button
            {
                Size = new System.Drawing.Size(130, 80),
                UseVisualStyleBackColor = true
            };
            Tools.DisplayCardInButton(card, cardButton);
            
            //cardButton.Click += new System.EventHandler(cardButton_Click);
            return cardButton;

        }
    }
}
