using System;
using System.Threading;
using System.Windows.Forms;

namespace Praktikum1
{
    internal static class Program
    {
        /// <summary>
        /// Titik masuk utama aplikasi Windows Forms (.NET Framework 4.5).
        /// Dilengkapi penanganan eksepsi global agar aplikasi tidak langsung menutup
        /// sebelum pengguna dapat membaca detail galat.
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
                ShowFatalError("Terjadi kesalahan saat menjalankan Praktikum 1:", ex);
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
                    "Error — Praktikum 1",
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
                "Error — Praktikum 1",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
