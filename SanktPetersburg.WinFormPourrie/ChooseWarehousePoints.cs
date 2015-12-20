using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SanktPetersburg.WinFormPourrie
{
    public partial class ChooseWarehousePoints : Form
    {
        public ChooseWarehousePoints()
        {
            InitializeComponent();
        }

        public string ReturnValue { get; set; }

        private void OkButton_Click(object sender, EventArgs e)
        {
            ReturnValue = InputText.Text;
            Close();
        }
    }
}
