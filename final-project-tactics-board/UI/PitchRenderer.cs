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
        public static readonly int ArgbPassArrow = Color.FromArgb(255, 244, 208, 63).ToArgb();    // #F4D03F
        public static readonly int ArgbRunArrow = Color.FromArgb(255, 93, 173, 226).ToArgb();     // #5DADE2
        public static readonly int ArgbVisionCone = Color.FromArgb(255, 182, 158, 72).ToArgb();
        public static readonly int ArgbVisionConeSelected = Color.FromArgb(255, 244, 208, 63).ToArgb();
        public static readonly int ArgbZoomBox = Color.FromArgb(255, 228, 159, 70).ToArgb();      // #E49F46

        public const int PlayerDrawRadius = 13;
        public const int BallDrawRadius = 7;
        public const double ArrowBarbLength = 12.0;
        public const double VisionConeLength = 42.0;
        public const double VisionConeHalfAngleDeg = 25.0;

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
        /// Computes the two arrowhead barb segments by rotating a canonical barb template around the arrow tip
        /// using 3x3 homogeneous rotation (Transform2D.RotationAroundPointMatrix).
        /// </summary>
        public static Segment2D[] GetArrowHeadBarbs(Segment2D shaft, double barbLength)
        {
            double dx = shaft.End.X - shaft.Start.X;
            double dy = shaft.End.Y - shaft.Start.Y;
            if (((dx * dx) + (dy * dy)) < 1e-6)
            {
                return new Segment2D[0];
            }

            double angleDeg = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            Point2D tip = shaft.End;
            Point2D backTemplate = new Point2D(tip.X - barbLength, tip.Y);

            const double barbSpreadDeg = 28.0;
            double[,] rotLeft = Transform2D.RotationAroundPointMatrix(angleDeg + barbSpreadDeg, false, tip.X, tip.Y);
            double[,] rotRight = Transform2D.RotationAroundPointMatrix(angleDeg - barbSpreadDeg, false, tip.X, tip.Y);

            Point2D leftEnd = Transform2D.ApplyPoint(backTemplate, rotLeft);
            Point2D rightEnd = Transform2D.ApplyPoint(backTemplate, rotRight);

            return new Segment2D[]
            {
                new Segment2D(tip, leftEnd),
                new Segment2D(tip, rightEnd)
            };
        }

        /// <summary>
        /// Computes the two boundary rays of a player's vision cone rotated around (center.X, center.Y)
        /// using 3x3 homogeneous rotation (Transform2D.RotationAroundPointMatrix).
        /// </summary>
        public static Segment2D[] GetVisionConeEdges(Point2D center, double facingAngleDeg, double coneLength, double halfAngleDeg)
        {
            Point2D forwardTemplate = new Point2D(center.X + coneLength, center.Y);
            double[,] rotLeft = Transform2D.RotationAroundPointMatrix(facingAngleDeg - halfAngleDeg, false, center.X, center.Y);
            double[,] rotRight = Transform2D.RotationAroundPointMatrix(facingAngleDeg + halfAngleDeg, false, center.X, center.Y);

            Point2D leftTip = Transform2D.ApplyPoint(forwardTemplate, rotLeft);
            Point2D rightTip = Transform2D.ApplyPoint(forwardTemplate, rotRight);

            return new Segment2D[]
            {
                new Segment2D(center, leftTip),
                new Segment2D(center, rightTip)
            };
        }

        /// <summary>
        /// Renders the entire pitch + vision cones + tactical arrows + players + ball into the off-screen PixelBuffer
        /// and blits the result to targetGraphics.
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

            // 4. Player orientation / vision cones via Transform2D arbitrary-center rotation + Bresenham
            if (state.ShowVisionCones)
            {
                for (int i = 0; i < state.Players.Count; i++)
                {
                    bool isSelected = (i == state.SelectedPlayerIndex);
                    DrawVisionCone(state.Players[i], isSelected);
                }
            }

            // 5. Tactical arrows (solid gold pass / dashed cyan run) + rotated Bresenham arrowheads
            for (int i = 0; i < state.Arrows.Count; i++)
            {
                DrawTacticalArrow(state.Arrows[i]);
            }
            if (state.HasPreviewArrow && state.PreviewArrow != null)
            {
                DrawTacticalArrow(state.PreviewArrow);
            }

            // 6. Player tokens (filled disc + Bresenham circle rim)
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

            // 7. Ball token (white disc + dark Bresenham outline)
            int bx = (int)Math.Round(state.Ball.Position.X);
            int by = (int)Math.Round(state.Ball.Position.Y);
            this.buffer.FillCircle(bx + 1, by + 2, BallDrawRadius, ArgbShadow);
            this.buffer.FillCircle(bx, by, BallDrawRadius, ArgbWhite);
            this.buffer.DrawCircle(bx, by, BallDrawRadius, state.IsBallSelected ? ArgbSelectedRing : ArgbBallOutline, 2);
            this.buffer.FillCircle(bx, by, 2, ArgbBallOutline);

            // 8. Active & preview Tactical Zoom Window boxes (#E49F46 via BresenhamLine)
            if (state.HasZoomWindow && state.ZoomWindow.Width >= 2.0 && state.ZoomWindow.Height >= 2.0)
            {
                DrawZoomRect(state.ZoomWindow, ArgbZoomBox, false);
            }
            if (state.HasPreviewZoomWindow && state.PreviewZoomWindow.Width >= 2.0 && state.PreviewZoomWindow.Height >= 2.0)
            {
                DrawZoomRect(state.PreviewZoomWindow, ArgbZoomBox, true);
            }

            // 9. Blit pixel buffer to screen in one pass
            this.buffer.CommitToBitmap();
            targetGraphics.DrawImageUnscaled(this.buffer.Bitmap, 0, 0);

            // 10. Draw jersey numbers cleanly centered on each player token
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

        /// <summary>
        /// Subdivides a circular or arc PitchArcSpec into short Segment2D chords so the Zoom Viewport
        /// can clip curved pitch markings accurately via Core.CohenSutherlandClipper + Core.ViewportMapper.
        /// </summary>
        public static List<Segment2D> SubdivideArcToChords(PitchArcSpec arc, int segmentsPerFullCircle)
        {
            List<Segment2D> chords = new List<Segment2D>();
            if (arc.Radius <= 0.0 || Math.Abs(arc.SweepAngleDeg) < 1e-6)
            {
                return chords;
            }

            int steps = Math.Max(6, (int)Math.Ceiling(segmentsPerFullCircle * (Math.Abs(arc.SweepAngleDeg) / 360.0)));
            double startRad = arc.StartAngleDeg * Math.PI / 180.0;
            double sweepRad = arc.SweepAngleDeg * Math.PI / 180.0;

            Point2D prev = new Point2D(
                arc.Center.X + (arc.Radius * Math.Cos(startRad)),
                arc.Center.Y + (arc.Radius * Math.Sin(startRad)));

            for (int i = 1; i <= steps; i++)
            {
                double t = (double)i / (double)steps;
                double ang = startRad + (sweepRad * t);
                Point2D curr = new Point2D(
                    arc.Center.X + (arc.Radius * Math.Cos(ang)),
                    arc.Center.Y + (arc.Radius * Math.Sin(ang)));
                chords.Add(new Segment2D(prev, curr));
                prev = curr;
            }

            return chords;
        }

        private void DrawZoomRect(RectBounds box, int argb, bool dashed)
        {
            int x0 = (int)Math.Round(box.XMin);
            int y0 = (int)Math.Round(box.YMin);
            int x1 = (int)Math.Round(box.XMax);
            int y1 = (int)Math.Round(box.YMax);

            if (dashed)
            {
                this.buffer.DrawDashedLine(x0, y0, x1, y0, 6, 4, argb, 2);
                this.buffer.DrawDashedLine(x1, y0, x1, y1, 6, 4, argb, 2);
                this.buffer.DrawDashedLine(x1, y1, x0, y1, 6, 4, argb, 2);
                this.buffer.DrawDashedLine(x0, y1, x0, y0, 6, 4, argb, 2);
            }
            else
            {
                this.buffer.DrawLine(x0, y0, x1, y0, argb, 2);
                this.buffer.DrawLine(x1, y0, x1, y1, argb, 2);
                this.buffer.DrawLine(x1, y1, x0, y1, argb, 2);
                this.buffer.DrawLine(x0, y1, x0, y0, argb, 2);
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

        private void DrawVisionCone(PlayerToken player, bool isSelected)
        {
            int color = isSelected ? ArgbVisionConeSelected : ArgbVisionCone;
            int thickness = isSelected ? 2 : 1;
            Segment2D[] edges = GetVisionConeEdges(
                player.Position,
                player.FacingAngleDeg,
                VisionConeLength,
                VisionConeHalfAngleDeg);

            for (int i = 0; i < edges.Length; i++)
            {
                this.buffer.DrawLine(
                    (int)Math.Round(edges[i].Start.X),
                    (int)Math.Round(edges[i].Start.Y),
                    (int)Math.Round(edges[i].End.X),
                    (int)Math.Round(edges[i].End.Y),
                    color,
                    thickness);
            }

            this.buffer.DrawArc(
                (int)Math.Round(player.Position.X),
                (int)Math.Round(player.Position.Y),
                (int)Math.Round(VisionConeLength),
                player.FacingAngleDeg - VisionConeHalfAngleDeg,
                VisionConeHalfAngleDeg * 2.0,
                color,
                thickness);
        }

        private void DrawTacticalArrow(TacticalArrow arrow)
        {
            Segment2D seg = arrow.Segment;
            int x1 = (int)Math.Round(seg.Start.X);
            int y1 = (int)Math.Round(seg.Start.Y);
            int x2 = (int)Math.Round(seg.End.X);
            int y2 = (int)Math.Round(seg.End.Y);
            int color = arrow.IsPass ? ArgbPassArrow : ArgbRunArrow;

            if (arrow.IsPass)
            {
                this.buffer.DrawLine(x1, y1, x2, y2, color, 2);
            }
            else
            {
                this.buffer.DrawDashedLine(x1, y1, x2, y2, 7, 5, color, 2);
            }

            Segment2D[] barbs = GetArrowHeadBarbs(seg, ArrowBarbLength);
            for (int i = 0; i < barbs.Length; i++)
            {
                this.buffer.DrawLine(
                    (int)Math.Round(barbs[i].Start.X),
                    (int)Math.Round(barbs[i].Start.Y),
                    (int)Math.Round(barbs[i].End.X),
                    (int)Math.Round(barbs[i].End.Y),
                    color,
                    2);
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
