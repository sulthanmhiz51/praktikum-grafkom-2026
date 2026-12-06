using System;
using System.Windows.Forms;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Flicker-free double-buffered WinForms drawing surface.
    /// </summary>
    public class CanvasPanel : Panel
    {
        public CanvasPanel()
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
