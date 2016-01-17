using System.Collections.Generic;
using System.Windows.Forms;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class ChooseCardToupgrade : DisplayCardsForm
    {
        public ChooseCardToupgrade()
        {
            InitializeComponent();
        }

        public string ReturnValue { get; set; }

        public void Initialize(List<Card> cards)
        {
            SetTopDescription("Select the card to upgrade");
            Display(cards);
        }

        protected override Button CreateButtonToDisplayCard(int numberOfCards, Card card)
        {
            var cardButton = base.CreateButtonToDisplayCard(numberOfCards, card);

            cardButton.Click += (sender, args) =>
                                                {
                                                    ReturnValue = card.Name;
                                                    Close();
                                                };
            return cardButton;
        }
    }
}
