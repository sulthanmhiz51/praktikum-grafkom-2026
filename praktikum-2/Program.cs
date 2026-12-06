using System;
using System.Threading;
using System.Windows.Forms;

namespace Praktikum2
{
    internal static class Program
    {
        /// <summary>
        /// Titik masuk utama aplikasi Windows Forms (.NET Framework 4.5)
        /// dengan penanganan galat global agar jendela tidak menutup otomatis saat terjadi error.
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
                ShowFatalError("Terjadi kesalahan saat menjalankan Praktikum 2:", ex);
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowFatalError("Terjadi kesalahan pada UI Thread:", e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            if (ex != null)
            {
                ShowFatalError("Terjadi kesalahan tidak tertangani:", ex);
            }
            else
            {
                string raw = e.ExceptionObject != null ? e.ExceptionObject.ToString() : "(unknown error)";
                MessageBox.Show(
                    "Terjadi kesalahan tidak tertangani:\n\n" + raw,
                    "Error — Praktikum 2",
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
                "Error — Praktikum 2",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
