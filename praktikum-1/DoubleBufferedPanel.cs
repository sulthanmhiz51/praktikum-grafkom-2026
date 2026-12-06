using System;
using System.Windows.Forms;

namespace Praktikum1
{
    /// <summary>
    /// Panel kustom dengan DoubleBuffered aktif agar proses penggambaran GDI+
    /// tidak berkedip (flicker-free) dan otomatis digambar ulang saat jendela diubah ukurannya.
    /// </summary>
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            this.UpdateStyles();
        }
    }
}
