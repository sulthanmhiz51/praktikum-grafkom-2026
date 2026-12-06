using System;
using System.Windows.Forms;

namespace Praktikum1
{
    internal static class Program
    {
        /// <summary>
        /// Titik masuk utama aplikasi Windows Forms (.NET Framework 4.5).
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
