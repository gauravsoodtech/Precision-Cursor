using System;
using System.Threading;
using System.Windows.Forms;

namespace DpiAssistant
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool firstInstance;
            using (new Mutex(true, @"Local\DpiAssistant.SingleInstance", out firstInstance))
            {
                if (!firstInstance)
                {
                    MessageBox.Show(
                        AppInfo.ProductName + " is already running.\r\n\r\nPress Ctrl+Alt+L to turn line lock on or off.",
                        AppInfo.ProductName,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    using (TrayAppContext context = new TrayAppContext())
                    {
                        Application.Run(context);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        AppInfo.ProductName + " could not start.\r\n\r\n" + ex.Message,
                        AppInfo.ProductName,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
