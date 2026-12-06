# Task: Praktikum 3 — Windowing & Clipping

## 1. Objective
Build a C# Windows Forms (.NET Framework 4.5, C# 5.0) application in this directory (`praktikum-3/`) implementing **Window-to-Viewport coordinate mapping** and **Cohen–Sutherland line clipping**, backed by a pure C# 5.0 core module and a zero-dependency standalone console test runner.

## 2. Domain Context & Exact Formulas (From Module)
### A. Window-to-Viewport Transformation
Given Window bounds $(x_{w\min}, y_{w\min}, x_{w\max}, y_{w\max})$ and Viewport bounds $(x_{v\min}, y_{v\min}, x_{v\max}, y_{v\max})$, map world point $(x_w, y_w)$ to viewport point $(x_v, y_v)$:
$$x_v = x_{v\min} + (x_w - x_{w\min}) \cdot \frac{x_{v\max} - x_{v\min}}{x_{w\max} - x_{w\min}}$$
$$y_v = y_{v\min} + (y_w - y_{w\min}) \cdot \frac{y_{v\max} - y_{v\min}}{y_{w\max} - y_{w\min}}$$

- **Module Verification Example:**
  - Window = `(3, 3, 24, 24)`, Viewport = `(2, 2, 8, 8)`, Object = `(3, 3)` $\Rightarrow$ Result = `(2, 2)`.

### B. Cohen–Sutherland Line Clipping (4-Bit Outcode)
Bitmask layout (`TOP | BOTTOM | RIGHT | LEFT`) — use integer/hex constants (do **not** use C# 7 `0b...` binary literals):
- `INSIDE = 0` (`0x0`, bits `0000`)
- `LEFT   = 1` (`0x1`, bits `0001`): $x < x_{\min}$
- `RIGHT  = 2` (`0x2`, bits `0010`): $x > x_{\max}$
- `BOTTOM = 4` (`0x4`, bits `0100`): $y < y_{\min}$ (Cartesian) / $y > y_{\max}$ (screen Y-down — be consistent and document clearly!)
- `TOP    = 8` (`0x8`, bits `1000`): $y > y_{\max}$ (Cartesian) / $y < y_{\min}$ (screen Y-down)

Algorithm loop:
1. Compute `code1 = OutCode(x1, y1)` and `code2 = OutCode(x2, y2)`.
2. If `(code1 | code2) == 0`: trivially accept.
3. If `(code1 & code2) != 0`: trivially reject.
4. Otherwise pick an outside endpoint (`codeOut = code1 != 0 ? code1 : code2`), intersect the line with the corresponding clipping boundary, update that endpoint and its outcode, and repeat.

## 3. UI Layout Requirements (Matching Module Screenshots)
Provide two tabs (or selectable views):

1. **Tab 1 — Latihan ("Menghitung Koordinat Objek pada Viewport"):**
   - Inputs: `Xwmin`, `Ywmin`, `Xwmax`, `Ywmax`, `Xvmin`, `Yvmin`, `Xvmax`, `Yvmax`, `Xw`, `Yw`.
   - Button: `Hitung (Xv, Yv)` displaying the exact calculated viewport coordinates (with validation against zero-width/zero-height windows).

2. **Tab 2 — Tugas Praktikum ("Windowing Dan Clipping"):**
   ```text
   +-------------------------------+   +-------------------------------+
   |            Window             |   |           Viewport            |
   |   [Canvas showing clip rect,  |   |   [Canvas showing viewport    |
   |    original lines & labels]   |   |    rect, clipped lines &      |
   |                               |   |    mapped coordinate labels]  |
   +-------------------------------+   +-------------------------------+
   Koordinat Window: x=..., y=...      Koordinat Viewport: x=..., y=...

   [Kendali Window]                    [Kendali Viewport]
   [Gambar Garis] [Gambar Window]      [Gambar Viewport] [Clear Viewport]
   [Clip]         [Clear Window]
   ```
   - Interactive mouse support:
     - `Gambar Window`: click-and-drag on the Window canvas to define the clipping rectangle.
     - `Gambar Garis`: click-and-drag (or two clicks) on the Window canvas to draw one or more line segments.
     - `Clip`: applies Cohen–Sutherland clipping to all lines against the Window rectangle, maps clipped endpoints to the Viewport rectangle, and renders them on the Viewport canvas with coordinate annotations (in red text, matching the module figure).
     - Live mouse coordinate readout (`MouseMove`) on both canvases.

## 4. Architecture & Verification Requirements
- Put `ViewportMapper`, `CohenSutherlandClipper`, and value types (`Point2D`, `RectBounds`, `ClippedLine` — do **not** use C# 7 ValueTuples) in a pure C# 5.0 `Core/` folder targeting `.NET Framework 4.5` (no `System.Windows.Forms` dependency).
- Use classic MSBuild 4.0 (`ToolsVersion="4.0"`, `v4.5`, `<LangVersion>5</LangVersion>`) `.csproj` files plus `build.bat` and `test.bat` scripts using `csc.exe` (`%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe`) with zero external dependencies.
- Add a zero-dependency standalone C# 5.0 console test runner (`Tests/TestRunner.cs` + `Tests.csproj` + `test.bat`) verifying:
  - The module's `(3,3,24,24)` $\rightarrow$ `(2,2,8,8)` mapping example and boundary/midpoint mappings.
  - Cohen–Sutherland: trivially accepted line, trivially rejected line, single-edge clip, double-edge clip, horizontal/vertical clipped lines.
- Ensure strict C# 5.0 / .NET Framework 4.5 compilation succeeds cleanly and all tests pass (exit code `0`).
