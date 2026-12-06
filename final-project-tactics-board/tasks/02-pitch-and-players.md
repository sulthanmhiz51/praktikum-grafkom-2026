# Task 02 — WinForms Shell, Pixel-Buffer Pitch & Draggable 11v11 Players

## Objective
Build the Windows Forms application shell (`UI/`), an off-screen `Bitmap` pixel-buffer renderer using `Core/` Bresenham primitives (zero `Graphics.DrawLine` / `Graphics.DrawEllipse` shortcuts), complete football pitch markings, 11v11 player tokens plus ball, tactical formation presets, mouse drag-and-drop interaction, and `build.bat`.

## Prerequisites & Skills
- Task 01 (`Core/` engine) must be completed and passing all tests.
- Consult `.agents/skills/csharp5-net45/SKILL.md` (GDI+ handle safety, `LockBits` pixel buffer, flicker-free `DoubleBuffered` canvas).
- Consult `.agents/skills/tactical-ui/SKILL.md` (color palette, 70/30 layout, formation presets).

## Requirements
1. **Off-Screen Pixel Buffer (`UI/PixelBuffer.cs`):**
   - Managed `int[]` ARGB buffer + cached `Bitmap` (`PixelFormat.Format32bppArgb`), resized only when dimensions change and disposed properly (`IDisposable`).
   - Fast bounds-checked `SetPixel(int x, int y, int argb)` and `FillRect(...)`, `FillCircle(...)` (using integer scanline / circle-interior fill), plus `DrawLine` / `DrawDashedLine` / `DrawCircle` / `DrawArc` methods that delegate exclusively to `Core.BresenhamLine` and `Core.BresenhamCircle`.
   - `CommitToBitmap()` copying managed `int[]` to `Bitmap` via `LockBits` + `Marshal.Copy` + `try/finally UnlockBits` (no `unsafe` code).
2. **Pitch Geometry & Renderer (`UI/PitchModel.cs`, `UI/PitchRenderer.cs`):**
   - Define logical pitch dimensions (e.g., `840 × 540` pitch area inside canvas padding) and expose pitch line segments (`List<Segment2D>`) and pitch arcs/circles as reusable geometry data so Task 04's Zoom Viewport can clip and project the exact same pitch lines!
   - Render alternating subtle mow stripes (`#1B4D3E` and `#174235`) in the pixel buffer.
   - Rasterize **all pitch markings** in `#FFFFFF` strictly via `BresenhamLine` and `BresenhamCircle` (including arc filtering):
     - Outer touchlines & goal lines
     - Halfway line, center circle, center spot
     - Left & right penalty areas (18-yard boxes), 6-yard goal areas, penalty spots, penalty arcs
     - Four corner arcs
     - Left & right goal frames
3. **11v11 Players, Ball & Formation Presets (`UI/TacticsState.cs`, `UI/FormationPresets.cs`):**
   - `PlayerToken` model: `int Number` (1–11), `bool IsHome`, `Point2D Position`, `double FacingAngleDeg` (default `0°` for Home facing right, `180°` for Away facing left).
   - `BallToken` model: `Point2D Position`.
   - Implement presets for **`4-3-3`**, **`4-4-2`**, and **`3-5-2`** placing Home (left half, `#00205D` fill / `#D4AF37` Bresenham rim) and Away (right half, `#C0392B` fill / `#E49F46` Bresenham rim) cleanly on the pitch, plus centered ball (white fill with dark Bresenham outline).
   - Draw jersey numbers cleanly centered on tokens using cached `Font` / `SolidBrush` in GDI+ after blitting the pixel buffer.
4. **WinForms Shell & Interactive Drag-and-Drop (`UI/MainForm.cs`, `UI/CanvasPanel.cs`, `UI/Program.cs`):**
   - 70% Left Main Pitch Canvas (`CanvasPanel`, `DoubleBuffered = true`), 30% Right Dark Slate (`#1F1F1F`) Sidebar with placeholder containers for Top (Zoom Viewport), Middle (Formations & Tool Modes), and Bottom (Playback Controls).
   - In `Drag Player` mode: mouse `MouseDown` hit-tests players and the ball (squared distance), `MouseMove` clamps dragged token within pitch bounds and calls `Invalidate()`, `MouseUp` releases selection.
   - `UI/Program.cs`: standard .NET 4.5 `[STAThread]` entry point with global `ThreadException` / `UnhandledException` / `try-catch` modal error `MessageBox` safeguard.
5. **Windows 8 Build Script (`build.bat`):**
   - Compiles all `Core\*.cs` and `UI\*.cs` via `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` (`/langversion:5 /target:winexe /out:bin\Release\TacticsBoard.exe`), pausing on error unless `--no-pause` is passed.

## Files to Create / Modify
- Create `UI/PixelBuffer.cs`
- Create `UI/CanvasPanel.cs`
- Create `UI/TacticsState.cs`
- Create `UI/FormationPresets.cs`
- Create `UI/PitchRenderer.cs`
- Create `UI/MainForm.cs`
- Create `UI/Program.cs`
- Create `build.bat`
- Remove `UI/.gitkeep` once files are populated (optional).

## Exit Criteria
- **Zero** `Graphics.DrawLine` or `Graphics.DrawEllipse` calls anywhere in `UI/`.
- All 22 players + ball render cleanly with crisp Bresenham rings, pitch markings, and centered jersey numbers; switching between `4-3-3`, `4-4-2`, and `3-5-2` repositions squads cleanly.
- Drag-and-drop moves any player or ball smoothly without flicker or GDI handle leaks (`IDisposable` + `using` blocks audited).
- Strict C# 5.0 WinForms verification build passes with **0 warnings and 0 errors**; `Tests/TestRunner.cs` continues to pass 100%.
- `build.bat` cleanly lists all `Core\` and `UI\` files for Windows 8 `csc.exe`.
