using System.Linq;
using System.Windows.Forms;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class DisplayPlayer : DisplayCardsForm
    {
        public DisplayPlayer()
        {
            InitializeComponent();
        }

        public void Display(Player player)
        {
            DescribePlayer(player);           
            Display(player.Cards.OfType<Craftsman>().Cast<Card>().ToList());
            Display(player.Cards.OfType<Building>().Cast<Card>().ToList(), GetNextVerticalPosition());
            Display(player.Cards.OfType<Noble>().Cast<Card>().ToList(), GetNextVerticalPosition());
            DisplayCardsInHand(player);
        }

        private void DisplayCardsInHand(Player player)
        {
            if (player.CardsInHand.Any())
            {
                var label = new Label
                {
                    Text = "Cards in hand",
                    Location = new System.Drawing.Point(12, GetNextVerticalPosition())
                };
                Controls.Add(label);
                Display(player.CardsInHand, label.Bottom + 20);
            }
        }

        private int GetNextVerticalPosition()
        {
            return AllButtons.Max(button => button.Bottom) + 20;
        }

        private void DescribePlayer(Player player)
        {
            SetTopDescription(string.Format("Player {0} has {1} coins and {2} points", player.Name, player.Coins, player.VictoryPoints));
        }
    }
}
