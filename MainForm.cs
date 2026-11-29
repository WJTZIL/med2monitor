using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Med2Monitor
{
    public partial class MainForm : Form
    {
        private readonly Timer med2Timer = new Timer();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X,
            int Y,
            int cx,
            int cy,
            uint uFlags
        );

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;

        public MainForm()
        {
            InitializeComponent();

            CheckMedvival();

            CheckSecondaryMonitor();

            med2Timer.Interval = 1000;
            med2Timer.Tick += (sender, e) =>
            {
                CheckMedvival();
            };

            med2Timer.Start();
        }

        private void CheckMedvival()
        {
            bool running = Process.GetProcessesByName("Medieval2").Length > 0;

            warning.Visible = !running;
        }

        private void CheckSecondaryMonitor()
        {
            bool hasSecondaryMonitor = Screen.AllScreens.Length > 1;

            warning2.Visible = !hasSecondaryMonitor;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            med2Timer.Stop();
            med2Timer.Dispose();

            base.OnFormClosed(e);
        }

        private void adjust_Click(object sender, EventArgs e)
        {
            if (Screen.AllScreens.Length < 2)
            {
                MessageBox.Show(
                    "Secondary monitor required.",
                    "Med2Monitor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            Process[] processes = Process.GetProcessesByName("Medieval2");

            IntPtr windowHandle = IntPtr.Zero;

            foreach (Process process in processes)
            {
                process.Refresh();

                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    windowHandle = process.MainWindowHandle;
                    break;
                }
            }

            if (windowHandle == IntPtr.Zero)
            {
                MessageBox.Show(
                    "Game is not open.",
                    "Med2Monitor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            Screen secondaryScreen = Screen.AllScreens[1];

            int x = secondaryScreen.WorkingArea.Left + 0;
            int y = secondaryScreen.WorkingArea.Top + 0;

            SetWindowPos(
                windowHandle,
                IntPtr.Zero,
                x,
                y,
                0,
                0,
                SWP_NOSIZE | SWP_NOZORDER
            );
        }

        private void githubSourceCode_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/wjtzil/med2monitor");
        }
    }
}
