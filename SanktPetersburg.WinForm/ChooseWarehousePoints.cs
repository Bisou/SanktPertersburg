using System;
using System.Windows.Forms;

namespace SanktPetersburg.WinForm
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
