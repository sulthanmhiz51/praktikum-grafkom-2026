# Task: Praktikum 2 — Penggambaran Objek Primitif (Garis & Lingkaran)

## 1. Objective
Build a C# Windows Forms (.NET Framework 4.5, C# 5.0) application in this directory (`praktikum-2/`) that implements **pixel-level rasterization algorithms** for 2D lines and circles from scratch, plus a zero-dependency standalone console test runner verifying the generated integer pixel coordinates.

## 2. Domain Context & Exact Algorithms (From Module)
**Rule:** Do **NOT** use `Graphics.DrawLine` or `Graphics.DrawEllipse` to draw the algorithm outputs. Plot individual integer pixels via `g.FillRectangle(Brushes.Black, x, y, 1, 1)` (or `Bitmap.SetPixel` / scaled pixel grid).

### A. Line Algorithms (Garis)
1. **Algoritma 2.1 — Garis Dasar:**
   - Given $(x_1, y_1)$ and $(x_2, y_2)$:
   - Handle vertical lines ($x_1 == x_2$) safely to avoid division by zero.
   - Compute slope $m = \frac{y_2 - y_1}{x_2 - x_1}$.
   - Iterate $x$ from $x_1$ to $x_2$ (step $+1$ or $-1$ depending on direction), compute $y = y_1 + m(x - x_1)$, plot $(x, \text{round}(y))$.
2. **Algoritma 2.2 — Garis DDA (Digital Differential Analyzer):**
   - $dx = x_2 - x_1$, $dy = y_2 - y_1$
   - $s = \max(|dx|, |dy|)$ (if $s == 0$, plot $(x_1, y_1)$ and return)
   - $\Delta x = dx / s$, $\Delta y = dy / s$
   - Start $x = x_1, y = y_1$; repeat $s$ times: plot $(\text{round}(x), \text{round}(y))$, $x \mathrel{+}= \Delta x$, $y \mathrel{+}= \Delta y$.
3. **Algoritma 2.3 — Garis Bresenham (Full 8-Octant Integer Arithmetic):**
   - $dx = x_2 - x_1$, $dy = y_2 - y_1$
   - If $|dx| \ge |dy|$: $\Delta a = |dx|$, $\Delta b = |dy|$; else: $\Delta a = |dy|$, $\Delta b = |dx|$.
   - Initial decision parameter: $\nabla = 2\Delta b - \Delta a$.
   - Step vectors ($m_1$ axial, $m_2$ diagonal):
     - $m_1$: $(+1, 0)$ if $|dx| \ge |dy|$ and $dx \ge 0$; $(-1, 0)$ if $|dx| \ge |dy|$ and $dx < 0$; $(0, +1)$ if $|dx| < |dy|$ and $dy \ge 0$; $(0, -1)$ if $|dx| < |dy|$ and $dy < 0$. *(Note: corrects the PDF typo on vertical axis sign check.)*
     - $m_2$: $(\text{sign}(dx), \text{sign}(dy))$ where $0 \rightarrow +1$.
   - Loop from $(x_1, y_1)$ until $(x_2, y_2)$:
     - Plot current $(x, y)$.
     - If $\nabla \ge 0$: move by $m_2$, $\nabla = \nabla + 2\Delta b - 2\Delta a$.
     - Else: move by $m_1$, $\nabla = \nabla + 2\Delta b$.

### B. Circle Algorithms (Lingkaran)
4. **Algoritma 2.4 — Lingkaran Dasar:**
   - For $dx = -r$ to $r$:
     - $x = x_c + dx$, $dy = \sqrt{\max(0, r^2 - dx^2)}$
     - Plot $(x, \text{round}(y_c + dy))$ and $(x, \text{round}(y_c - dy))$.
5. **Algoritma 2.5 — Lingkaran Polar:**
   - For $\theta = 0$ to $2\pi$ (e.g., step $1^\circ$ or $1/r$ rad):
     - $x = \text{round}(x_c + r \cos\theta)$, $y = \text{round}(y_c + r \sin\theta)$
     - Plot $(x, y)$.
6. **Algoritma 2.6 & 2.7 — Lingkaran Bresenham (8-Way Symmetry):**
   - Initialize $x = 0$, $y = r$, $d = 3 - 2r$.
   - Helper `Plot8Symmetry(xc, yc, x, y)` plots:
     $(x_c \pm x, y_c \pm y)$ and $(x_c \pm y, y_c \pm x)$.
   - While $x \le y$:
     - Call `Plot8Symmetry(xc, yc, x, y)`.
     - If $d < 0$: $d = d + 4x + 6$.
     - Else: $d = d + 4(x - y) + 10$; $y = y - 1$.
     - $x = x + 1$.

## 3. UI Layout Requirements (Matching Module Screenshots)
Include two tabs (or main form + secondary tab):
- **Main Tab — "Algoritma Penggambaran Objek Primitif" (Tugas 1–7):**
  ```text
  PENGGAMBARAN GARIS
  [X1] [Y1]     +-------------+  +-------------+  +-------------+
  [X2] [Y2]     |    DASAR    |  |     DDA     |  |  Bresenham  |
  [ Gambar ]    +-------------+  +-------------+  +-------------+

  PENGGAMBARAN LINGKARAN
  [Xc] [Yc]     +-------------+  +-------------+  +-------------+
  Radius [R]    |    DASAR    |  |    Polar    |  |  Bresenham  |
  [ Gambar ]    +-------------+  +-------------+  +-------------+
  ```
  - Also include a `Bersihkan` (Clear) button and basic input validation.
- **Secondary Tab — "Latihan: Menggambar Piksel":**
  - Inputs for `X`, `Y`, buttons `Gambarkan Titik`, `Generate` (draws random pixels using `Random`), and `Bersihkan`.

## 4. Architecture & Verification Requirements
- Place all 6 rasterization functions in a pure C# 5.0 `Core/` module (`Core/PrimitiveAlgorithms.cs`, targeting `.NET Framework 4.5` with no `System.Windows.Forms` dependency) returning `List<PixelPoint>` using an explicit `public struct PixelPoint` (`int X`, `int Y`) — do **not** use C# 7 ValueTuples `(int X, int Y)`.
- Use classic MSBuild 4.0 (`ToolsVersion="4.0"`, `v4.5`, `<LangVersion>5</LangVersion>`) `.csproj` files plus `build.bat` and `test.bat` scripts using `csc.exe` (`%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe`) with zero external dependencies.
- Add a zero-dependency standalone C# 5.0 console test runner (`Tests/TestRunner.cs` + `Tests.csproj` + `test.bat`) covering:
  - Line endpoints inclusion, horizontal/vertical lines, positive/negative slopes, all 4 quadrants.
  - Circle symmetry, radius 0 and positive radii, pixel count sanity checks for Dasar, Polar, and Bresenham.
- Ensure strict C# 5.0 / .NET Framework 4.5 compilation succeeds cleanly and all tests pass (exit code `0`).
