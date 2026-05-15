using System;
using System.Windows.Forms;

namespace Grocery_Management_System
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Catch any unhandled UI-thread exceptions instead of crashing silently.
            Application.ThreadException += (s, e) =>
                MessageBox.Show(
                    $"An unexpected error occurred:\n{e.Exception.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SignIn());
        }
    }
}
