# Task: Praktikum 3 — Windowing & Clipping

## 1. Objective
Build a C# Windows Forms (.NET 8) application in this directory (`praktikum-3-windowing-clipping/`) implementing **Window-to-Viewport coordinate mapping** and **Cohen–Sutherland line clipping**, backed by a unit-tested core library.

## 2. Domain Context & Exact Formulas (From Module)
### A. Window-to-Viewport Transformation
Given Window bounds $(x_{w\min}, y_{w\min}, x_{w\max}, y_{w\max})$ and Viewport bounds $(x_{v\min}, y_{v\min}, x_{v\max}, y_{v\max})$, map world point $(x_w, y_w)$ to viewport point $(x_v, y_v)$:
$$x_v = x_{v\min} + (x_w - x_{w\min}) \cdot \frac{x_{v\max} - x_{v\min}}{x_{w\max} - x_{w\min}}$$
$$y_v = y_{v\min} + (y_w - y_{w\min}) \cdot \frac{y_{v\max} - y_{v\min}}{y_{w\max} - y_{w\min}}$$

- **Module Verification Example:**
  - Window = `(3, 3, 24, 24)`, Viewport = `(2, 2, 8, 8)`, Object = `(3, 3)` $\Rightarrow$ Result = `(2, 2)`.

### B. Cohen–Sutherland Line Clipping (4-Bit Outcode)
Bitmask layout (`TOP | BOTTOM | RIGHT | LEFT`):
- `INSIDE = 0b0000` (0)
- `LEFT   = 0b0001` (1): $x < x_{\min}$
- `RIGHT  = 0b0010` (2): $x > x_{\max}$
- `BOTTOM = 0b0100` (4): $y < y_{\min}$ (Cartesian) / $y > y_{\max}$ (screen Y-down — be consistent and document clearly!)
- `TOP    = 0b1000` (8): $y > y_{\max}$ (Cartesian) / $y < y_{\min}$ (screen Y-down)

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
- Put `ViewportMapper` and `CohenSutherlandClipper` in a pure `net8.0` library.
- Add an xUnit test project (`WindowingClipping.Tests`) verifying:
  - The module's `(3,3,24,24)` $\rightarrow$ `(2,2,8,8)` mapping example and boundary/midpoint mappings.
  - Cohen–Sutherland: trivially accepted line, trivially rejected line, single-edge clip, double-edge clip, horizontal/vertical clipped lines.
- Ensure `dotnet build` and `dotnet test` pass on Linux.
