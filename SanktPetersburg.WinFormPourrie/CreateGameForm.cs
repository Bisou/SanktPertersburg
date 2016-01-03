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
    public partial class CreateGameForm : Form
    {
        public CreateGameForm()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            int numberOfPlayers = 0;
            if (radioButton1.Checked)
            {
                numberOfPlayers = 1;
            }
            else if (radioButton2.Checked)
            {
                numberOfPlayers = 2;
            }
            else if (radioButton3.Checked)
            {
                numberOfPlayers = 3;
            }
            else if (radioButton4.Checked)
            {
                numberOfPlayers = 4;
            }
            var game = GameFactory.CreateGame(numberOfPlayers, false);
            var gameForm = new GameForm(game);
            gameForm.Show();
            Close();
        }
    }
}
