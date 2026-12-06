using System;
using System.Collections.Generic;
using TacticsBoard.Core;

namespace TacticsBoard.UI
{
    /// <summary>
    /// Preset tactical formations (4-3-3, 4-4-2, 3-5-2) placing 11 Home and 11 Away players
    /// proportionally within the pitch bounds plus the ball at kick-off center.
    /// </summary>
    public static class FormationPresets
    {
        private struct NormalizedSlot
        {
            public int Number;
            public double Fx; // 0.0 (left goal line) .. 0.5 (halfway line)
            public double Fy; // 0.0 (top touchline) .. 1.0 (bottom touchline)

            public NormalizedSlot(int number, double fx, double fy)
            {
                this.Number = number;
                this.Fx = fx;
                this.Fy = fy;
            }
        }

        public static void ApplyFormation(TacticsState state, string formationName, RectBounds pitch)
        {
            NormalizedSlot[] slots = GetHomeSlots(formationName);

            state.Players.Clear();
            state.ActiveFormation = formationName;
            state.SelectedPlayerIndex = -1;
            state.IsBallSelected = false;

            double w = pitch.Width;
            double h = pitch.Height;

            // Home team (left half, facing right = 0 deg)
            for (int i = 0; i < slots.Length; i++)
            {
                double x = pitch.XMin + (slots[i].Fx * w);
                double y = pitch.YMin + (slots[i].Fy * h);
                state.Players.Add(new PlayerToken(slots[i].Number, true, new Point2D(x, y), 0.0));
            }

            // Away team (mirrored into right half, facing left = 180 deg)
            for (int i = 0; i < slots.Length; i++)
            {
                double x = pitch.XMin + ((1.0 - slots[i].Fx) * w);
                double y = pitch.YMin + ((1.0 - slots[i].Fy) * h);
                state.Players.Add(new PlayerToken(slots[i].Number, false, new Point2D(x, y), 180.0));
            }

            // Ball at center spot
            state.Ball = new BallToken(new Point2D(pitch.XMin + (w * 0.5), pitch.YMin + (h * 0.5)));
        }

        private static NormalizedSlot[] GetHomeSlots(string formationName)
        {
            if (formationName == "4-4-2")
            {
                return new NormalizedSlot[]
                {
                    new NormalizedSlot(1,  0.06, 0.50), // GK
                    new NormalizedSlot(2,  0.19, 0.14), // LB
                    new NormalizedSlot(4,  0.17, 0.38), // LCB
                    new NormalizedSlot(5,  0.17, 0.62), // RCB
                    new NormalizedSlot(3,  0.19, 0.86), // RB
                    new NormalizedSlot(11, 0.33, 0.14), // LM
                    new NormalizedSlot(6,  0.31, 0.38), // LCM
                    new NormalizedSlot(8,  0.31, 0.62), // RCM
                    new NormalizedSlot(7,  0.33, 0.86), // RM
                    new NormalizedSlot(9,  0.44, 0.36), // LST
                    new NormalizedSlot(10, 0.44, 0.64)  // RST
                };
            }

            if (formationName == "3-5-2")
            {
                return new NormalizedSlot[]
                {
                    new NormalizedSlot(1,  0.06, 0.50), // GK
                    new NormalizedSlot(4,  0.17, 0.24), // LCB
                    new NormalizedSlot(5,  0.15, 0.50), // CB
                    new NormalizedSlot(3,  0.17, 0.76), // RCB
                    new NormalizedSlot(2,  0.31, 0.10), // LWB
                    new NormalizedSlot(6,  0.29, 0.34), // LCM
                    new NormalizedSlot(8,  0.27, 0.50), // CDM
                    new NormalizedSlot(10, 0.29, 0.66), // RCM
                    new NormalizedSlot(7,  0.31, 0.90), // RWB
                    new NormalizedSlot(9,  0.44, 0.36), // LST
                    new NormalizedSlot(11, 0.44, 0.64)  // RST
                };
            }

            // Default: 4-3-3
            return new NormalizedSlot[]
            {
                new NormalizedSlot(1,  0.06, 0.50), // GK
                new NormalizedSlot(2,  0.18, 0.14), // LB
                new NormalizedSlot(4,  0.16, 0.38), // LCB
                new NormalizedSlot(5,  0.16, 0.62), // RCB
                new NormalizedSlot(3,  0.18, 0.86), // RB
                new NormalizedSlot(6,  0.29, 0.50), // CDM
                new NormalizedSlot(8,  0.33, 0.28), // LCM
                new NormalizedSlot(10, 0.33, 0.72), // RCM
                new NormalizedSlot(11, 0.43, 0.16), // LW
                new NormalizedSlot(9,  0.45, 0.50), // ST
                new NormalizedSlot(7,  0.43, 0.84)  // RW
            };
        }
    }
}
