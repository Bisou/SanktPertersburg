using System;
using System.Windows.Forms;

namespace SanktPetersburg.WinFormPourrie
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var createGameForm = new CreateGameForm();
            createGameForm.Show();
            Application.Run();
        }
    }
}
