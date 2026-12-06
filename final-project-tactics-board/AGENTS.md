# AGENTS.md — 2D Football Tactics Board & Play Animator

## Project Overview
- **Project:** 2D Football Tactics Board & Play Animator — Computer Graphics Final Project (*Tugas Akhir Grafika Komputer*), S-1 Teknik Informatika, FMIPA Universitas Padjadjaran.
- **Purpose:** Build an interactive, animated 2D football tactical board whose rendering and geometry pipeline directly applies core Computer Graphics algorithms from the course syllabus: custom rasterization primitives, windowing & clipping, and 2D homogeneous ($3 \times 3$) transformations.

## Strict Target Environment (CRITICAL)
- **Target Platform:** Windows 8 with **only** the built-in **.NET Framework 4.5** toolchain (`%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe`).
- **Compiler & Language:** `csc.exe` supporting **C# 5.0** maximum (`/langversion:5`).
- **UI & Graphics Stack:** Windows Forms (`System.Windows.Forms`) and GDI+ (`System.Drawing`).
- **Zero External Dependencies:** No NuGet packages, no xUnit/NUnit, no `.NET 6/8` SDK-style projects for end-user builds, and no Visual Studio assumptions. Everything must compile offline using only built-in .NET Framework 4.5 assemblies (`System.dll`, `System.Core.dll`, `System.Drawing.dll`, `System.Windows.Forms.dll`).

## Banned Syntax (C# 6+ / Modern .NET — MUST NOT USE)
Every `.cs` file **MUST** compile cleanly with `.NET Framework 4.5 csc.exe` (C# 5.0). Explicitly declare all `using` directives at the top of each file, and **NEVER** use:
- String interpolation (`$"..."`) — use `string.Format(...)` or `+` concatenation.
- Expression-bodied members (`=>` on methods, properties, getters, or constructors) — use block bodies `{ return ...; }`.
- Null-conditional operators (`?.`, `?[]`) or null-coalescing assignment (`??=`) — use explicit `!= null` checks.
- `nameof(...)` — use string literals.
- `ValueTuple` syntax `(int, int)` or `(double X, double Y)` — define explicit `struct` types (`Point2D`, `PixelPoint`, `Segment2D`, `RectBounds`).
- File-scoped namespaces (`namespace Foo;`) — use classic block namespaces `namespace Foo { ... }`.
- `global using` or implicit usings.
- Target-typed `new()`.
- Nullable reference annotations (`string?`, `#nullable enable`).
- Inline `out var` declarations (`int.TryParse(s, out int v)`), auto-property initializers (`= 0;`), binary literals (`0b0001`), digit separators (`1_000`), braceless `using var x = ...;` statements, `record` types, pattern matching (`is Type x`, `switch` expressions), or collection expressions (`[...]`).
- `.NET 6+` WinForms APIs such as `ApplicationConfiguration.Initialize()` or `Application.SetHighDpiMode(...)` — use standard `[STAThread] static void Main()` with `Application.EnableVisualStyles();`, `Application.SetCompatibleTextRenderingDefault(false);`, and `Application.Run(new MainForm());`.

## Architecture & Directory Layout
```text
final-project-tactics-board/
├── AGENTS.md                   # This specification
├── .agents/skills/             # Domain & toolchain skills (csharp5-net45, grafkom-math, tactical-ui)
├── tasks/                      # Phased execution specifications (01..05)
├── Core/                       # Pure C# 5.0 math, rasterization, clipping, and 3x3 homogeneous transforms
├── UI/                         # WinForms GDI+ application & custom pixel-buffer rendering
├── Tests/                      # Zero-dependency standalone console TestRunner.cs
├── build.bat                   # Windows 8 offline build script invoking csc.exe
└── test.bat                    # Windows 8 offline test build & run script invoking csc.exe
```

- **`Core/`:** Pure C# 5.0 logic depending only on `System` and `System.Collections.Generic`. **Zero** `System.Windows.Forms` references (and no `System.Drawing` UI dependencies) so all math, rasterization, clipping, and transformation code is cleanly testable without a Windows display server.
- **`UI/`:** Windows Forms GDI+ application rendering onto an off-screen `Bitmap` pixel buffer (blitted inside `OnPaint` on a `DoubleBuffered = true` panel). **Never** use transient `CreateGraphics()` calls; graphics must survive repaints, resizes, and 30–60 FPS animation ticks without flicker.
- **`Tests/`:** Zero-dependency standalone console application (`Tests/TestRunner.cs`) with lightweight custom `Assert` helpers printing per-test pass/fail lines and returning exit code `0` on full pass and non-zero (`1`) on any failure or unhandled exception.
- **Root Build & Test Scripts:** `build.bat` and `test.bat` located in `final-project-tactics-board/`, invoking `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` (with `Framework64` fallback).

## No Shortcut Drawing Rule (CRITICAL)
All geometric pitch and tactical elements **MUST** be rasterized pixel-by-pixel onto the off-screen `Bitmap` buffer using our custom `Core/` algorithms — **NEVER** call `Graphics.DrawLine` or `Graphics.DrawEllipse` for these elements:
- Full pitch touchlines, goal lines, halfway line, penalty boxes, 6-yard boxes, and goal frames (`BresenhamLine`).
- Center circle, center spot, penalty spots, penalty arcs, corner arcs, player token rings, and ball outline (`BresenhamCircle`).
- Tactical pass arrows (solid), player run arrows (dashed), arrowheads, and player orientation/vision cones (`BresenhamLine` + `BresenhamCircle` + `Transform2D`).
- Magnified clipped lines and arrows inside the **Tactical Zoom Viewport** (`CohenSutherlandClipper` -> `ViewportMapper` -> `BresenhamLine`).

*(GDI+ `Graphics.DrawString` may be used for jersey numbers and HUD text labels, and `FillRectangle` / `Bitmap` buffer plotting for solid pitch turf and filled token interiors where appropriate, while all line/circle primitives strictly go through `Core/` Bresenham rasterizers.)*

## Error Handling & No-Immediate-Exit Safeguard
- **WinForms (`UI/Program.cs`):** Attach `Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)`, `Application.ThreadException`, `AppDomain.CurrentDomain.UnhandledException`, and wrap startup in `try/catch` displaying full `ex.ToString()` in a modal `MessageBox.Show(..., MessageBoxButtons.OK, MessageBoxIcon.Error)`.
- **Console (`Tests/TestRunner.cs`):** Wrap `Main` in `try/catch`, print `ex.ToString()`, return exit code `1`, and pause via `Console.ReadLine()` on non-zero exit when `!noPause && !Console.IsInputRedirected`.
- **Batch Scripts (`build.bat`, `test.bat`):** On error, pause (`if "%NO_PAUSE%"=="0" pause`) before `exit /b 1`, supporting `--no-pause` for non-interactive runs.

## Linux Cloud VM Verification
When developing or verifying inside a Linux cloud VM:
- **With Mono (`mcs` + `mono`):** Compile `Core/` + `Tests/TestRunner.cs` with `mcs -langversion:5 -target:exe ...` and execute via `mono`; compile the WinForms app with `mcs -langversion:5 -target:winexe -r:System.Drawing.dll -r:System.Windows.Forms.dll ...`.
- **With `dotnet` SDK only:** Verify strict C# 5.0 syntax and run `Tests/TestRunner.cs` via a temporary scratch project in `/tmp` configured with `<LangVersion>5</LangVersion>`, `<ImplicitUsings>disable</ImplicitUsings>`, `<Nullable>disable</Nullable>`, and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` (plus `<TargetFramework>net8.0-windows</TargetFramework>`, `<UseWindowsForms>true</UseWindowsForms>`, `<EnableWindowsTargeting>true</EnableWindowsTargeting>` for compile-checking `UI/`). Delete `/tmp` scratch files afterward and **never** commit SDK-style `.csproj` files into `final-project-tactics-board/`.
- Always keep `build.bat` and `test.bat` 100% valid for Windows 8 `csc.exe`.

## Skills & Execution Order
Consult the project skills before implementing each phase:
- `.agents/skills/csharp5-net45/SKILL.md` — C# 5.0 idioms, GDI+ resource safety, and flicker-free animation.
- `.agents/skills/grafkom-math/SKILL.md` — Exact Bresenham, Cohen-Sutherland, Window-to-Viewport, and 3x3 homogeneous matrix formulas.
- `.agents/skills/tactical-ui/SKILL.md` — Color palette, 70/30 layout, sidebar widgets, and interaction flows.

Execute tasks sequentially in `tasks/`:
1. `tasks/01-core-engine.md`
2. `tasks/02-pitch-and-players.md`
3. `tasks/03-play-animator.md`
4. `tasks/04-tactical-zoom-viewport.md`
5. `tasks/05-report-notes.md`
