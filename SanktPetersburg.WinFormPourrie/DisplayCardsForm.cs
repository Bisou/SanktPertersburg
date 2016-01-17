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
                .GroupBy(card => card.Name)
                .OrderBy(group => group.First().Coins)
                .ThenBy(group => group.First().Name)
                .ToList()
                .ForEach(group => DisplayGroup(group, cardsVerticalLocation));
        }

        private void DisplayGroup(IGrouping<string, Card> group, int cardsVerticalLocation)
        {
            Display(group.Count(), group.First(), cardsVerticalLocation);
        }

        protected void SetTopDescription(string description)
        {
            topDescription.Text = description;
        }
        
        public void Display(int numberOfCards, Card card, int cardsVerticalLocation = CardsVerticalLocation)
        {
            var button = CreateButtonToDisplayCard(numberOfCards, card);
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

        protected virtual Button CreateButtonToDisplayCard(int numberOfCards, Card card)
        {
            var cardButton = new Button
            {
                Size = new System.Drawing.Size(130, 80),
                UseVisualStyleBackColor = true
            };
            Tools.DisplayCardInButton(card, cardButton);
            if (numberOfCards > 1)
            {
                cardButton.Text = string.Format("{0} {1}", numberOfCards, cardButton.Text);
            }
            //cardButton.Click += new System.EventHandler(cardButton_Click);
            return cardButton;

        }
    }
}
