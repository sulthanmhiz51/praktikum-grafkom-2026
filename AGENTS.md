# AGENTS.md — Grafika Komputer 2026 (C# Windows Forms / GDI+ — .NET Framework 4.5)

## Project Overview
This repository implements the 4 core practicum modules from **Modul Praktikum Grafika Komputer (Edisi 2026)** by Dr. Setiawan Hadi, M.Sc.CS. (S-1 Teknik Informatika, FMIPA Universitas Padjadjaran).

Each practicum task lives in its own dedicated directory with a self-contained `TASK.md` specification:
- `praktikum-1/TASK.md` — Basic Graphics Programming with C# GDI+
- `praktikum-2/TASK.md` — 2D Primitive Drawing Algorithms (Line & Circle)
- `praktikum-3/TASK.md` — Windowing & Clipping (Viewport Mapping & Cohen-Sutherland)
- `praktikum-4/TASK.md` — 2D Basic & Homogeneous (3x3) Transformations

## Environment & Build Rules (CRITICAL — Windows 8 / .NET 4.5 `csc` & MSBuild 4.0)
- **Target Machine & Toolchain:** Windows 8 with **only** the built-in .NET Framework 4.5 toolchain (`C:\Windows\Microsoft.NET\Framework\v4.0.30319\`):
  - **Compiler:** `csc.exe` (.NET Framework 4.5, supports up to **C# 5.0** only)
  - **Build Engine:** `msbuild.exe` (`4.0.30319`, `ToolsVersion="4.0"`)
  - **Framework & Libraries:** `.NET Framework 4.5` (`v4.5`), Windows Forms (`System.Windows.Forms`), GDI+ (`System.Drawing`, `System.Drawing.Drawing2D`)
  - **No Modern SDK / No NuGet / No Visual Studio Assumed:** Do **NOT** use `.NET 6/8` SDK-style projects (`<Project Sdk="Microsoft.NET.Sdk">`), `dotnet` CLI commands for end-user builds, or external NuGet packages (no xUnit, NUnit, etc.). Every project must build completely offline using only built-in .NET Framework 4.5 assemblies.

- **Classic MSBuild 4.0 `.csproj` Requirement:**
  Every `.csproj` **MUST** use the legacy MSBuild `ToolsVersion="4.0"` XML format with explicit `<Compile Include="..." />` and `<Reference Include="..." />` items (no implicit globbing, no `<ImplicitUsings>`, no `<Nullable>`, no `<EnableWindowsTargeting>`):
  ```xml
  <?xml version="1.0" encoding="utf-8"?>
  <Project ToolsVersion="4.0" DefaultTargets="Build" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
    <PropertyGroup>
      <Configuration Condition=" '$(Configuration)' == '' ">Release</Configuration>
      <Platform Condition=" '$(Platform)' == '' ">AnyCPU</Platform>
      <OutputType>WinExe</OutputType>
      <RootNamespace>Praktikum1</RootNamespace>
      <AssemblyName>Praktikum1</AssemblyName>
      <TargetFrameworkVersion>v4.5</TargetFrameworkVersion>
      <OutputPath>bin\$(Configuration)\</OutputPath>
      <LangVersion>5</LangVersion>
    </PropertyGroup>
    <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
      <DebugSymbols>true</DebugSymbols>
      <DebugType>full</DebugType>
      <Optimize>false</Optimize>
      <DefineConstants>DEBUG;TRACE</DefineConstants>
      <WarningLevel>4</WarningLevel>
    </PropertyGroup>
    <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
      <DebugType>pdbonly</DebugType>
      <Optimize>true</Optimize>
      <DefineConstants>TRACE</DefineConstants>
      <WarningLevel>4</WarningLevel>
    </PropertyGroup>
    <ItemGroup>
      <Reference Include="System" />
      <Reference Include="System.Core" />
      <Reference Include="System.Drawing" />
      <Reference Include="System.Windows.Forms" />
    </ItemGroup>
    <ItemGroup>
      <Compile Include="Program.cs" />
      <Compile Include="MainForm.cs" />
    </ItemGroup>
    <Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />
  </Project>
  ```
  - Also include a `build.bat` in each practicum directory that invokes `%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe` directly (e.g., `csc /nologo /target:winexe /out:bin\PraktikumX.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll ...`) so building works cleanly on Windows 8 even if the .NET 4.5 Reference Assemblies Targeting Pack is not installed for `msbuild.exe`. (When using `msbuild.exe` without the Targeting Pack, `/p:FrameworkPathOverride="%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"` also resolves framework assemblies cleanly.)

- **Strict C# 5.0 & .NET Framework 4.5 Compatibility Rules (CRITICAL):**
  Because `csc.exe` from .NET 4.5 only supports **C# 5.0**, every `.cs` file **MUST** avoid all C# 6+ and .NET Core/6/8 features:
  - Explicitly declare all `using` directives at the top of every file (no implicit usings).
  - **Do NOT use:**
    - String interpolation (`$"..."`) — use `string.Format(...)` or `+` concatenation.
    - Expression-bodied members (`=>` on methods, properties, or constructors) — use block bodies `{ return ...; }`.
    - Null-conditional operators (`?.`, `?[]`) or null-coalescing assignment (`??=`) — use explicit `!= null` checks.
    - `nameof(...)` — use string literals.
    - Auto-property initializers (`public int X { get; set; } = 0;`) or getter-only auto-properties without a setter — initialize in constructors.
    - Inline `out var` declarations (`int.TryParse(s, out int v)`) — declare variables beforehand.
    - ValueTuples (`(int X, int Y)`) — define explicit `struct` or `class` types (e.g., `PixelPoint`, `Point2D`).
    - Binary literals (`0b0001`) or digit separators (`1_000`) — use decimal, hex (`0x01`), or bit shifts (`1 << 0`).
    - Braceless `using var x = ...;` declarations — always use braced `using (Type x = ...) { ... }` blocks.
    - Pattern matching (`is Type x`, `switch` expressions), `record` types, target-typed `new()`, collection expressions (`[...]`), file-scoped namespaces (`namespace Foo;`), or nullable reference annotations (`string?`, `#nullable enable`).
  - **WinForms Entry Point (.NET 4.5):** Use standard `[STAThread] static void Main()` with `Application.EnableVisualStyles();`, `Application.SetCompatibleTextRenderingDefault(false);`, and `Application.Run(new MainForm());`. Do **NOT** use .NET 6+ APIs such as `ApplicationConfiguration.Initialize()` or `Application.SetHighDpiMode(...)`.

- **Testable Architecture (Zero-Dependency Self-Contained Test Runner):**
  - Separate all pure math, rasterization, clipping, and matrix algorithms into pure C# 5.0 source files under `Core/` (depending only on `System` / `System.Collections.Generic`, with no `System.Windows.Forms` dependency).
  - Write unit tests as a standalone, zero-dependency C# 5.0 console application (`Tests/TestRunner.cs` with a classic MSBuild 4.0 `Tests.csproj` and `test.bat` using `csc.exe`) containing lightweight `Assert` helpers that print pass/fail results and return exit code `0` on success or `1` on failure.

- **Verification on Windows 8 & Linux Agent VMs:**
  - **Windows 8:** Build via `build.bat` (or `msbuild <Project>.csproj`), and run tests via `test.bat` (or `msbuild Tests.csproj` and execute the test `.exe`).
  - **Linux Agent VMs (e.g., Jules):**
    - If Mono (`mcs`/`mono`) is available, compile with `mcs -langversion:5 ...` and execute the test `.exe` with `mono`.
    - If only the `dotnet` SDK is available on Linux, verify strict C# 5.0 syntax (`<LangVersion>5</LangVersion>`, `<ImplicitUsings>disable</ImplicitUsings>`, `<Nullable>disable</Nullable>`) and run the console test runner via a temporary scratch project outside tracked files (e.g., in `/tmp`), without committing any SDK-style `.csproj` or `.NET 8` targets into the repository.

- **Error Handling & No-Immediate-Exit Rule (CRITICAL):**
  Every executable and script **MUST** wait for user acknowledgment when an error occurs so the window never flashes and closes before the user can see what went wrong:
  - **WinForms GUI Executables (`Program.cs`):**
    - Call `Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);`, attach handlers to `Application.ThreadException` and `AppDomain.CurrentDomain.UnhandledException`, and wrap startup (`Application.EnableVisualStyles()`, `Application.SetCompatibleTextRenderingDefault(false)`, `Application.Run(new MainForm())`) in `try { ... } catch (Exception ex)`.
    - Display the full error message and stack trace (`ex.ToString()`) in a modal `MessageBox.Show(..., MessageBoxButtons.OK, MessageBoxIcon.Error)` so the process blocks until the user reads the error and clicks OK.
  - **Console Executables (e.g., `Tests/TestRunner.cs`):**
    - Wrap `Main(string[] args)` in `try { ... } catch (Exception ex)` to print `ex.ToString()` and set exit code `1`.
    - On any unhandled exception or failed test run (exit code `!= 0`), prompt `"Press Enter to exit..."` and call `Console.ReadLine()` before returning — guarded by `if (!noPause && !Console.IsInputRedirected)` (where `--no-pause` is an optional CLI flag) so interactive Windows 8 runs stay open on error while non-interactive automated/CI runs never hang.
  - **Batch Scripts (`build.bat`, `test.bat`):**
    - On any error (`csc.exe` not found, compile failure, or test failure), print the error and run `if /i not "%~1"=="--no-pause" pause` before `exit /b 1` so double-clicking a `.bat` file on Windows 8 keeps the console window open to show the error output.

- **Persistent GDI+ Rendering:** Prefer drawing inside `Paint` event handlers (using `e.Graphics`) or rendering onto a `Bitmap` assigned to a `PictureBox.Image` rather than transient `CreateGraphics()` calls, so graphics survive window repaints/resizes.

## Coding & Documentation Conventions
- **Keep It Simple (Tugas Only):** Focus on implementing the *Tugas Praktikum* deliverables cleanly and simply — skip *Latihan* (practice exercises) unless explicitly requested. Avoid unnecessary helper files, decorative banners, or over-engineered UI; keep the code concise, direct, and easy to read for the *Laporan Praktikum*.
- Write clear, well-commented C# 5.0 code (comments explaining algorithm steps are required for the course's *Laporan Praktikum*).
- Keep each practicum self-contained inside its own directory (`praktikum-1/`, `praktikum-2/`, `praktikum-3/`, `praktikum-4/`) with its own MSBuild 4.0 `.csproj` and `build.bat` (plus `test.bat` where applicable) so tasks do not interfere with one another.
- Always verify C# 5.0 compilation and run the test suite before finishing a task.
