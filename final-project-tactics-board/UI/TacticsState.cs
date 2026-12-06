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
    /// Shared tactical board state holding 11v11 players, ball, active tool, and selection.
    /// </summary>
    public class TacticsState
    {
        public const double PlayerHitRadius = 15.0;
        public const double BallHitRadius = 10.0;

        public List<PlayerToken> Players;
        public BallToken Ball;
        public TacticalTool ActiveTool;
        public string ActiveFormation;
        public int SelectedPlayerIndex;
        public bool IsBallSelected;

        public TacticsState()
        {
            this.Players = new List<PlayerToken>();
            this.Ball = new BallToken(new Point2D(0.0, 0.0));
            this.ActiveTool = TacticalTool.DragPlayer;
            this.ActiveFormation = "4-3-3";
            this.SelectedPlayerIndex = -1;
            this.IsBallSelected = false;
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
    }
}
