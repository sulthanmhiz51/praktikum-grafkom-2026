using System;
using System.Collections.Generic;
using System.Drawing;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Describes a circular or arc pitch marking in world pitch coordinates
    /// so both Main Pitch and Tactical Zoom Viewport can render identical geometry.
    /// </summary>
    public struct PitchArcSpec
    {
        public Point2D Center;
        public double Radius;
        public double StartAngleDeg;
        public double SweepAngleDeg;
        public bool IsFilledSpot;

        public PitchArcSpec(Point2D center, double radius, double startAngleDeg, double sweepAngleDeg, bool isFilledSpot)
        {
            this.Center = center;
            this.Radius = radius;
            this.StartAngleDeg = startAngleDeg;
            this.SweepAngleDeg = sweepAngleDeg;
            this.IsFilledSpot = isFilledSpot;
        }
    }

    /// <summary>
    /// Renders the football pitch, markings, 11v11 player tokens, and ball onto an off-screen PixelBuffer
    /// strictly via Core.BresenhamLine and Core.BresenhamCircle, then blits the Bitmap to GDI+.
    /// </summary>
    public class PitchRenderer : IDisposable
    {
        // High-contrast tactical palette (from tactical-ui skill)
        public static readonly int ArgbSurround = Color.FromArgb(255, 20, 58, 47).ToArgb();
        public static readonly int ArgbTurfLight = Color.FromArgb(255, 27, 77, 62).ToArgb();     // #1B4D3E
        public static readonly int ArgbTurfDark = Color.FromArgb(255, 23, 66, 53).ToArgb();      // #174235
        public static readonly int ArgbWhite = Color.FromArgb(255, 255, 255, 255).ToArgb();      // #FFFFFF
        public static readonly int ArgbHomeFill = Color.FromArgb(255, 0, 32, 93).ToArgb();       // #00205D
        public static readonly int ArgbHomeRim = Color.FromArgb(255, 212, 175, 55).ToArgb();     // #D4AF37
        public static readonly int ArgbAwayFill = Color.FromArgb(255, 192, 57, 43).ToArgb();     // #C0392B
        public static readonly int ArgbAwayRim = Color.FromArgb(255, 228, 159, 70).ToArgb();     // #E49F46
        public static readonly int ArgbShadow = Color.FromArgb(255, 14, 38, 30).ToArgb();
        public static readonly int ArgbBallOutline = Color.FromArgb(255, 30, 30, 30).ToArgb();
        public static readonly int ArgbSelectedRing = Color.FromArgb(255, 255, 255, 160).ToArgb();

        public const int PlayerDrawRadius = 13;
        public const int BallDrawRadius = 7;

        private PixelBuffer buffer;
        private Font jerseyFont;
        private SolidBrush whiteBrush;
        private StringFormat centerFormat;

        public PitchRenderer()
        {
            this.buffer = new PixelBuffer(800, 540);
            this.jerseyFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            this.whiteBrush = new SolidBrush(Color.White);
            this.centerFormat = new StringFormat();
            this.centerFormat.Alignment = StringAlignment.Center;
            this.centerFormat.LineAlignment = StringAlignment.Center;
        }

        /// <summary>
        /// Computes centered FIFA-proportioned (105:68) pitch bounds inside the given canvas size.
        /// </summary>
        public static RectBounds ComputePitchBounds(Size canvasSize)
        {
            const double padX = 34.0;
            const double padY = 26.0;
            double availW = Math.Max(200.0, canvasSize.Width - (padX * 2.0));
            double availH = Math.Max(140.0, canvasSize.Height - (padY * 2.0));

            const double targetAspect = 105.0 / 68.0;
            double pitchW = availW;
            double pitchH = pitchW / targetAspect;
            if (pitchH > availH)
            {
                pitchH = availH;
                pitchW = pitchH * targetAspect;
            }

            double left = Math.Round((canvasSize.Width - pitchW) * 0.5);
            double top = Math.Round((canvasSize.Height - pitchH) * 0.5);
            return new RectBounds(left, top, left + Math.Round(pitchW), top + Math.Round(pitchH));
        }

        /// <summary>
        /// Returns all straight-line pitch markings as Segment2D (reused by both main pitch and Zoom Viewport).
        /// </summary>
        public static List<Segment2D> GetPitchLineSegments(RectBounds p)
        {
            List<Segment2D> segs = new List<Segment2D>();

            double x0 = p.XMin;
            double y0 = p.YMin;
            double x1 = p.XMax;
            double y1 = p.YMax;
            double w = p.Width;
            double h = p.Height;
            double midX = x0 + (w * 0.5);
            double midY = y0 + (h * 0.5);

            // Outer touchlines & goal lines
            segs.Add(new Segment2D(x0, y0, x1, y0));
            segs.Add(new Segment2D(x1, y0, x1, y1));
            segs.Add(new Segment2D(x1, y1, x0, y1));
            segs.Add(new Segment2D(x0, y1, x0, y0));

            // Halfway line
            segs.Add(new Segment2D(midX, y0, midX, y1));

            // 18-yard penalty areas (16.5m deep x 40.32m wide)
            double penDepth = w * (16.5 / 105.0);
            double penHalfH = h * (20.16 / 68.0);
            double penTop = midY - penHalfH;
            double penBot = midY + penHalfH;

            // Left penalty box
            segs.Add(new Segment2D(x0, penTop, x0 + penDepth, penTop));
            segs.Add(new Segment2D(x0 + penDepth, penTop, x0 + penDepth, penBot));
            segs.Add(new Segment2D(x0 + penDepth, penBot, x0, penBot));

            // Right penalty box
            segs.Add(new Segment2D(x1, penTop, x1 - penDepth, penTop));
            segs.Add(new Segment2D(x1 - penDepth, penTop, x1 - penDepth, penBot));
            segs.Add(new Segment2D(x1 - penDepth, penBot, x1, penBot));

            // 6-yard goal areas (5.5m deep x 18.32m wide)
            double sixDepth = w * (5.5 / 105.0);
            double sixHalfH = h * (9.16 / 68.0);
            double sixTop = midY - sixHalfH;
            double sixBot = midY + sixHalfH;

            // Left 6-yard box
            segs.Add(new Segment2D(x0, sixTop, x0 + sixDepth, sixTop));
            segs.Add(new Segment2D(x0 + sixDepth, sixTop, x0 + sixDepth, sixBot));
            segs.Add(new Segment2D(x0 + sixDepth, sixBot, x0, sixBot));

            // Right 6-yard box
            segs.Add(new Segment2D(x1, sixTop, x1 - sixDepth, sixTop));
            segs.Add(new Segment2D(x1 - sixDepth, sixTop, x1 - sixDepth, sixBot));
            segs.Add(new Segment2D(x1 - sixDepth, sixBot, x1, sixBot));

            // Goal frames outside left & right goal lines
            double goalDepth = Math.Max(10.0, w * 0.018);
            double goalHalfH = h * (3.66 / 68.0) * 1.45; // slightly widened for tactical clarity
            double goalTop = midY - goalHalfH;
            double goalBot = midY + goalHalfH;

            // Left goal frame
            segs.Add(new Segment2D(x0, goalTop, x0 - goalDepth, goalTop));
            segs.Add(new Segment2D(x0 - goalDepth, goalTop, x0 - goalDepth, goalBot));
            segs.Add(new Segment2D(x0 - goalDepth, goalBot, x0, goalBot));

            // Right goal frame
            segs.Add(new Segment2D(x1, goalTop, x1 + goalDepth, goalTop));
            segs.Add(new Segment2D(x1 + goalDepth, goalTop, x1 + goalDepth, goalBot));
            segs.Add(new Segment2D(x1 + goalDepth, goalBot, x1, goalBot));

            return segs;
        }

        /// <summary>
        /// Returns all circular/arc pitch markings (center circle, spots, penalty arcs, corner arcs).
        /// </summary>
        public static List<PitchArcSpec> GetPitchArcs(RectBounds p)
        {
            List<PitchArcSpec> arcs = new List<PitchArcSpec>();

            double x0 = p.XMin;
            double y0 = p.YMin;
            double x1 = p.XMax;
            double y1 = p.YMax;
            double w = p.Width;
            double h = p.Height;
            double midX = x0 + (w * 0.5);
            double midY = y0 + (h * 0.5);

            double circleRadius = h * (9.15 / 68.0);
            double penSpotOffset = w * (11.0 / 105.0);
            double penBoxDepth = w * (16.5 / 105.0);
            double cornerRadius = Math.Max(8.0, h * 0.024);

            // Center circle + center spot
            arcs.Add(new PitchArcSpec(new Point2D(midX, midY), circleRadius, 0.0, 360.0, false));
            arcs.Add(new PitchArcSpec(new Point2D(midX, midY), 3.0, 0.0, 360.0, true));

            // Penalty spots
            Point2D leftSpot = new Point2D(x0 + penSpotOffset, midY);
            Point2D rightSpot = new Point2D(x1 - penSpotOffset, midY);
            arcs.Add(new PitchArcSpec(leftSpot, 2.5, 0.0, 360.0, true));
            arcs.Add(new PitchArcSpec(rightSpot, 2.5, 0.0, 360.0, true));

            // Penalty arcs meeting the 18-yard box edges accurately
            double dxToBox = penBoxDepth - penSpotOffset;
            if (circleRadius > dxToBox + 1.0)
            {
                double halfAngleDeg = Math.Acos(dxToBox / circleRadius) * 180.0 / Math.PI;
                // Left arc protrudes to the right (centered at 0 deg)
                arcs.Add(new PitchArcSpec(leftSpot, circleRadius, -halfAngleDeg, halfAngleDeg * 2.0, false));
                // Right arc protrudes to the left (centered at 180 deg)
                arcs.Add(new PitchArcSpec(rightSpot, circleRadius, 180.0 - halfAngleDeg, halfAngleDeg * 2.0, false));
            }

            // Four corner arcs (in screen Y-down atan2 degrees: 0=+X, 90=+Y, 180=-X, 270=-Y)
            arcs.Add(new PitchArcSpec(new Point2D(x0, y0), cornerRadius, 0.0, 90.0, false));
            arcs.Add(new PitchArcSpec(new Point2D(x1, y0), cornerRadius, 90.0, 90.0, false));
            arcs.Add(new PitchArcSpec(new Point2D(x1, y1), cornerRadius, 180.0, 90.0, false));
            arcs.Add(new PitchArcSpec(new Point2D(x0, y1), cornerRadius, 270.0, 90.0, false));

            return arcs;
        }

        /// <summary>
        /// Renders the entire pitch + players + ball into the off-screen PixelBuffer and draws to target Graphics.
        /// </summary>
        public void Render(Graphics targetGraphics, Size canvasSize, RectBounds pitchBounds, TacticsState state)
        {
            if (canvasSize.Width <= 0 || canvasSize.Height <= 0)
            {
                return;
            }

            this.buffer.Resize(canvasSize.Width, canvasSize.Height);
            this.buffer.Clear(ArgbSurround);

            // 1. Alternating subtle turf mow stripes
            DrawTurfStripes(pitchBounds);

            // 2. Pitch line markings via Core.BresenhamLine
            List<Segment2D> lineSegments = GetPitchLineSegments(pitchBounds);
            for (int i = 0; i < lineSegments.Count; i++)
            {
                Segment2D s = lineSegments[i];
                this.buffer.DrawLine(
                    (int)Math.Round(s.Start.X),
                    (int)Math.Round(s.Start.Y),
                    (int)Math.Round(s.End.X),
                    (int)Math.Round(s.End.Y),
                    ArgbWhite,
                    2);
            }

            // 3. Pitch circles, arcs & spots via Core.BresenhamCircle
            List<PitchArcSpec> arcs = GetPitchArcs(pitchBounds);
            for (int i = 0; i < arcs.Count; i++)
            {
                PitchArcSpec a = arcs[i];
                int cx = (int)Math.Round(a.Center.X);
                int cy = (int)Math.Round(a.Center.Y);
                int r = (int)Math.Round(a.Radius);

                if (a.IsFilledSpot)
                {
                    this.buffer.FillCircle(cx, cy, r, ArgbWhite);
                }
                else if (Math.Abs(a.SweepAngleDeg) >= 360.0)
                {
                    this.buffer.DrawCircle(cx, cy, r, ArgbWhite, 2);
                }
                else
                {
                    this.buffer.DrawArc(cx, cy, r, a.StartAngleDeg, a.SweepAngleDeg, ArgbWhite, 2);
                }
            }

            // 4. Player tokens (filled disc + Bresenham circle rim)
            for (int i = 0; i < state.Players.Count; i++)
            {
                PlayerToken p = state.Players[i];
                int px = (int)Math.Round(p.Position.X);
                int py = (int)Math.Round(p.Position.Y);
                int fillArgb = p.IsHome ? ArgbHomeFill : ArgbAwayFill;
                int rimArgb = (i == state.SelectedPlayerIndex) ? ArgbSelectedRing : (p.IsHome ? ArgbHomeRim : ArgbAwayRim);

                this.buffer.FillCircle(px + 2, py + 2, PlayerDrawRadius, ArgbShadow);
                this.buffer.FillCircle(px, py, PlayerDrawRadius, fillArgb);
                this.buffer.DrawCircle(px, py, PlayerDrawRadius, rimArgb, 2);
            }

            // 5. Ball token (white disc + dark Bresenham outline)
            int bx = (int)Math.Round(state.Ball.Position.X);
            int by = (int)Math.Round(state.Ball.Position.Y);
            this.buffer.FillCircle(bx + 1, by + 2, BallDrawRadius, ArgbShadow);
            this.buffer.FillCircle(bx, by, BallDrawRadius, ArgbWhite);
            this.buffer.DrawCircle(bx, by, BallDrawRadius, state.IsBallSelected ? ArgbSelectedRing : ArgbBallOutline, 2);
            this.buffer.FillCircle(bx, by, 2, ArgbBallOutline);

            // 6. Blit pixel buffer to screen in one pass
            this.buffer.CommitToBitmap();
            targetGraphics.DrawImageUnscaled(this.buffer.Bitmap, 0, 0);

            // 7. Draw jersey numbers cleanly centered on each player token
            for (int i = 0; i < state.Players.Count; i++)
            {
                PlayerToken p = state.Players[i];
                RectangleF textRect = new RectangleF(
                    (float)(p.Position.X - PlayerDrawRadius),
                    (float)(p.Position.Y - PlayerDrawRadius),
                    PlayerDrawRadius * 2f,
                    PlayerDrawRadius * 2f);
                targetGraphics.DrawString(p.Number.ToString(), this.jerseyFont, this.whiteBrush, textRect, this.centerFormat);
            }
        }

        private void DrawTurfStripes(RectBounds p)
        {
            const int stripeCount = 10;
            int x0 = (int)Math.Round(p.XMin);
            int y0 = (int)Math.Round(p.YMin);
            int totalW = (int)Math.Round(p.Width);
            int totalH = (int)Math.Round(p.Height);

            for (int i = 0; i < stripeCount; i++)
            {
                int sx = x0 + (i * totalW) / stripeCount;
                int nextX = x0 + ((i + 1) * totalW) / stripeCount;
                int stripeColor = (i % 2 == 0) ? ArgbTurfLight : ArgbTurfDark;
                this.buffer.FillRect(sx, y0, nextX - sx, totalH, stripeColor);
            }
        }

        public void Dispose()
        {
            if (this.buffer != null)
            {
                this.buffer.Dispose();
                this.buffer = null;
            }
            if (this.jerseyFont != null)
            {
                this.jerseyFont.Dispose();
                this.jerseyFont = null;
            }
            if (this.whiteBrush != null)
            {
                this.whiteBrush.Dispose();
                this.whiteBrush = null;
            }
            if (this.centerFormat != null)
            {
                this.centerFormat.Dispose();
                this.centerFormat = null;
            }
        }
    }
}
