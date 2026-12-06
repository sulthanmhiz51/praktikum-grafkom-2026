using System;
using System.Collections.Generic;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Immutable snapshot of all 22 player positions/angles and ball position at one step of a play.
    /// </summary>
    public class TacticKeyframe
    {
        public List<PlayerToken> Players;
        public BallToken Ball;

        public TacticKeyframe(TacticsState state)
        {
            this.Players = new List<PlayerToken>(state.Players.Count);
            for (int i = 0; i < state.Players.Count; i++)
            {
                this.Players.Add(state.Players[i].Clone());
            }
            this.Ball = state.Ball.Clone();
        }
    }

    /// <summary>
    /// Keyframe-based play animator that smoothly interpolates player positions, facing angles,
    /// and ball movement across recorded snapshots at 30-60 FPS.
    /// </summary>
    public class PlayAnimator
    {
        private const double BaseSecondsPerSegment = 1.4;

        private List<TacticKeyframe> keyframes;
        private bool isPlaying;
        private double currentTime;
        private double speedMultiplier;

        public int KeyframeCount
        {
            get { return this.keyframes.Count; }
        }

        public bool IsPlaying
        {
            get { return this.isPlaying; }
        }

        public double CurrentTime
        {
            get { return this.currentTime; }
        }

        public double SpeedMultiplier
        {
            get { return this.speedMultiplier; }
            set { this.speedMultiplier = Math.Max(0.1, value); }
        }

        public PlayAnimator()
        {
            this.keyframes = new List<TacticKeyframe>();
            this.isPlaying = false;
            this.currentTime = 0.0;
            this.speedMultiplier = 1.0;
        }

        public void AddKeyframe(TacticsState state)
        {
            this.keyframes.Add(new TacticKeyframe(state));
        }

        public bool Start()
        {
            if (this.keyframes.Count < 2)
            {
                return false;
            }

            if (this.currentTime >= (this.keyframes.Count - 1) - 1e-4)
            {
                this.currentTime = 0.0;
            }

            this.isPlaying = true;
            return true;
        }

        public void Pause()
        {
            this.isPlaying = false;
        }

        public void ResetToFirst(TacticsState state)
        {
            this.isPlaying = false;
            this.currentTime = 0.0;
            if (this.keyframes.Count > 0)
            {
                ApplyKeyframe(this.keyframes[0], state);
            }
        }

        public void ClearKeyframes()
        {
            this.isPlaying = false;
            this.currentTime = 0.0;
            this.keyframes.Clear();
        }

        /// <summary>
        /// Advances playback by deltaSeconds and updates TacticsState in-place.
        /// Returns true if animation is still active, false if it reached the end.
        /// </summary>
        public bool Step(double deltaSeconds, TacticsState state)
        {
            if (!this.isPlaying || this.keyframes.Count < 2)
            {
                this.isPlaying = false;
                return false;
            }

            double maxTime = this.keyframes.Count - 1;
            this.currentTime += (deltaSeconds * this.speedMultiplier) / BaseSecondsPerSegment;

            if (this.currentTime >= maxTime)
            {
                this.currentTime = maxTime;
                ApplyKeyframe(this.keyframes[this.keyframes.Count - 1], state);
                this.isPlaying = false;
                return false;
            }

            int segIndex = (int)Math.Floor(this.currentTime);
            if (segIndex < 0)
            {
                segIndex = 0;
            }
            if (segIndex >= this.keyframes.Count - 1)
            {
                segIndex = this.keyframes.Count - 2;
            }

            double t = this.currentTime - segIndex;
            Interpolate(this.keyframes[segIndex], this.keyframes[segIndex + 1], t, state);
            return true;
        }

        /// <summary>
        /// Mirrors all recorded keyframes horizontally across x = pitchCenterX using 3x3 homogeneous reflection.
        /// </summary>
        public void MirrorAllKeyframes(double pitchCenterX)
        {
            double[,] mirrorMtu = Transform2D.ReflectionAcrossVerticalLineMatrix(pitchCenterX);
            for (int k = 0; k < this.keyframes.Count; k++)
            {
                TacticKeyframe frame = this.keyframes[k];
                for (int i = 0; i < frame.Players.Count; i++)
                {
                    frame.Players[i].Position = Transform2D.ApplyPoint(frame.Players[i].Position, mirrorMtu);
                    frame.Players[i].FacingAngleDeg = TacticsState.NormalizeAngleDeg(180.0 - frame.Players[i].FacingAngleDeg);
                }
                frame.Ball.Position = Transform2D.ApplyPoint(frame.Ball.Position, mirrorMtu);
            }
        }

        /// <summary>
        /// Remaps all recorded keyframes proportionally when the main canvas resizes.
        /// </summary>
        public void RemapAllKeyframes(RectBounds oldBounds, RectBounds newBounds)
        {
            for (int k = 0; k < this.keyframes.Count; k++)
            {
                TacticKeyframe frame = this.keyframes[k];
                for (int i = 0; i < frame.Players.Count; i++)
                {
                    frame.Players[i].Position = ViewportMapper.MapPoint(frame.Players[i].Position, oldBounds, newBounds);
                }
                frame.Ball.Position = ViewportMapper.MapPoint(frame.Ball.Position, oldBounds, newBounds);
            }
        }

        private static void ApplyKeyframe(TacticKeyframe frame, TacticsState state)
        {
            int count = Math.Min(frame.Players.Count, state.Players.Count);
            for (int i = 0; i < count; i++)
            {
                state.Players[i].Position = frame.Players[i].Position;
                state.Players[i].FacingAngleDeg = frame.Players[i].FacingAngleDeg;
            }
            state.Ball.Position = frame.Ball.Position;
        }

        private static void Interpolate(TacticKeyframe a, TacticKeyframe b, double t, TacticsState state)
        {
            int count = Math.Min(state.Players.Count, Math.Min(a.Players.Count, b.Players.Count));
            for (int i = 0; i < count; i++)
            {
                Point2D pa = a.Players[i].Position;
                Point2D pb = b.Players[i].Position;

                double dx = pb.X - pa.X;
                double dy = pb.Y - pa.Y;
                state.Players[i].Position = new Point2D(pa.X + (dx * t), pa.Y + (dy * t));

                // Orient moving players along travel vector; otherwise smoothly interpolate facing angle
                if (((dx * dx) + (dy * dy)) > 4.0)
                {
                    state.Players[i].FacingAngleDeg = TacticsState.NormalizeAngleDeg(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                }
                else
                {
                    state.Players[i].FacingAngleDeg = LerpAngleDeg(a.Players[i].FacingAngleDeg, b.Players[i].FacingAngleDeg, t);
                }
            }

            Point2D ba = a.Ball.Position;
            Point2D bb = b.Ball.Position;
            state.Ball.Position = new Point2D(ba.X + ((bb.X - ba.X) * t), ba.Y + ((bb.Y - ba.Y) * t));
        }

        private static double LerpAngleDeg(double aDeg, double bDeg, double t)
        {
            double diff = ((bDeg - aDeg + 540.0) % 360.0) - 180.0;
            return TacticsState.NormalizeAngleDeg(aDeg + (diff * t));
        }
    }
}
