# Task 03 — Tactical Arrows, Vision Cones, Mirror Tactic & Keyframe Play Animator

## Objective
Add tactical annotation tools (solid pass arrows, dashed run arrows), player orientation/vision cones transformed via arbitrary-center 3×3 homogeneous rotation, one-click `Mirror Tactic` via homogeneous reflection across the pitch center axis, and smooth `Timer`-driven keyframe playback animation.

## Prerequisites & Skills
- Task 01 (`Core/`) and Task 02 (`UI/` pitch & players) must be completed and compiling cleanly.
- Consult `.agents/skills/grafkom-math/SKILL.md` (arbitrary-center rotation, vertical-axis reflection, dashed Bresenham line).
- Consult `.agents/skills/csharp5-net45/SKILL.md` (zero-leak 30–60 FPS `Timer` animation).
- Consult `.agents/skills/tactical-ui/SKILL.md` (tool modes, colors, playback controls).

## Requirements
1. **Tactical Arrows — Pass (Solid) & Run (Dashed):**
   - Model `TacticalArrow` (`Segment2D Segment`, `bool IsPass` — `true` = solid gold `#F4D03F` pass arrow, `false` = dashed cyan `#5DADE2` run arrow).
   - Wire `Draw Pass` and `Draw Run` sidebar tool buttons: click-and-drag on the Main Pitch Canvas shows a live preview arrow and commits the arrow on `MouseUp` (ignore tiny accidental drags < 8 px).
   - **Rasterization Rule:** Draw the arrow shaft via `BresenhamLine.Rasterize` (solid) or `BresenhamLine.RasterizeDashed` (dashed). Compute the two arrowhead barb segments by rotating a local barb template around the arrow tip using `Transform2D.RotationAroundPointMatrix(...)` (3×3 homogeneous rotation!) and rasterizing both barbs with `BresenhamLine`!
   - Wire `Clear Arrows` button to remove all tactical arrows.
2. **Player Orientation & Vision Cones (Arbitrary-Center `Transform2D` Rotation):**
   - Each `PlayerToken` has a `FacingAngleDeg` (adjustable via right-click-drag on a player in `Drag Player` mode, or automatically oriented along movement direction during playback).
   - Render a subtle tactical vision cone / orientation wedge for selected or active players (with toggleable visibility) by taking two canonical cone-edge rays from the player center `(px, py)` and rotating them around `(px, py)` using `Transform2D.RotationAroundPointMatrix(angle, false, px, py)` + `BresenhamLine` (plus optional arc cap via `BresenhamCircle.RasterizeArc`).
3. **`Mirror Tactic` via Homogeneous Reflection (`Transform2D`):**
   - Clicking `Mirror Tactic` builds a 3×3 homogeneous reflection matrix across the pitch vertical center line $x = x_{\text{center}}$ using `Transform2D.ReflectionAcrossVerticalLineMatrix(pitchCenterX)`:
     - Reflects all 22 player positions, ball position, all recorded keyframe snapshots (optional or current state), and every `TacticalArrow` (`Start` and `End`) through `Transform2D.ApplyPoint` / `Transform2D.ApplySegment`!
     - Mirrors each player's `FacingAngleDeg` horizontally ($\theta' = 180^\circ - \theta$).
   - Verify mathematically that clicking `Mirror Tactic` twice returns every player, ball, and arrow to its exact original coordinates!
4. **Keyframe Play Animator (`UI/PlayAnimator.cs`):**
   - Model `TacticKeyframe` storing deep copies of all 22 player positions + facing angles and the ball position.
   - Sidebar Playback Controls:
     - `Add Keyframe`: appends a snapshot of current positions & angles; updates status readout (`Keyframes: N`).
     - `Play / Pause`: starts/pauses a `System.Windows.Forms.Timer` (`Interval = 16` or `20` ms, ~50–60 FPS) with `Stopwatch`-based delta time so animation speed is smooth and consistent.
     - Linearly interpolates (`Lerp`) player positions, ball position, and shortest-arc facing angles between Keyframe `i` and Keyframe `i + 1`; automatically updates `FacingAngleDeg` toward travel direction when moving.
     - `Reset`: stops playback and restores Keyframe 0 (plus a `Clear Keyframes` button or option to start a new play).
     - Speed control (`0.5x`, `1.0x`, `1.5x`, `2.0x`) scaling elapsed playback time.
   - Ensure `Timer` is stopped and disposed in `MainForm.Dispose(bool disposing)`.
5. **Unit Tests Update (`Tests/TestRunner.cs`):**
   - Add pure `Core/` tests verifying arrowhead rotation geometry and pitch-center `Mirror Tactic` double-reflection round-trip accuracy.

## Files to Create / Modify
- Create `UI/PlayAnimator.cs`
- Modify `UI/TacticsState.cs` (add `TacticalArrow`, `TacticKeyframe`, mirror helper calling `Transform2D`)
- Modify `UI/PitchRenderer.cs` (render pass/run arrows with rotated Bresenham arrowheads and rotated vision cones)
- Modify `UI/MainForm.cs` (wire `Draw Pass`, `Draw Run`, `Mirror Tactic`, `Clear Arrows`, `Add Keyframe`, `Play/Pause`, `Reset`, speed selector, and `Timer` tick)
- Modify `build.bat` (include `UI\PlayAnimator.cs`)
- Modify `Tests/TestRunner.cs` (add arrow-rotation & pitch-mirror verification cases)

## Exit Criteria
- Pass arrows (solid) and run arrows (dashed) with rotated arrowheads render cleanly via `Core.BresenhamLine` + `Core.Transform2D` (zero `Graphics.DrawLine` calls).
- Player vision cones rotate accurately around each player's center `(px, py)` via `Transform2D.RotationAroundPointMatrix`.
- `Mirror Tactic` reflects all players, ball, and arrows across the pitch halfway line via `Transform2D.ReflectionAcrossVerticalLineMatrix`; clicking twice restores original coordinates identically.
- Recording 2+ keyframes and clicking `Play` animates players and ball smoothly at 30–60 FPS with zero flicker and zero GDI handle leaks.
- Strict C# 5.0 build (**0 warnings, 0 errors**) and `Tests/TestRunner.cs` (**100% pass**) succeed.
