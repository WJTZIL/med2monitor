using System;
using System.Windows.Forms;

namespace Med2Monitor
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            bool hasSecondaryMonitor = Screen.AllScreens.Length > 1;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!hasSecondaryMonitor)
            {
                MessageBox.Show(
                    "A secondary monitor is not detected.",
                    "Med2Monitor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            Application.Run(new MainForm());
        }
    }
}
