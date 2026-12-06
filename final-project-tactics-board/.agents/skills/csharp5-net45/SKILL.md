---
name: csharp5-net45
description: Strict C# 5.0 and .NET Framework 4.5 idioms, GDI+ handle/memory safety for 30-60 FPS WinForms animation, and flicker-free off-screen Bitmap rendering.
---

# Skill: C# 5.0 & .NET Framework 4.5 WinForms / GDI+ Engineering

Use this skill whenever writing or reviewing C# code inside `final-project-tactics-board/`. All code must compile cleanly offline using Windows 8's built-in `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` with `/langversion:5`.

## 1. Strict C# 5.0 Idioms & Syntax Rules

### Allowed & Required Patterns
- **Explicit `using` directives** at the top of every `.cs` file (`using System;`, `using System.Collections.Generic;`, etc.).
- **Classic block namespaces:**
  ```csharp
  namespace TacticsBoard.Core
  {
      public struct Point2D
      {
          public double X;
          public double Y;

          public Point2D(double x, double y)
          {
              this.X = x;
              this.Y = y;
          }
      }
  }
  ```
- **Explicit value types (never `ValueTuple`):**
  - `public struct PixelPoint` (`int X`, `int Y`, `Equals`, `GetHashCode`, `==`, `!=`, `ToString`)
  - `public struct Point2D` (`double X`, `double Y`, `ToString`)
  - `public struct Segment2D` (`Point2D Start`, `Point2D End`)
  - `public struct RectBounds` (`double XMin`, `double YMin`, `double XMax`, `double YMax`)
  - `public class Matrix` or `public static class MatrixMath` operating on `double[,]`
- **String formatting:** Always use `string.Format("({0:0.##}, {1:0.##})", p.X, p.Y)` or string `+` concatenation. Never use `$"..."`.
- **Null checks:** Always use explicit `if (obj != null)` checks. Never use `?.`, `?[]`, or `??=`.
- **Block bodies on all members:**
  ```csharp
  public double Width
  {
      get { return this.XMax - this.XMin; }
  }
  ```
  Never use `=>` expression-bodied properties, methods, or constructors.
- **`out` variables:** Declare variables before calling `TryParse` or methods with `out` parameters:
  ```csharp
  double val;
  if (double.TryParse(text, out val))
  {
      // use val
  }
  ```
- **Classic `try/catch` and braced `using` blocks:**
  ```csharp
  using (Font f = new Font("Segoe UI", 9f, FontStyle.Bold))
  using (SolidBrush b = new SolidBrush(Color.White))
  {
      g.DrawString("10", f, b, x, y);
  }
  ```
  Never use braceless `using var f = ...;`.
- **Event wiring:** Use classic `new EventHandler(...)`, `new PaintEventHandler(...)`, `new MouseEventHandler(...)`, or standard C# 3+ delegates with explicit parameter handling.
- **Bitwise constants:** Use decimal (`0`, `1`, `2`, `4`, `8`), hex (`0x0`, `0x1`, `0x2`, `0x4`, `0x8`), or bit shifts (`1 << 0`). Never use C# 7 binary literals (`0b0001`).

### Strictly Forbidden Features (C# 6+ / .NET 6+)
| Forbidden | C# 5.0 Replacement |
|---|---|
| `$"x={x}"` | `string.Format("x={0}", x)` |
| `public int A => 1;` | `public int A { get { return 1; } }` |
| `handler?.Invoke(this, e);` | `if (handler != null) { handler(this, e); }` |
| `nameof(x)` | `"x"` |
| `(int X, int Y)` | `PixelPoint` struct |
| `namespace Foo;` | `namespace Foo { ... }` |
| `using var p = new Pen(...);` | `using (Pen p = new Pen(...)) { ... }` |
| `List<int> a = new();` | `List<int> a = new List<int>();` |
| `string? s` | `string s` |
| `ApplicationConfiguration.Initialize();` | `Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);` |

## 2. GDI+ Memory & Handle Safety (30–60 FPS Timer Animation)

Windows enforces a strict per-process GDI handle limit (~10,000 handles). At 60 FPS, leaking even 3 GDI+ objects per frame will crash the application with `OutOfMemoryException` or `ExternalException` in under a minute!

### Mandatory Resource Rules
1. **Dispose every GDI+ object you allocate:** `Pen`, `SolidBrush`, `LinearGradientBrush`, `Font`, `Bitmap`, `Graphics` (from `Graphics.FromImage`), `GraphicsPath`, `Region`, `StringFormat`.
2. **Wrap short-lived GDI+ objects in braced `using` blocks.** Never leave `new SolidBrush(...)` or `new Font(...)` inline inside a method call (e.g., `g.DrawString("A", new Font(...), new SolidBrush(...), ...)` leaks handles every frame!).
3. **Cache long-lived resources on the Form/Renderer and dispose in `Dispose(bool disposing)`:**
   - Reuse persistent off-screen `Bitmap` framebuffers (`mainBuffer`, `zoomBuffer`) across frames instead of allocating a `new Bitmap(w, h)` on every `Timer.Tick`! Only recreate a buffer when the canvas dimensions actually change (and `Dispose()` the old `Bitmap` first).
   - Cache reusable `Font` and `SolidBrush` instances for frequent labels (jersey numbers, HUD text) and dispose them cleanly in `Dispose(bool disposing)`.
4. **Never dispose static system objects** (`Brushes.White`, `Pens.Black`, `SystemFonts.DefaultFont`).
5. **Fast Pixel Plotting for 30–60 FPS:**
   - `Bitmap.SetPixel(x, y, color)` is convenient for small static draws, but can be slow when rasterizing an entire animated pitch + zoom viewport at 30–60 FPS.
   - Prefer a **managed ARGB pixel buffer** (`int[]` or `byte[]`) written by `PixelBuffer.SetPixel(int x, int y, int argb)` with bounds checking (`x >= 0 && x < width && y >= 0 && y < height`), then copied into the cached `Bitmap` in one fast `Bitmap.LockBits` + `Marshal.Copy` + `Bitmap.UnlockBits` call (using `PixelFormat.Format32bppArgb` — zero `unsafe` keyword required!).
   - Always place `Bitmap.UnlockBits(data)` inside a `try { ... } finally { bmp.UnlockBits(data); }` block so the bitmap is never left locked if an exception occurs.

## 3. Flicker-Free Rendering & Animation Loop

- **Double-Buffered Custom Canvas:** Subclass `Panel` (e.g., `CanvasPanel`) and set:
  ```csharp
  public class CanvasPanel : Panel
  {
      public CanvasPanel()
      {
          this.DoubleBuffered = true;
          this.ResizeRedraw = true;
          this.SetStyle(
              ControlStyles.AllPaintingInWmPaint |
              ControlStyles.UserPaint |
              ControlStyles.OptimizedDoubleBuffer,
              true);
          this.UpdateStyles();
      }
  }
  ```
- **Persistent Paint Pipeline:**
  - Never call `CreateGraphics()` from mouse handlers or `Timer.Tick`.
  - Update state in `MouseDown`/`MouseMove`/`MouseUp` or `Timer.Tick`, then call `canvas.Invalidate()`.
  - Inside `OnPaint(PaintEventArgs e)`, render into the cached off-screen `Bitmap` (if dirty or animating) and blit it once with `e.Graphics.DrawImageUnscaled(bufferBitmap, 0, 0)`.
- **Timer Discipline (`System.Windows.Forms.Timer`):**
  - Use `System.Windows.Forms.Timer` (runs on the UI thread — no cross-thread `Invoke` hazards) with interval `16`–`33` ms (~30–60 FPS).
  - Track elapsed delta time using `System.Diagnostics.Stopwatch` so playback speed is smooth and frame-rate independent.
  - Stop and dispose the `Timer` in `Form.Dispose(bool disposing)`.
