# Task: Praktikum 1 — Pemrograman Dasar Grafis dengan C# (GDI+)

## 1. Objective
Build a C# Windows Forms (.NET Framework 4.5, C# 5.0) application in this directory (`praktikum-1/`) demonstrating **GDI+** (`System.Drawing` and `System.Drawing.Drawing2D`) drawing capabilities, covering the exercises (*Latihan*) and both practicum deliverables (*Tugas Praktikum*).

## 2. Domain Context (From Module)
- **Coordinate System:** GDI+ uses a screen coordinate system with origin `(0, 0)` at the **top-left** corner, `(width, 0)` at top-right, `(0, height)` at bottom-left, and `(width, height)` at bottom-right.
- **Core API (`System.Drawing.Graphics`):**
  - `DrawArc`, `DrawBezier`, `DrawBeziers`, `DrawClosedCurve`, `DrawCurve`, `DrawEllipse`, `DrawImage`, `DrawLine`, `DrawPath`, `DrawPie`, `DrawPolygon`, `DrawRectangle`, `DrawString`
  - `FillEllipse`, `FillPath`, `FillPie`, `FillPolygon`, `FillRectangle`, `FillRectangles`, `FillRegion`
- **Baseline Module Example:**
  ```csharp
  Graphics g = CreateGraphics(); // Use e.Graphics in Paint event for persistence
  Pen p = new Pen(Color.Black);
  g.DrawLine(p, 0, 0, 200, 200);
  ```

## 3. Functional Requirements
Create a single clean WinForms application (e.g., using a `TabControl` or mode selector) containing the following views:

1. **Tab 1 — Latihan 1 (Basic Line):**
   - Renders the baseline diagonal line from `(0, 0)` to `(200, 200)` with coordinate labels showing GDI+'s top-left origin.
2. **Tab 2 — Latihan 2 (GDI+ Methods Gallery):**
   - Demonstrates **all 20 GDI+ methods** listed above in a neat, labeled grid (with each method name rendered via `DrawString` under its shape; for `DrawImage`, programmatically generate a small in-memory `Bitmap` so no external image asset is required).
3. **Tab 3 — Tugas 1 (Simple Meaningful Object — 3 to 5 GDI+ Commands):**
   - Draw a recognizable simple object (e.g., a minimalist house, traffic light, or smiley face).
   - **Strict Constraint:** Use **at least 3 and at most 5** GDI+ drawing commands (e.g., `FillRectangle`, `FillPolygon`, `DrawRectangle`, `FillEllipse`). Clearly comment and count each GDI+ command in code.
4. **Tab 4 — Tugas 2 (Complex Meaningful Object — Minimum 10 GDI+ Commands):**
   - Draw a recognizable, cohesive complex scene or object (e.g., a landscape with sky/sun/mountains/house/trees/river/birds, or a detailed vehicle/robot).
   - **Strict Constraint:** Use **at least 10 distinct GDI+ drawing commands** (mixing `Draw*` and `Fill*`, `GraphicsPath`, `DrawBezier`/`DrawCurve`, `DrawArc`, `FillPie`, `DrawPolygon`, `DrawString`, etc.). Clearly comment and number each GDI+ command in code.

## 4. Technical & Quality Requirements
- Use a classic MSBuild 4.0 (`ToolsVersion="4.0"`) `.csproj` targeting `.NET Framework 4.5` (`<TargetFrameworkVersion>v4.5</TargetFrameworkVersion>`, `<LangVersion>5</LangVersion>`) with explicit `<Compile>` and `<Reference>` entries, plus a `build.bat` script that compiles directly with `csc.exe` (`%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe`) with zero external dependencies.
- Strictly use **C# 5.0** syntax and `.NET Framework 4.5` WinForms APIs (explicit `using` directives, classic `Application.EnableVisualStyles()` / `Application.SetCompatibleTextRenderingDefault(false)` entry point, no C# 6+ features such as `$"..."`, `=>` members, `?.`, or braceless `using var`).
- Enable `DoubleBuffered = true` on custom drawing panels to avoid flicker and dispose all `Pen`, `Brush`, `Font`, `GraphicsPath`, and `Region` objects with braced `using (...) { ... }` blocks.
- Keep drawing logic modular (`DrawSimpleObject(Graphics g)`, `DrawComplexObject(Graphics g)`, etc.) so it can be invoked against an off-screen `Bitmap`, and ensure compilation succeeds cleanly with zero warnings/errors under C# 5.0 / .NET 4.5 (`csc.exe` / `msbuild.exe` 4.0).
