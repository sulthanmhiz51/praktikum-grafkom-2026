# Task: Praktikum 4 — Transformasi Dua Dimensi (Dasar & Homogen 3x3)

## 1. Objective
Build a C# Windows Forms (.NET Framework 4.5, C# 5.0) application in this directory (`praktikum-4/`) implementing both **4.1 Transformasi Dua Dimensi Dasar** and **4.2 Transformasi Dua Dimensi Lanjut (Koordinat Homogen 3x3)**, along with custom matrix multiplication (`Algoritma 4.1`) and a comprehensive zero-dependency standalone console test runner.

## 2. Domain Context & Exact Math (From Module)
**Convention:** The module uses **row vectors** post-multiplied by transformation matrices:
$$A^* = A \otimes T$$

### A. Matrix Multiplication (Latihan 4.1.3 & 4.2.2 — Algoritma 4.1)
Implement general matrix multiplication $C = A \otimes B$ for dimensions $(n \times m) \cdot (m \times p) \rightarrow (n \times p)$ using the 3-nested loop algorithm. It must work for both $2 \times 2$ and homogeneous $(m \times 3) \cdot (3 \times 3)$ matrices.

### B. 4.1 Basic 2D Transformations ($2 \times 2$ + Translation)
- **Translasi $(T_x, T_y)$:** $x^* = x + T_x,\; y^* = y + T_y$
- **Rotasi (origin $(0,0)$, angle $\theta$):**
  - CCW: $\begin{bmatrix} \cos\theta & \sin\theta \\ -\sin\theta & \cos\theta \end{bmatrix}$
  - CW: $\begin{bmatrix} \cos\theta & -\sin\theta \\ \sin\theta & \cos\theta \end{bmatrix}$
- **Refleksi (main axes):**
  - X-axis ($y = 0$): $\begin{bmatrix} 1 & 0 \\ 0 & -1 \end{bmatrix}$
  - Y-axis ($x = 0$): $\begin{bmatrix} -1 & 0 \\ 0 & 1 \end{bmatrix}$ *(Note: corrects the PDF typo `[ -1 0 ; 0 0 ]`)*
  - Diagonal $y = x$: $\begin{bmatrix} 0 & 1 \\ 1 & 0 \end{bmatrix}$
  - Diagonal $y = -x$: $\begin{bmatrix} 0 & -1 \\ -1 & 0 \end{bmatrix}$
- **Dilatasi / Scaling $(S_x, S_y)$:** $\begin{bmatrix} S_x & 0 \\ 0 & S_y \end{bmatrix}$

### C. 4.2 Advanced / Homogeneous 2D Transformations ($3 \times 3$ MTU)
Represent each point as $[x \quad y \quad 1]$ and use the $3 \times 3$ Homogeneous General Transformation Matrix (MTU):
$$\text{MTU} = \begin{bmatrix} a & b & 0 \\ c & d & 0 \\ m & n & 1 \end{bmatrix}$$
1. **Rotation around Arbitrary Center $(m, n)$ by $\theta$ (CW or CCW):**
   $$T_{\text{total}} = T_{\text{trans}}(-m, -n) \cdot T_{\text{rot}}(\theta) \cdot T_{\text{trans}}(+m, +n)$$
2. **Reflection across Arbitrary Line $y = mx + c$:**
   - Step 1: Translate by $(0, -c)$ so the line passes through $(0,0)$.
   - Step 2: Rotate by $-\alpha$ where $\alpha = \arctan(m)$ to align the line with the X-axis.
   - Step 3: Reflect across the X-axis.
   - Step 4: Rotate back by $+\alpha$.
   - Step 5: Translate back by $(0, +c)$.
   - *(Also support vertical line $x = k$ cleanly via translate $(-k, 0)$ $\rightarrow$ reflect Y-axis $\rightarrow$ translate $(+k, 0)$.)*

## 3. UI Layout Requirements (Matching Module Screenshots)
Create a clean WinForms app with two modes/tabs (or unified app supporting both Basic and Homogeneous modes):
```text
+-----------------------+  +------------------------+  +------------------------+
| Gambarkan Objek       |  | Objek Asal Sebelum     |  | Objek Hasil Setelah    |
| [Segitiga v]          |  | Transformasi           |  | Transformasi           |
| [x] Mouse Click Draw  |  | (with Cartesian axes   |  | (with Cartesian axes   |
| [Draw] [Clear]        |  |  & coordinates)        |  |  & coordinates)        |
|                       |  +------------------------+  +------------------------+
| Operasi Transformasi  |
| [Translasi|Rotasi|Refleksi|Dilatasi]
|  - Translasi: Tx, Ty
|  - Rotasi: Theta, (o)CW ( )CCW, Pusat (x, y) [default (0,0), clickable on canvas]
|  - Refleksi: Sumbu X / Sumbu Y / y=x / y=-x / Arbitrary y=mx+c (m, c)
|  - Dilatasi: Sx, Sy
+-----------------------+
```
- **Visual-Interactive Enhancements (Required by 4.2.3):**
  - Draw clear Cartesian axes (origin centered on each canvas, with tick marks and grid) and convert cleanly between Cartesian coordinates and GDI+ screen coordinates.
  - Support `Mouse Click Draw` so users can click vertices directly on the source canvas to create custom polygons, and pick the arbitrary rotation center `(m, n)` via mouse click or text input.
  - Display vertex coordinate labels on both canvases.

## 4. Architecture & Verification Requirements
- Put `MatrixMath` (general $n \times m$ multiplication), `Transform2D` (all basic and $3 \times 3$ homogeneous builders), and value types (e.g., `Point2D` — do **not** use C# 7 ValueTuples) in a pure C# 5.0 `Core/` folder targeting `.NET Framework 4.5` (no `System.Windows.Forms` dependency).
- Use classic MSBuild 4.0 (`ToolsVersion="4.0"`, `v4.5`, `<LangVersion>5</LangVersion>`) `.csproj` files plus `build.bat` and `test.bat` scripts using `csc.exe` (`%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe`) with zero external dependencies.
- Add a zero-dependency standalone C# 5.0 console test runner (`Tests/TestRunner.cs` + `Tests.csproj` + `test.bat`) verifying:
  - Matrix multiplication (including the module's $2 \times 2$ example: `[[8,7],[6,10]] x [[4,3],[2,1]] = [[46,31],[44,28]]` — note verify exact values from `Algoritma 4.1`).
  - Translation, CCW/CW 90° and 180° rotations, all 4 main-axis reflections, scaling.
  - Arbitrary-center rotation (e.g., rotating a point around itself yields the same point; 90° around `(2, 2)`).
  - Arbitrary-line reflection (e.g., reflecting `(0, 2)` across $y = x + 1$, or verifying double-reflection returns the original point).
- Ensure strict C# 5.0 / .NET Framework 4.5 compilation succeeds cleanly and all tests pass (exit code `0`).
