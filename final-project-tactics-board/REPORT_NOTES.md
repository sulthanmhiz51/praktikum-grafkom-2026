# Report Notes — 2D Football Tactics Board & Play Animator
**Tugas Akhir Praktikum Grafika Komputer (Edisi 2026)**
Program Studi S-1 Teknik Informatika, FMIPA Universitas Padjadjaran

---

## 1. Executive Overview & System Architecture

**2D Football Tactics Board & Play Animator** is a self-contained, zero-dependency Windows Forms desktop application written in strict **C# 5.0 / .NET Framework 4.5** (built offline with Windows 8's built-in `csc.exe`). Every geometric line, arc, circle, tactical arrow, vision cone, reflection, and magnified viewport projection is computed and rasterized directly from the algorithms taught in *Modul Praktikum Grafika Komputer (Edisi 2026)* — with **zero** calls to `Graphics.DrawLine`, `Graphics.DrawEllipse`, or transient `CreateGraphics()`.

### Layer Separation
| Directory / Script | Responsibility | Dependencies |
|---|---|---|
| `Core/` | Pure math, 8-octant Bresenham Line, 8-way Bresenham Circle/Arc, 4-bit Cohen–Sutherland Clipping, Window-to-Viewport Mapping, and $3 \times 3$ Homogeneous Transformations (`MatrixMath`, `Transform2D`). | `System`, `System.Collections.Generic` only (zero WinForms/GDI+ dependencies) |
| `UI/` | Off-screen `PixelBuffer` (`LockBits` + `Marshal.Copy` cached `Bitmap`), FIFA-proportional `PitchRenderer`, `ZoomViewportRenderer`, `FormationPresets`, `PlayAnimator`, `TacticsState`, `CanvasPanel`, `MainForm`, and `Program`. | `Core/`, `System.Drawing`, `System.Windows.Forms` |
| `Tests/` | Standalone zero-dependency console test suite (`TestRunner.cs`) verifying 16 algorithm & pipeline test suites. | `Core/`, `System`, `System.Collections.Generic` |
| `build.bat` / `test.bat` | Offline Windows 8 build & test scripts invoking `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` (`/langversion:5`) with pause-on-error safeguards. | Built-in `.NET Framework 4.5` only |

### Rendering & Transformation Pipeline
```mermaid
flowchart LR
    A["World Pitch Geometry\n(Lines, Arcs, 11v11, Ball, Arrows)"] --> B["3x3 Homogeneous Transform2D\n(Arbitrary-Center Rotation & Reflection)"]
    B --> C{"Target Surface"}
    C -->|"Main Pitch (~70%)"| D["Core BresenhamLine &\nBresenhamCircle"]
    C -->|"Zoom Viewport (~30%)"| E["4-Bit CohenSutherlandClipper\n(vs. Zoom Window)"]
    E --> F["ViewportMapper\n(Window-to-Viewport Projection)"]
    F --> G["Core BresenhamLine &\nBresenhamCircle"]
    D --> H["Off-Screen PixelBuffer\n(int[] ARGB -> LockBits Bitmap)"]
    G --> H
    H --> I["DoubleBuffered CanvasPanel\nOnPaint -> DrawImageUnscaled"]
```

---

## 2. Course Syllabus Mapping (Modul 1 – Modul 4)

| Course Module | Syllabus Concept | Tactics Board Feature | Implementation (`File :: Symbol`) |
|---|---|---|---|
| **Modul 1: Pemrograman Dasar Grafis (GDI+)** | Persistent `OnPaint` rendering, `DoubleBuffered` surfaces, GDI+ handle/memory safety (`IDisposable`, `using` blocks) | Flicker-free 60 FPS animated pitch & sidebar viewport via cached off-screen `Bitmap` (`LockBits` + `Marshal.Copy`) and `Graphics.Save()`/`Restore()` | `UI/PixelBuffer.cs :: PixelBuffer`, `UI/CanvasPanel.cs :: CanvasPanel`, `UI/MainForm.cs :: Dispose`, `UI/ZoomViewportRenderer.cs :: Render` |
| **Modul 2: Penggambaran Objek Primitif (Garis & Lingkaran)** | **Algoritma 2.3** — Full 8-octant integer Bresenham Line (solid & dashed) | All FIFA-proportioned pitch lines (touchlines, goal lines, halfway line, 18-yard & 6-yard boxes, goal frames), solid gold pass arrows, dashed cyan run arrows, arrowheads, vision cone edges, and `#E49F46` Zoom Window box | `Core/BresenhamLine.cs :: Rasterize`, `Core/BresenhamLine.cs :: RasterizeDashed`, `UI/PixelBuffer.cs :: DrawLine`, `UI/PitchRenderer.cs :: Render` |
| **Modul 2: Penggambaran Objek Primitif (Garis & Lingkaran)** | **Algoritma 2.6 & 2.7** — 8-way symmetry integer Bresenham Circle ($d = 3 - 2r$) + angle-filtered arcs | Center circle, center/penalty spots, penalty arcs meeting 18-yard box edges, 4 corner arcs, 11v11 player token rims, ball outline, and vision cone outer arc caps | `Core/BresenhamCircle.cs :: Rasterize`, `Core/BresenhamCircle.cs :: RasterizeArc`, `UI/PixelBuffer.cs :: DrawCircle` / `DrawArc` |
| **Modul 3: Windowing & Clipping** | **Cohen–Sutherland Line Clipping** (4-bit outcode: `INSIDE=0`, `LEFT=1`, `RIGHT=2`, `BOTTOM=4`, `TOP=8`) | Clips every pitch line segment, subdivided circle/arc chord, vision cone ray, pass/run arrow shaft, and arrowhead barb against the interactive drag-selected Zoom Window | `Core/CohenSutherlandClipper.cs :: ComputeOutCode`, `Core/CohenSutherlandClipper.cs :: Clip`, `UI/ZoomViewportRenderer.cs :: DrawClippedLine` |
| **Modul 3: Windowing & Clipping** | **Window-to-Viewport Linear Mapping** | Projects clipped geometry, mow stripes, players, and ball from `ZoomWindow` into the magnified sidebar **Tactical Zoom Viewport**, and remaps board coordinates proportionally on window resize | `Core/ViewportMapper.cs :: MapPoint`, `Core/ViewportMapper.cs :: MapSegment`, `UI/ZoomViewportRenderer.cs :: Render`, `UI/MainForm.cs :: OnMainPitchResize` |
| **Modul 4: Transformasi 2D (Dasar & Homogen $3 \times 3$ MTU)** | **Algoritma 4.1** — General 3-nested-loop matrix multiplication ($A^* = A \otimes T$, row vectors $[x \; y \; 1]$) | Foundation for all composite $3 \times 3$ homogeneous transformations | `Core/MatrixMath.cs :: Multiply`, `Core/Transform2D.cs :: ApplyPoint` / `ApplyPoints` / `ApplySegment` |
| **Modul 4: Transformasi 2D (Dasar & Homogen $3 \times 3$ MTU)** | **Rotasi terhadap Pusat Sembarang $(c_x, c_y)$**: $T(-c_x,-c_y) \cdot R(\theta) \cdot T(+c_x,+c_y)$ | Rotates tactical arrowhead barbs around each arrow tip and rotates each player's vision cone rays around the player center `(px, py)` (interactive right-click-drag or auto-oriented during playback) | `Core/Transform2D.cs :: RotationAroundPointMatrix`, `UI/PitchRenderer.cs :: GetArrowHeadBarbs`, `UI/PitchRenderer.cs :: GetVisionConeEdges` |
| **Modul 4: Transformasi 2D (Dasar & Homogen $3 \times 3$ MTU)** | **Refleksi Homogen terhadap Garis Vertikal $x = k$**: $T(-k,0) \cdot R_y \cdot T(+k,0)$ (plus horizontal & arbitrary $y = mx + c$) | One-click **Mirror Tactic** reflects all 22 players, facing angles, ball, tactical arrows, and recorded keyframes across the pitch halfway line $x = x_{\text{center}}$ (double-mirror restores original coordinates identically) | `Core/Transform2D.cs :: ReflectionAcrossVerticalLineMatrix`, `UI/TacticsState.cs :: MirrorHorizontally`, `UI/PlayAnimator.cs :: MirrorAllKeyframes` |

---

## 3. Mathematical Foundations Used

1. **Bresenham Line (8-Octant Integer Arithmetic):**
   With $\Delta a = \max(|dx|, |dy|)$, $\Delta b = \min(|dx|, |dy|)$, initial decision $\nabla_0 = 2\Delta b - \Delta a$:
   - If $\nabla \ge 0$: step diagonally by $m_2 = (\text{sign}(dx), \text{sign}(dy))$ and update $\nabla \leftarrow \nabla + 2\Delta b - 2\Delta a$.
   - Else: step axially by $m_1$ along the dominant axis and update $\nabla \leftarrow \nabla + 2\Delta b$.
2. **Bresenham Circle (8-Way Symmetry):**
   Start at $(0, r)$ with $d_0 = 3 - 2r$. While $x \le y$, plot $(x_c \pm x, y_c \pm y)$ and $(x_c \pm y, y_c \pm x)$:
   - If $d < 0$: $d \leftarrow d + 4x + 6$.
   - Else: $d \leftarrow d + 4(x - y) + 10,\; y \leftarrow y - 1$.
   - Increment $x \leftarrow x + 1$.
3. **Window-to-Viewport Projection:**
   $$x_v = x_{v\min} + (x_w - x_{w\min}) \cdot \frac{x_{v\max} - x_{v\min}}{x_{w\max} - x_{w\min}}, \qquad y_v = y_{v\min} + (y_w - y_{w\min}) \cdot \frac{y_{v\max} - y_{v\min}}{y_{w\max} - y_{w\min}}$$
4. **3×3 Homogeneous Transformations (Row-Vector Convention $A^* = A \otimes T$):**
   - Arbitrary-center rotation around $(c_x, c_y)$:
     $$T_{\text{rot},(c_x,c_y)}(\theta) = T_{\text{trans}}(-c_x, -c_y) \cdot T_{\text{rot}}(\theta) \cdot T_{\text{trans}}(+c_x, +c_y)$$
   - Horizontal pitch mirror across halfway line $x = k$:
     $$T_{\text{mirror},x=k} = T_{\text{trans}}(-k, 0) \cdot \begin{bmatrix} -1 & 0 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1 \end{bmatrix} \cdot T_{\text{trans}}(+k, 0)$$

---

## 4. Commented Code Excerpts (Verbatim from Implementation)

### A. 8-Octant Bresenham Line (`Core/BresenhamLine.cs`)
```csharp
// Dominant axis and axial step vector m1
if (absDx >= absDy)
{
    da = absDx;
    db = absDy;
    m1x = dx >= 0 ? 1 : -1;
    m1y = 0;
}
else
{
    da = absDy;
    db = absDx;
    m1x = 0;
    m1y = dy >= 0 ? 1 : -1;
}

// Diagonal step vector m2
int m2x = dx >= 0 ? 1 : -1;
int m2y = dy >= 0 ? 1 : -1;

// Initial decision parameter: nabla = 2*db - da
int decision = (2 * db) - da;
int x = x1;
int y = y1;

for (int i = 0; i <= da; i++)
{
    plot(x, y);
    if (i == da)
    {
        break;
    }

    if (decision >= 0)
    {
        x += m2x;
        y += m2y;
        decision += (2 * db) - (2 * da);
    }
    else
    {
        x += m1x;
        y += m1y;
        decision += 2 * db;
    }
}
```

### B. 8-Way Symmetry Bresenham Circle (`Core/BresenhamCircle.cs`)
```csharp
int x = 0;
int y = radius;
int d = 3 - (2 * radius);

while (x <= y)
{
    Plot8Symmetry(xc, yc, x, y, plot);
    if (d < 0)
    {
        d = d + (4 * x) + 6;
    }
    else
    {
        d = d + 4 * (x - y) + 10;
        y--;
    }
    x++;
}
```

### C. 4-Bit Cohen–Sutherland Clipping & Window-to-Viewport Mapping (`Core/CohenSutherlandClipper.cs` & `Core/ViewportMapper.cs`)
```csharp
// Core/CohenSutherlandClipper.cs (screen Y-down: TOP = y < YMin, BOTTOM = y > YMax)
if ((code1 | code2) == 0)
{
    return new ClippedSegment(true, new Point2D(x1, y1), new Point2D(x2, y2));
}
if ((code1 & code2) != 0)
{
    return new ClippedSegment(false, new Point2D(0.0, 0.0), new Point2D(0.0, 0.0));
}

int codeOut = code1 != 0 ? code1 : code2;
if ((codeOut & TOP) != 0)
{
    x = x1 + ((x2 - x1) * (window.YMin - y1) / (y2 - y1));
    y = window.YMin;
}
else if ((codeOut & BOTTOM) != 0)
{
    x = x1 + ((x2 - x1) * (window.YMax - y1) / (y2 - y1));
    y = window.YMax;
}
else if ((codeOut & RIGHT) != 0)
{
    y = y1 + ((y2 - y1) * (window.XMax - x1) / (x2 - x1));
    x = window.XMax;
}
else if ((codeOut & LEFT) != 0)
{
    y = y1 + ((y2 - y1) * (window.XMin - x1) / (x2 - x1));
    x = window.XMin;
}
```
```csharp
// Core/ViewportMapper.cs
double scaleX = (viewport.XMax - viewport.XMin) / winW;
double scaleY = (viewport.YMax - viewport.YMin) / winH;

double xv = viewport.XMin + ((worldPoint.X - window.XMin) * scaleX);
double yv = viewport.YMin + ((worldPoint.Y - window.YMin) * scaleY);
return new Point2D(xv, yv);
```

### D. General Matrix Multiplication & 3×3 Homogeneous Transforms (`Core/MatrixMath.cs` & `Core/Transform2D.cs`)
```csharp
// Core/MatrixMath.cs (Algoritma 4.1 — 3-nested loop)
double[,] result = new double[rowsA, colsB];
for (int i = 0; i < rowsA; i++)
{
    for (int j = 0; j < colsB; j++)
    {
        double sum = 0.0;
        for (int k = 0; k < colsA; k++)
        {
            sum += a[i, k] * b[k, j];
        }
        result[i, j] = sum;
    }
}
```
```csharp
// Core/Transform2D.cs — Arbitrary-center rotation & vertical-axis Mirror Tactic reflection
public static double[,] RotationAroundPointMatrix(double angleDegrees, bool clockwise, double cx, double cy)
{
    double[,] tToOrigin = TranslationMatrix(-cx, -cy);
    double[,] rot = RotationMatrix(angleDegrees, clockwise);
    double[,] tBack = TranslationMatrix(cx, cy);
    return MatrixMath.Multiply(MatrixMath.Multiply(tToOrigin, rot), tBack);
}

public static double[,] ReflectionAcrossVerticalLineMatrix(double k)
{
    double[,] tToAxis = TranslationMatrix(-k, 0.0);
    double[,] refY = ReflectionYMatrix();
    double[,] tBack = TranslationMatrix(k, 0.0);
    return MatrixMath.Multiply(MatrixMath.Multiply(tToAxis, refY), tBack);
}
```

### E. Off-Screen `PixelBuffer` LockBits Commit & `OnPaint` Blit (`UI/PixelBuffer.cs` & `UI/PitchRenderer.cs`)
```csharp
// UI/PixelBuffer.cs — single LockBits copy per frame (zero unsafe code, zero per-frame Bitmap leak)
public void CommitToBitmap()
{
    if (this.bitmap == null)
    {
        return;
    }

    Rectangle rect = new Rectangle(0, 0, this.width, this.height);
    BitmapData data = this.bitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
    try
    {
        Marshal.Copy(this.pixels, 0, data.Scan0, this.pixels.Length);
    }
    finally
    {
        this.bitmap.UnlockBits(data);
    }
}

// UI/PitchRenderer.cs — persistent Paint pipeline
this.buffer.CommitToBitmap();
targetGraphics.DrawImageUnscaled(this.buffer.Bitmap, 0, 0);
```

---

## 5. Verification Summary (`Tests/TestRunner.cs`)

All **16** standalone unit tests compile with zero warnings under strict C# 5.0 (`LangVersion=5`, warnings-as-errors) and pass with exit code `0`:
1. `MatrixMath_ModuleExample2x2` — Verifies `[[8,7],[6,10]] × [[4,3],[2,1]] = [[46,31],[44,28]]`.
2. `MatrixMath_RectangularAndValidation` — Verifies $(n \times 3) \cdot (3 \times 3)$ batch multiplication & mismatch exceptions.
3. `Transform2D_TranslationAndScaling` — Verifies translation, scaling, batch points, and segments.
4. `Transform2D_OriginRotations` — Verifies CW/CCW 90° and 180° origin rotations.
5. `Transform2D_ArbitraryCenterRotation` — Verifies fixed center invariance and 90° CW/CCW rotation around `(2, 2)`.
6. `Transform2D_ReflectionsAndDoubleReflection` — Verifies X/Y/vertical/horizontal/arbitrary $y = mx + c$ reflections and double-reflection identity.
7. `BresenhamLine_SinglePointHorizontalVertical` — Verifies degenerate, horizontal, and vertical lines in both directions.
8. `BresenhamLine_AllFourQuadrantsAnd8Connected` — Verifies all 8 octants and 8-neighbor continuity.
9. `BresenhamLine_DashedSparsityAndValidation` — Verifies dashed run-arrow pattern and parameter checks.
10. `BresenhamCircle_ZeroNegativeAndPositiveSymmetry` — Verifies $r = 0$, negative-radius exception, cardinal points, 8-way symmetry, and radial tolerance $\le 1.0$.
11. `BresenhamCircle_ArcFilteringAndWrapAround` — Verifies arc angle filtering, $0^\circ / 360^\circ$ wrap-around, and negative sweeps.
12. `CohenSutherland_AllClipCases` — Verifies trivial accept, trivial & corner reject, single-edge, double-edge diagonal, horizontal, and vertical clips.
13. `ViewportMapper_ModuleExampleAndValidation` — Verifies `(3,3,24,24) -> (2,2,8,8)` mapping, midpoint, `MapSegment`, and zero-size window exceptions.
14. `Transform2D_ArrowHeadRotationGeometry` — Verifies exact length and symmetry of rotated arrowhead barbs.
15. `Transform2D_PitchCenterMirrorRoundTrip` — Verifies squad + arrow reflection across pitch halfway line and exact double-mirror restoration.
16. `Pipeline_ClipThenMapViewportBounds` — Verifies end-to-end `CohenSutherlandClipper` → `ViewportMapper` guarantees all projected endpoints remain strictly inside viewport bounds.

---

## 6. Windows 8 Build, Test & Live Demo Guide

### Build & Test Commands (Offline Windows 8 `csc.exe`)
From `final-project-tactics-board\`:
```bat
:: 1. Run all 16 standalone Core unit tests
test.bat

:: 2. Build the WinForms Tactics Board executable
build.bat

:: 3. Launch the application
bin\Release\TacticsBoard.exe
```

### Live Presentation Walkthrough
1. **Formations & Custom Bresenham Pitch:** Switch between `4-3-3`, `4-4-2`, and `3-5-2` in the right sidebar to showcase FIFA-proportioned Bresenham pitch markings and 11v11 tokens.
2. **Interactive Positioning & Vision Cones (`Transform2D` Arbitrary-Center Rotation):** In `Drag Player` mode, left-drag players or the ball; right-drag any player to rotate their vision cone live around the player's center.
3. **Tactical Pass & Run Arrows (`BresenhamLine` + Rotated Arrowheads):** Switch to `Draw Pass (Solid)` (gold) and `Draw Run (Dashed)` (cyan) to draw passing lanes and overlapping runs.
4. **Mirror Tactic (`Transform2D` 3×3 Homogeneous Reflection):** Click `Mirror Tactic` to reflect the entire play across the halfway line, and click again to demonstrate exact round-trip symmetry.
5. **Keyframe Play Animator (60 FPS `Timer`):** Click `+ Add Keyframe`, reposition players/ball for the next phase of play, click `+ Add Keyframe` again (repeat as desired), pick playback speed (`0.5x`–`2.0x`), and click `Play` to watch smooth, flicker-free animation.
6. **Tactical Zoom Viewport (Cohen–Sutherland + `ViewportMapper`):** Click `Set Zoom Window`, drag a box over the penalty area or midfield circle on the main pitch, and observe live clipped and magnified markings, arrows, and moving players in the top-right **Tactical Zoom Viewport** (even during active playback!).
