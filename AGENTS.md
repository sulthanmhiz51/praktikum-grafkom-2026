# AGENTS.md — Grafika Komputer 2026 (C# Windows Forms / GDI+)

## Project Overview
This repository implements the 4 core practicum modules from **Modul Praktikum Grafika Komputer (Edisi 2026)** by Dr. Setiawan Hadi, M.Sc.CS. (S-1 Teknik Informatika, FMIPA Universitas Padjadjaran).

Each practicum task lives in its own dedicated directory with a self-contained `TASK.md` specification:
- `praktikum-1-gdi-basics/TASK.md` — Basic Graphics Programming with C# GDI+
- `praktikum-2-primitive-objects/TASK.md` — 2D Primitive Drawing Algorithms (Line & Circle)
- `praktikum-3-windowing-clipping/TASK.md` — Windowing & Clipping (Viewport Mapping & Cohen-Sutherland)
- `praktikum-4-2d-transformations/TASK.md` — 2D Basic & Homogeneous (3x3) Transformations

## Environment & Build Rules (CRITICAL for Jules Linux VM)
- **Target Stack:** C# / .NET 8.0 Windows Forms (`net8.0-windows`) using GDI+ (`System.Drawing` / `System.Drawing.Drawing2D`).
- **Linux Cross-Build Requirement:** Because Jules runs in a Linux cloud VM, every WinForms `.csproj` **MUST** include `<EnableWindowsTargeting>true</EnableWindowsTargeting>` so `dotnet build` succeeds on Linux:
  ```xml
  <Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
      <OutputType>WinExe</OutputType>
      <TargetFramework>net8.0-windows</TargetFramework>
      <UseWindowsForms>true</UseWindowsForms>
      <EnableWindowsTargeting>true</EnableWindowsTargeting>
      <ImplicitUsings>enable</ImplicitUsings>
      <Nullable>enable</Nullable>
    </PropertyGroup>
  </Project>
  ```
- **Testable Architecture:** Separate all pure math, rasterization, clipping, and matrix algorithms into a cross-platform class library or pure C# classes (e.g., `Core/` or `Algorithms/`) targeting `net8.0` (or tested via a `net8.0` xUnit test project) so `dotnet test` can execute and verify all logic on Linux without needing a Windows display server.
- **Persistent GDI+ Rendering:** Prefer drawing inside `Paint` event handlers (using `e.Graphics`) or rendering onto a `Bitmap` assigned to a `PictureBox.Image` rather than transient `CreateGraphics()` calls, so graphics survive window repaints/resizes.

## Coding & Documentation Conventions
- Write clear, well-commented C# code (comments explaining algorithm steps are required for the course's *Laporan Praktikum*).
- Keep each practicum self-contained inside its own directory (its own `.csproj` / solution or sub-projects) so tasks do not interfere with one another.
- Always run `dotnet build` and `dotnet test` before finishing a task.
