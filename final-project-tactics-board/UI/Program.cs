using System;
using System.Threading;
using System.Windows.Forms;

namespace TacticsBoard.UI
{
    internal static class Program
    {
        /// <summary>
        /// Standard .NET Framework 4.5 WinForms entry point with global modal error reporting
        /// so unhandled exceptions never close silently before the user can inspect them.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new ThreadExceptionEventHandler(OnThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnUnhandledException);

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                ShowFatalError("Fatal error starting 2D Football Tactics Board:", ex);
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowFatalError("Unhandled UI Thread exception:", e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            if (ex != null)
            {
                ShowFatalError("Unhandled domain exception:", ex);
            }
            else
            {
                string raw = e.ExceptionObject != null ? e.ExceptionObject.ToString() : "(unknown error)";
                MessageBox.Show(
                    "Unhandled domain exception:\n\n" + raw,
                    "Error — Tactics Board",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void ShowFatalError(string header, Exception ex)
        {
            string details = ex != null ? ex.ToString() : "(no exception details)";
            Console.Error.WriteLine(header);
            Console.Error.WriteLine(details);

            MessageBox.Show(
                header + "\n\n" + details,
                "Error — Tactics Board",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
