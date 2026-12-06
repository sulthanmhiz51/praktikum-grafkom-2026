using System;
using System.Collections.Generic;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    public enum TacticalTool
    {
        DragPlayer,
        DrawPass,
        DrawRun,
        SetZoomWindow
    }

    /// <summary>
    /// Represents one player on the 2D pitch (jersey number, team, pitch position, facing angle).
    /// </summary>
    public class PlayerToken
    {
        public int Number;
        public bool IsHome;
        public Point2D Position;
        public double FacingAngleDeg;

        public PlayerToken(int number, bool isHome, Point2D position, double facingAngleDeg)
        {
            this.Number = number;
            this.IsHome = isHome;
            this.Position = position;
            this.FacingAngleDeg = facingAngleDeg;
        }

        public PlayerToken Clone()
        {
            return new PlayerToken(this.Number, this.IsHome, this.Position, this.FacingAngleDeg);
        }
    }

    /// <summary>
    /// Represents the football on the 2D pitch.
    /// </summary>
    public class BallToken
    {
        public Point2D Position;

        public BallToken(Point2D position)
        {
            this.Position = position;
        }

        public BallToken Clone()
        {
            return new BallToken(this.Position);
        }
    }

    /// <summary>
    /// Represents a tactical annotation arrow: IsPass=true (solid gold pass) or IsPass=false (dashed cyan run).
    /// </summary>
    public class TacticalArrow
    {
        public Segment2D Segment;
        public bool IsPass;

        public TacticalArrow(Segment2D segment, bool isPass)
        {
            this.Segment = segment;
            this.IsPass = isPass;
        }

        public TacticalArrow Clone()
        {
            return new TacticalArrow(this.Segment, this.IsPass);
        }
    }

    /// <summary>
    /// Shared tactical board state holding 11v11 players, ball, arrows, vision-cone toggle, active tool, and selection.
    /// </summary>
    public class TacticsState
    {
        public const double PlayerHitRadius = 15.0;
        public const double BallHitRadius = 10.0;

        public List<PlayerToken> Players;
        public BallToken Ball;
        public List<TacticalArrow> Arrows;
        public bool HasPreviewArrow;
        public TacticalArrow PreviewArrow;
        public bool ShowVisionCones;

        public bool HasZoomWindow;
        public RectBounds ZoomWindow;
        public bool HasPreviewZoomWindow;
        public RectBounds PreviewZoomWindow;

        public TacticalTool ActiveTool;
        public string ActiveFormation;
        public int SelectedPlayerIndex;
        public bool IsBallSelected;

        public TacticsState()
        {
            this.Players = new List<PlayerToken>();
            this.Ball = new BallToken(new Point2D(0.0, 0.0));
            this.Arrows = new List<TacticalArrow>();
            this.HasPreviewArrow = false;
            this.PreviewArrow = null;
            this.ShowVisionCones = true;
            this.HasZoomWindow = false;
            this.HasPreviewZoomWindow = false;
            this.ActiveTool = TacticalTool.DragPlayer;
            this.ActiveFormation = "4-3-3";
            this.SelectedPlayerIndex = -1;
            this.IsBallSelected = false;
        }

        public void ResetDefaultZoomWindow(RectBounds pitch)
        {
            double cx = pitch.XMin + (pitch.Width * 0.5);
            double cy = pitch.YMin + (pitch.Height * 0.5);
            double halfW = pitch.Width * 0.22;
            double halfH = pitch.Height * 0.28;
            this.ZoomWindow = new RectBounds(cx - halfW, cy - halfH, cx + halfW, cy + halfH);
            this.HasZoomWindow = true;
            this.HasPreviewZoomWindow = false;
        }

        public bool HitTestBall(Point2D pitchPt)
        {
            double dx = pitchPt.X - this.Ball.Position.X;
            double dy = pitchPt.Y - this.Ball.Position.Y;
            return ((dx * dx) + (dy * dy)) <= (BallHitRadius * BallHitRadius);
        }

        /// <summary>
        /// Returns the index of the closest player within PlayerHitRadius, or -1 if none.
        /// </summary>
        public int HitTestPlayer(Point2D pitchPt)
        {
            double maxDistSq = PlayerHitRadius * PlayerHitRadius;
            int bestIndex = -1;
            double bestDistSq = maxDistSq;

            for (int i = 0; i < this.Players.Count; i++)
            {
                double dx = pitchPt.X - this.Players[i].Position.X;
                double dy = pitchPt.Y - this.Players[i].Position.Y;
                double distSq = (dx * dx) + (dy * dy);
                if (distSq <= bestDistSq)
                {
                    bestDistSq = distSq;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        /// <summary>
        /// Mirrors all players, facing angles, ball, and tactical arrows horizontally across x = pitchCenterX
        /// using the 3x3 homogeneous reflection matrix Transform2D.ReflectionAcrossVerticalLineMatrix.
        /// </summary>
        public void MirrorHorizontally(double pitchCenterX)
        {
            double[,] mirrorMtu = Transform2D.ReflectionAcrossVerticalLineMatrix(pitchCenterX);

            for (int i = 0; i < this.Players.Count; i++)
            {
                PlayerToken p = this.Players[i];
                p.Position = Transform2D.ApplyPoint(p.Position, mirrorMtu);
                p.FacingAngleDeg = NormalizeAngleDeg(180.0 - p.FacingAngleDeg);
            }

            this.Ball.Position = Transform2D.ApplyPoint(this.Ball.Position, mirrorMtu);

            for (int i = 0; i < this.Arrows.Count; i++)
            {
                this.Arrows[i].Segment = Transform2D.ApplySegment(this.Arrows[i].Segment, mirrorMtu);
            }
        }

        public static double NormalizeAngleDeg(double deg)
        {
            double a = deg % 360.0;
            if (a < 0.0)
            {
                a += 360.0;
            }
            return a;
        }
    }
}
