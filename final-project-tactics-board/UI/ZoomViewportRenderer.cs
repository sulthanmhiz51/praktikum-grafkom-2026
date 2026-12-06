using System;
using System.Collections.Generic;
using System.Drawing;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Renders the magnified Tactical Zoom Viewport in the right sidebar by clipping all pitch lines,
    /// circle/arc chords, vision cones, and tactical arrows against the user's Zoom Window via
    /// Core.CohenSutherlandClipper, projecting visible geometry via Core.ViewportMapper, and
    /// rasterizing exclusively via Core.BresenhamLine and Core.BresenhamCircle onto a cached PixelBuffer.
    /// </summary>
    public class ZoomViewportRenderer : IDisposable
    {
        private PixelBuffer buffer;
        private Font jerseyFont;
        private SolidBrush whiteBrush;
        private StringFormat centerFormat;

        public ZoomViewportRenderer()
        {
            this.buffer = new PixelBuffer(312, 190);
            this.jerseyFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.whiteBrush = new SolidBrush(Color.White);
            this.centerFormat = new StringFormat();
            this.centerFormat.Alignment = StringAlignment.Center;
            this.centerFormat.LineAlignment = StringAlignment.Center;
        }

        public void Render(Graphics targetGraphics, Size canvasSize, RectBounds pitchBounds, TacticsState state)
        {
            if (canvasSize.Width <= 8 || canvasSize.Height <= 8)
            {
                return;
            }

            this.buffer.Resize(canvasSize.Width, canvasSize.Height);
            this.buffer.Clear(PitchRenderer.ArgbSurround);

            if (!state.HasZoomWindow || state.ZoomWindow.Width < 1.0 || state.ZoomWindow.Height < 1.0)
            {
                this.buffer.CommitToBitmap();
                targetGraphics.DrawImageUnscaled(this.buffer.Bitmap, 0, 0);
                return;
            }

            RectBounds zoomWin = state.ZoomWindow;
            RectBounds vpBounds = new RectBounds(3.0, 3.0, canvasSize.Width - 4.0, canvasSize.Height - 4.0);

            // 1. Clipped & projected turf mow stripes
            DrawMappedTurfStripes(pitchBounds, zoomWin, vpBounds);

            // 2. Pitch line segments: Cohen-Sutherland clip -> ViewportMapper -> BresenhamLine
            List<Segment2D> pitchLines = PitchRenderer.GetPitchLineSegments(pitchBounds);
            for (int i = 0; i < pitchLines.Count; i++)
            {
                DrawClippedLine(pitchLines[i], zoomWin, vpBounds, PitchRenderer.ArgbWhite, false, 2);
            }

            // 3. Pitch circles, arcs & spots
            double scaleX = vpBounds.Width / zoomWin.Width;
            double scaleY = vpBounds.Height / zoomWin.Height;
            double uniformScale = Math.Min(scaleX, scaleY);

            List<PitchArcSpec> arcs = PitchRenderer.GetPitchArcs(pitchBounds);
            for (int i = 0; i < arcs.Count; i++)
            {
                PitchArcSpec arc = arcs[i];
                if (arc.IsFilledSpot)
                {
                    if (PointInsideWithMargin(arc.Center, zoomWin, arc.Radius))
                    {
                        Point2D mappedSpot = ViewportMapper.MapPoint(arc.Center, zoomWin, vpBounds);
                        int sr = Math.Max(2, Math.Min(8, (int)Math.Round(arc.Radius * uniformScale)));
                        this.buffer.FillCircle((int)Math.Round(mappedSpot.X), (int)Math.Round(mappedSpot.Y), sr, PitchRenderer.ArgbWhite);
                    }
                }
                else
                {
                    List<Segment2D> chords = PitchRenderer.SubdivideArcToChords(arc, 72);
                    for (int c = 0; c < chords.Count; c++)
                    {
                        DrawClippedLine(chords[c], zoomWin, vpBounds, PitchRenderer.ArgbWhite, false, 2);
                    }
                }
            }

            // 4. Clipped player vision cones
            if (state.ShowVisionCones)
            {
                for (int i = 0; i < state.Players.Count; i++)
                {
                    PlayerToken p = state.Players[i];
                    bool isSel = (i == state.SelectedPlayerIndex);
                    int coneColor = isSel ? PitchRenderer.ArgbVisionConeSelected : PitchRenderer.ArgbVisionCone;
                    int thickness = isSel ? 2 : 1;

                    Segment2D[] edges = PitchRenderer.GetVisionConeEdges(
                        p.Position,
                        p.FacingAngleDeg,
                        PitchRenderer.VisionConeLength,
                        PitchRenderer.VisionConeHalfAngleDeg);
                    for (int e = 0; e < edges.Length; e++)
                    {
                        DrawClippedLine(edges[e], zoomWin, vpBounds, coneColor, false, thickness);
                    }

                    PitchArcSpec coneCap = new PitchArcSpec(
                        p.Position,
                        PitchRenderer.VisionConeLength,
                        p.FacingAngleDeg - PitchRenderer.VisionConeHalfAngleDeg,
                        PitchRenderer.VisionConeHalfAngleDeg * 2.0,
                        false);
                    List<Segment2D> capChords = PitchRenderer.SubdivideArcToChords(coneCap, 48);
                    for (int c = 0; c < capChords.Count; c++)
                    {
                        DrawClippedLine(capChords[c], zoomWin, vpBounds, coneColor, false, thickness);
                    }
                }
            }

            // 5. Clipped tactical pass (solid) & run (dashed) arrows + rotated arrowheads
            for (int i = 0; i < state.Arrows.Count; i++)
            {
                DrawClippedArrow(state.Arrows[i], zoomWin, vpBounds);
            }
            if (state.HasPreviewArrow && state.PreviewArrow != null)
            {
                DrawClippedArrow(state.PreviewArrow, zoomWin, vpBounds);
            }

            // 6. Magnified players overlapping zoom window
            int scaledPlayerR = ClampInt((int)Math.Round(PitchRenderer.PlayerDrawRadius * uniformScale), 10, 24);
            List<PlayerToken> visiblePlayers = new List<PlayerToken>();
            List<Point2D> visiblePlayerCenters = new List<Point2D>();

            for (int i = 0; i < state.Players.Count; i++)
            {
                PlayerToken p = state.Players[i];
                if (!PointInsideWithMargin(p.Position, zoomWin, PitchRenderer.PlayerDrawRadius))
                {
                    continue;
                }

                Point2D mapped = ViewportMapper.MapPoint(p.Position, zoomWin, vpBounds);
                int mx = (int)Math.Round(mapped.X);
                int my = (int)Math.Round(mapped.Y);
                int fillArgb = p.IsHome ? PitchRenderer.ArgbHomeFill : PitchRenderer.ArgbAwayFill;
                int rimArgb = (i == state.SelectedPlayerIndex)
                    ? PitchRenderer.ArgbSelectedRing
                    : (p.IsHome ? PitchRenderer.ArgbHomeRim : PitchRenderer.ArgbAwayRim);

                this.buffer.FillCircle(mx + 2, my + 2, scaledPlayerR, PitchRenderer.ArgbShadow);
                this.buffer.FillCircle(mx, my, scaledPlayerR, fillArgb);
                this.buffer.DrawCircle(mx, my, scaledPlayerR, rimArgb, 2);

                visiblePlayers.Add(p);
                visiblePlayerCenters.Add(mapped);
            }

            // 7. Magnified ball if overlapping zoom window
            if (PointInsideWithMargin(state.Ball.Position, zoomWin, PitchRenderer.BallDrawRadius))
            {
                int scaledBallR = ClampInt((int)Math.Round(PitchRenderer.BallDrawRadius * uniformScale), 6, 14);
                Point2D mappedBall = ViewportMapper.MapPoint(state.Ball.Position, zoomWin, vpBounds);
                int bx = (int)Math.Round(mappedBall.X);
                int by = (int)Math.Round(mappedBall.Y);

                this.buffer.FillCircle(bx + 1, by + 2, scaledBallR, PitchRenderer.ArgbShadow);
                this.buffer.FillCircle(bx, by, scaledBallR, PitchRenderer.ArgbWhite);
                this.buffer.DrawCircle(
                    bx,
                    by,
                    scaledBallR,
                    state.IsBallSelected ? PitchRenderer.ArgbSelectedRing : PitchRenderer.ArgbBallOutline,
                    2);
                this.buffer.FillCircle(bx, by, Math.Max(2, scaledBallR / 3), PitchRenderer.ArgbBallOutline);
            }

            // 8. Mask outer 3px margin so magnified edge tokens stay strictly inside viewport border
            int vx0 = (int)Math.Round(vpBounds.XMin);
            int vy0 = (int)Math.Round(vpBounds.YMin);
            int vx1 = (int)Math.Round(vpBounds.XMax);
            int vy1 = (int)Math.Round(vpBounds.YMax);
            this.buffer.FillRect(0, 0, canvasSize.Width, vy0, PitchRenderer.ArgbSurround);
            this.buffer.FillRect(0, vy1 + 1, canvasSize.Width, canvasSize.Height - (vy1 + 1), PitchRenderer.ArgbSurround);
            this.buffer.FillRect(0, 0, vx0, canvasSize.Height, PitchRenderer.ArgbSurround);
            this.buffer.FillRect(vx1 + 1, 0, canvasSize.Width - (vx1 + 1), canvasSize.Height, PitchRenderer.ArgbSurround);

            // 9. Crisp amber viewport frame via BresenhamLine
            DrawViewportBorder(vpBounds, PitchRenderer.ArgbZoomBox);

            // 10. Blit buffer & draw centered jersey numbers inside viewport clip region (zero Region leaks)
            this.buffer.CommitToBitmap();
            targetGraphics.DrawImageUnscaled(this.buffer.Bitmap, 0, 0);

            Rectangle clipRect = new Rectangle(vx0, vy0, Math.Max(1, vx1 - vx0), Math.Max(1, vy1 - vy0));
            System.Drawing.Drawing2D.GraphicsState savedState = targetGraphics.Save();
            try
            {
                targetGraphics.SetClip(clipRect);
                for (int i = 0; i < visiblePlayers.Count; i++)
                {
                    Point2D c = visiblePlayerCenters[i];
                    RectangleF textRect = new RectangleF(
                        (float)(c.X - scaledPlayerR),
                        (float)(c.Y - scaledPlayerR),
                        scaledPlayerR * 2f,
                        scaledPlayerR * 2f);
                    targetGraphics.DrawString(
                        visiblePlayers[i].Number.ToString(),
                        this.jerseyFont,
                        this.whiteBrush,
                        textRect,
                        this.centerFormat);
                }
            }
            finally
            {
                targetGraphics.Restore(savedState);
            }
        }

        private void DrawMappedTurfStripes(RectBounds pitch, RectBounds zoomWin, RectBounds vpBounds)
        {
            const int stripeCount = 10;
            double topY = Math.Max(pitch.YMin, zoomWin.YMin);
            double botY = Math.Min(pitch.YMax, zoomWin.YMax);
            if (botY <= topY)
            {
                return;
            }

            for (int i = 0; i < stripeCount; i++)
            {
                double sx0 = pitch.XMin + ((i * pitch.Width) / stripeCount);
                double sx1 = pitch.XMin + (((i + 1) * pitch.Width) / stripeCount);

                double ix0 = Math.Max(sx0, zoomWin.XMin);
                double ix1 = Math.Min(sx1, zoomWin.XMax);
                if (ix1 <= ix0)
                {
                    continue;
                }

                Point2D tl = ViewportMapper.MapPoint(new Point2D(ix0, topY), zoomWin, vpBounds);
                Point2D br = ViewportMapper.MapPoint(new Point2D(ix1, botY), zoomWin, vpBounds);
                int rx = (int)Math.Floor(tl.X);
                int ry = (int)Math.Floor(tl.Y);
                int rw = Math.Max(1, (int)Math.Ceiling(br.X) - rx);
                int rh = Math.Max(1, (int)Math.Ceiling(br.Y) - ry);

                int stripeColor = (i % 2 == 0) ? PitchRenderer.ArgbTurfLight : PitchRenderer.ArgbTurfDark;
                this.buffer.FillRect(rx, ry, rw, rh, stripeColor);
            }
        }

        private void DrawClippedArrow(TacticalArrow arrow, RectBounds zoomWin, RectBounds vpBounds)
        {
            int color = arrow.IsPass ? PitchRenderer.ArgbPassArrow : PitchRenderer.ArgbRunArrow;
            DrawClippedLine(arrow.Segment, zoomWin, vpBounds, color, !arrow.IsPass, 2);

            Segment2D[] barbs = PitchRenderer.GetArrowHeadBarbs(arrow.Segment, PitchRenderer.ArrowBarbLength);
            for (int i = 0; i < barbs.Length; i++)
            {
                DrawClippedLine(barbs[i], zoomWin, vpBounds, color, false, 2);
            }
        }

        private void DrawClippedLine(Segment2D worldSeg, RectBounds zoomWin, RectBounds vpBounds, int argb, bool dashed, int thickness)
        {
            ClippedSegment clipped = CohenSutherlandClipper.Clip(worldSeg, zoomWin);
            if (!clipped.IsVisible)
            {
                return;
            }

            Segment2D mapped = ViewportMapper.MapSegment(clipped.ToSegment(), zoomWin, vpBounds);
            int x1 = (int)Math.Round(mapped.Start.X);
            int y1 = (int)Math.Round(mapped.Start.Y);
            int x2 = (int)Math.Round(mapped.End.X);
            int y2 = (int)Math.Round(mapped.End.Y);

            if (dashed)
            {
                this.buffer.DrawDashedLine(x1, y1, x2, y2, 8, 5, argb, thickness);
            }
            else
            {
                this.buffer.DrawLine(x1, y1, x2, y2, argb, thickness);
            }
        }

        private void DrawViewportBorder(RectBounds vp, int argb)
        {
            int x0 = (int)Math.Round(vp.XMin);
            int y0 = (int)Math.Round(vp.YMin);
            int x1 = (int)Math.Round(vp.XMax);
            int y1 = (int)Math.Round(vp.YMax);

            this.buffer.DrawLine(x0, y0, x1, y0, argb, 2);
            this.buffer.DrawLine(x1, y0, x1, y1, argb, 2);
            this.buffer.DrawLine(x1, y1, x0, y1, argb, 2);
            this.buffer.DrawLine(x0, y1, x0, y0, argb, 2);
        }

        private static bool PointInsideWithMargin(Point2D p, RectBounds box, double margin)
        {
            return p.X >= (box.XMin - margin) &&
                   p.X <= (box.XMax + margin) &&
                   p.Y >= (box.YMin - margin) &&
                   p.Y <= (box.YMax + margin);
        }

        private static int ClampInt(int val, int min, int max)
        {
            if (val < min)
            {
                return min;
            }
            if (val > max)
            {
                return max;
            }
            return val;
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
