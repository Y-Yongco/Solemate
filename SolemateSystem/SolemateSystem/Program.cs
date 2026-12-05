using System;
using System.Windows.Forms;

namespace SolemateSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Database.TestConnection();

                Database.InitializeAccounts();

                Application.Run(new FrmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Solemate System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}