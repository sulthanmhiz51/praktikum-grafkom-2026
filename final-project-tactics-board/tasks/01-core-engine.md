# Task 01 — Core Computer Graphics Engine & Unit Tests

## Objective
Build the pure C# 5.0 / .NET Framework 4.5 Computer Graphics core library (`Core/`) with zero UI dependencies, implementing all primitive rasterization, windowing/clipping, and 2D homogeneous ($3 \times 3$) transformation algorithms required by the Tactics Board, verified by a zero-dependency standalone console test runner (`Tests/TestRunner.cs` and `test.bat`).

## Prerequisites & Skills
- Read `AGENTS.md`.
- Consult `.agents/skills/csharp5-net45/SKILL.md` for strict C# 5.0 idioms.
- Consult `.agents/skills/grafkom-math/SKILL.md` for exact mathematical formulas and coordinate conventions.

## Requirements
1. **Explicit Value Types (`Core/GeometryTypes.cs`):**
   - `struct PixelPoint` (`int X`, `int Y`, `Equals`, `GetHashCode`, `==`, `!=`, `ToString`).
   - `struct Point2D` (`double X`, `double Y`, `ToString`).
   - `struct Segment2D` (`Point2D Start`, `Point2D End`).
   - `struct RectBounds` (`double XMin`, `double YMin`, `double XMax`, `double YMax`, normalizing constructor, `Width`, `Height`).
   - `struct ClippedSegment` (`bool IsVisible`, `Point2D Start`, `Point2D End`).
   - Strictly **no** `ValueTuple` syntax anywhere.
2. **General Matrix Math (`Core/MatrixMath.cs`):**
   - Implement `MatrixMath.Multiply(double[,] a, double[,] b)` using the 3-nested loop algorithm for general $(n \times m) \cdot (m \times p) \rightarrow (n \times p)$ dimensions.
   - Validate non-null inputs and matching inner dimensions (`a.GetLength(1) == b.GetLength(0)`).
3. **2D Homogeneous $3 \times 3$ Transformations (`Core/Transform2D.cs`):**
   - Row-vector post-multiplication convention: $A^* = A \otimes T$ with $[x \quad y \quad 1]$.
   - Matrix builders:
     - `TranslationMatrix(double tx, double ty)`
     - `ScalingMatrix(double sx, double sy)`
     - `RotationMatrix(double angleDegrees, bool clockwise)` and `RotationMatrixRadians(double angleRadians, bool clockwise)`
     - `RotationAroundPointMatrix(double angleDegrees, bool clockwise, double cx, double cy)` via $T(-c_x,-c_y) \cdot R(\theta) \cdot T(+c_x,+c_y)$
     - `ReflectionXMatrix()`, `ReflectionYMatrix()`
     - `ReflectionAcrossVerticalLineMatrix(double k)` via $T(-k,0) \cdot R_y \cdot T(+k,0)$
     - `ReflectionAcrossHorizontalLineMatrix(double k)` via $T(0,-k) \cdot R_x \cdot T(0,+k)$
     - `ReflectionAcrossLineMatrix(double m, double c)` (5-step composite)
   - Application helpers: `ApplyPoint(Point2D p, double[,] mtu)`, `ApplyPoints(List<Point2D> pts, double[,] mtu)`, and `ApplySegment(Segment2D seg, double[,] mtu)`.
4. **Bresenham Primitive Rasterizers (`Core/BresenhamLine.cs`, `Core/BresenhamCircle.cs`):**
   - `BresenhamLine.Rasterize(int x1, int y1, int x2, int y2)`: full 8-octant integer arithmetic returning `List<PixelPoint>`.
   - `BresenhamLine.RasterizeDashed(int x1, int y1, int x2, int y2, int dashLength, int gapLength)`: dashed integer line rasterizer for player run arrows.
   - `BresenhamCircle.Rasterize(int xc, int yc, int radius)`: 8-way symmetry integer midpoint/Bresenham circle ($d = 3 - 2r$), safely handling `radius == 0` and throwing `ArgumentOutOfRangeException` for `radius < 0`.
   - `BresenhamCircle.RasterizeArc(int xc, int yc, int radius, double startAngleDeg, double sweepAngleDeg)`: filters Bresenham circle pixels by angle range for penalty arcs, corner arcs, and vision cones.
5. **Windowing & Clipping (`Core/CohenSutherlandClipper.cs`, `Core/ViewportMapper.cs`):**
   - `CohenSutherlandClipper`: 4-bit integer outcodes (`INSIDE = 0`, `LEFT = 1`, `RIGHT = 2`, `BOTTOM = 4`, `TOP = 8`, screen Y-down convention documented clearly), `ComputeOutCode`, and `Clip(Segment2D seg, RectBounds window)`.
   - `ViewportMapper`: exact linear mapping `MapPoint(Point2D worldPt, RectBounds window, RectBounds viewport)` and `MapSegment(Segment2D seg, RectBounds window, RectBounds viewport)` with zero-width/zero-height window validation.
6. **Zero-Dependency Standalone Test Runner (`Tests/TestRunner.cs`, `test.bat`):**
   - `Tests/TestRunner.cs` covering:
     - Matrix multiplication (including `[[8,7],[6,10]] * [[4,3],[2,1]] = [[46,31],[44,28]]` and `(n x 3) * (3 x 3)`).
     - Translation, scaling, origin CW/CCW 90°/180° rotations, arbitrary-center rotation, vertical/horizontal/arbitrary-line reflections, and double-reflection identity.
     - Bresenham Line: single point, horizontal, vertical, all 4 quadrants (shallow & steep), 8-connected continuity, dashed line sparsity.
     - Bresenham Circle: `r = 0`, negative radius exception, 4 cardinal points, 8-way symmetry, radial distance tolerance `|dist - r| <= 1.0`, arc filtering.
     - Cohen-Sutherland: trivial accept, trivial reject, corner reject, single-edge clip, double-edge diagonal clip, horizontal/vertical clip.
     - ViewportMapper: module example `(3,3,24,24) -> (2,2,8,8)` mapping `(3,3) -> (2,2)`, max corner, midpoint, and zero-width exception.
   - Includes `try/catch`, exit code `0` on pass / `1` on failure, and interactive wait-on-error (`Console.ReadLine()` when exit code `!= 0 && !noPause && !Console.IsInputRedirected`).
   - `test.bat`: compiles `Core\*.cs` and `Tests\TestRunner.cs` via Windows 8 `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` (`/langversion:5 /target:exe`), runs `bin\Tests\TacticsBoardTests.exe`, and pauses on error (unless `--no-pause` is passed).

## Files to Create / Modify
- Create `Core/GeometryTypes.cs`
- Create `Core/MatrixMath.cs`
- Create `Core/Transform2D.cs`
- Create `Core/BresenhamLine.cs`
- Create `Core/BresenhamCircle.cs`
- Create `Core/CohenSutherlandClipper.cs`
- Create `Core/ViewportMapper.cs`
- Create `Tests/TestRunner.cs`
- Create `test.bat`
- Remove `Core/.gitkeep` and `Tests/.gitkeep` once files are populated (optional).

## Exit Criteria
- Zero `System.Windows.Forms` or `System.Drawing` references inside `Core/`.
- Strict C# 5.0 compilation succeeds with **0 warnings and 0 errors** (verified via `mcs -langversion:5` or `/tmp` `dotnet` build with `<LangVersion>5</LangVersion>`, `<ImplicitUsings>disable</ImplicitUsings>`, `<Nullable>disable</Nullable>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`).
- `Tests/TestRunner.cs` executes cleanly with **100% pass** and exit code `0`.
- `test.bat` has valid Windows 8 `csc.exe` syntax and lists every `Core\` and `Tests\` source file accurately.
