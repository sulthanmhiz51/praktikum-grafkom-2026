---
name: grafkom-math
description: Exact Computer Graphics algorithms from Modul Praktikum Grafika Komputer 2026 — 8-octant Bresenham Line, 8-way Bresenham Circle, Window-to-Viewport mapping, 4-bit Cohen-Sutherland Clipping, and 3x3 Homogeneous 2D Transformations (row-vector convention).
---

# Skill: Computer Graphics Algorithms & Math (`Core/`)

Use this skill when implementing or verifying any algorithm in `final-project-tactics-board/Core/`. Every algorithm below matches the mathematical definitions from **Modul Praktikum Grafika Komputer (Edisi 2026)**.

## 1. Primitive Rasterization Algorithms

All rasterizers return `List<PixelPoint>` (or write directly into an integer pixel buffer callback) using pure integer arithmetic.

### A. 8-Octant Integer Bresenham Line (`BresenhamLine`)
Given integer endpoints $(x_1, y_1)$ and $(x_2, y_2)$:
1. Compute $dx = x_2 - x_1$, $dy = y_2 - y_1$, $|dx| = \text{Abs}(dx)$, $|dy| = \text{Abs}(dy)$.
2. Degenerate case: if $|dx| == 0$ and $|dy| == 0$, emit $(x_1, y_1)$ and return.
3. Determine dominant axis ($\Delta a \ge \Delta b$) and axial step vector $m_1 = (m_{1x}, m_{1y})$:
   - If $|dx| \ge |dy|$: $\Delta a = |dx|$, $\Delta b = |dy|$, $m_{1x} = (dx \ge 0 ? 1 : -1)$, $m_{1y} = 0$.
   - Else: $\Delta a = |dy|$, $\Delta b = |dx|$, $m_{1x} = 0$, $m_{1y} = (dy \ge 0 ? 1 : -1)$.
4. Diagonal step vector $m_2 = (m_{2x}, m_{2y})$:
   - $m_{2x} = (dx \ge 0 ? 1 : -1)$, $m_{2y} = (dy \ge 0 ? 1 : -1)$.
5. Initial decision parameter: $\nabla = 2\Delta b - \Delta a$.
6. Starting at $(x, y) = (x_1, y_1)$, iterate $i = 0 \dots \Delta a$:
   - Emit $(x, y)$.
   - If $i == \Delta a$, break.
   - If $\nabla \ge 0$: $(x, y) \mathrel{+}= m_2$; $\nabla \mathrel{+}= 2\Delta b - 2\Delta a$.
   - Else: $(x, y) \mathrel{+}= m_1$; $\nabla \mathrel{+}= 2\Delta b$.

**Dashed-Line Variant (for Run Arrows):** Track pixel index $i$ along the Bresenham loop and plot only when `(i / dashLength) % 2 == 0` (e.g., `dashLength = 6`), preserving exact 8-octant integer stepping without calling GDI+ `DashStyle`.

### B. 8-Way Symmetry Integer Bresenham Circle (`BresenhamCircle`)
Given integer center $(x_c, y_c)$ and radius $r \ge 0$:
1. If $r < 0$, throw `ArgumentOutOfRangeException`.
2. If $r == 0$, emit $(x_c, y_c)$ and return.
3. Initialize $x = 0$, $y = r$, decision parameter $d = 3 - 2r$.
4. While $x \le y$:
   - Emit all 8 symmetric points around $(x_c, y_c)$:
     $$(x_c + x, y_c + y),\; (x_c - x, y_c + y),\; (x_c + x, y_c - y),\; (x_c - x, y_c - y),$$
     $$(x_c + y, y_c + x),\; (x_c - y, y_c + x),\; (x_c + y, y_c - x),\; (x_c - y, y_c - x)$$
   - If $d < 0$: $d = d + 4x + 6$.
   - Else: $d = d + 4(x - y) + 10$; $y = y - 1$.
   - $x = x + 1$.

**Arc Filtering (for Penalty Arcs, Corner Arcs, and Vision Cones):** Filter emitted 8-way pixels by angle $\theta = \text{atan2}(y - y_c, x - x_c)$ or by half-plane inequality (e.g., penalty arc only emits pixels outside the penalty box boundary $x > x_{\text{boxMax}}$ on the left half or $x < x_{\text{boxMin}}$ on the right half) — keeping Bresenham circle rasterization 100% pure!

## 2. Windowing & Clipping

### A. Window-to-Viewport Linear Mapping (`ViewportMapper`)
Given Window bounds $(x_{w\min}, y_{w\min}, x_{w\max}, y_{w\max})$ and Viewport bounds $(x_{v\min}, y_{v\min}, x_{v\max}, y_{v\max})$, map world point $(x_w, y_w)$ to viewport point $(x_v, y_v)$:
```text
xv = xvmin + (xw - xwmin) * (xvmax - xvmin) / (xwmax - xwmin)
yv = yvmin + (yw - ywmin) * (yvmax - yvmin) / (ywmax - ywmin)
```
- **Validation:** Throw `ArgumentException` if `xwmax == xwmin` or `ywmax == ywmin` (zero-width or zero-height window).
- **Module Sanity Check:** Window `(3, 3, 24, 24)`, Viewport `(2, 2, 8, 8)`, Object `(3, 3)` $\Rightarrow$ `(2, 2)`; Object `(24, 24)` $\Rightarrow$ `(8, 8)`.
- **Aspect Ratio Preservation (Optional Helper):** For tactical zoom, you may either map the user's zoom box directly or normalize the zoom box aspect ratio to match the sidebar viewport before calling `ViewportMapper.MapPoint` so circles stay circular.

### B. 4-Bit Cohen-Sutherland Line Clipping (`CohenSutherlandClipper`)
Use C# 5.0 integer/hex bitmask constants (never `0b...`):
```csharp
public const int INSIDE = 0; // 0x0 (0000)
public const int LEFT   = 1; // 0x1 (0001): x < XMin
public const int RIGHT  = 2; // 0x2 (0010): x > XMax
public const int BOTTOM = 4; // 0x4 (0100)
public const int TOP    = 8; // 0x8 (1000)
```

**Coordinate-Axis Consistency (CRITICAL — Document & Keep Consistent):**
- In **screen / pitch pixel coordinates (Y-down)**, `YMin` is the top edge and `YMax` is the bottom edge:
  - `TOP (8)` $\iff y < Y_{\min}$ (intersect with $y = Y_{\min}$)
  - `BOTTOM (4)` $\iff y > Y_{\max}$ (intersect with $y = Y_{\max}$)
- In **Cartesian coordinates (Y-up)**, `YMin` is the bottom edge and `YMax` is the top edge:
  - `BOTTOM (4)` $\iff y < Y_{\min}$ (intersect with $y = Y_{\min}$)
  - `TOP (8)` $\iff y > Y_{\max}$ (intersect with $y = Y_{\max}$)
- In both conventions, the geometric clipping interval is $[X_{\min}, X_{\max}] \times [Y_{\min}, Y_{\max}]$; standardize on **screen/pitch Y-down** across the Tactics Board (`(0,0)` top-left of pitch) and state it explicitly in `CohenSutherlandClipper` doc comments.

**Algorithm Loop:**
1. Compute `code1 = OutCode(x1, y1)` and `code2 = OutCode(x2, y2)`.
2. If `(code1 | code2) == 0` $\Rightarrow$ **Trivially Accept** (return visible segment).
3. If `(code1 & code2) != 0` $\Rightarrow$ **Trivially Reject** (return invisible).
4. Pick an outside endpoint `codeOut = (code1 != 0) ? code1 : code2`.
5. Compute boundary intersection:
   - Against $y = Y_{\min}$: $x = x_1 + (x_2 - x_1) \cdot \frac{Y_{\min} - y_1}{y_2 - y_1},\; y = Y_{\min}$
   - Against $y = Y_{\max}$: $x = x_1 + (x_2 - x_1) \cdot \frac{Y_{\max} - y_1}{y_2 - y_1},\; y = Y_{\max}$
   - Against $x = X_{\max}$: $y = y_1 + (y_2 - y_1) \cdot \frac{X_{\max} - x_1}{x_2 - x_1},\; x = X_{\max}$
   - Against $x = X_{\min}$: $y = y_1 + (y_2 - y_1) \cdot \frac{X_{\min} - x_1}{x_2 - x_1},\; x = X_{\min}$
6. Replace the chosen endpoint with $(x, y)$, recompute its outcode, and repeat.

## 3. 2D Homogeneous Transformations ($3 \times 3$ MTU)

### A. Row-Vector Convention & Custom Matrix Multiplication (`MatrixMath`)
- Every 2D point is represented as a **row vector** $P = [x \quad y \quad 1]$.
- Transformations are **post-multiplied**:
  $$A^* = A \otimes T$$
- Implement general matrix multiplication `MatrixMath.Multiply(double[,] A, double[,] B)` for dimensions $(n \times m) \cdot (m \times p) \rightarrow (n \times p)$ using the classic **3-nested loop** (`i`, `j`, `k`), validating `A.GetLength(1) == B.GetLength(0)`.

### B. Fundamental $3 \times 3$ Homogeneous Matrices (`Transform2D`)
- **Translation $(T_x, T_y)$:**
  $$T_{\text{trans}}(T_x, T_y) = \begin{bmatrix} 1 & 0 & 0 \\ 0 & 1 & 0 \\ T_x & T_y & 1 \end{bmatrix}$$
- **Scaling $(S_x, S_y)$:**
  $$T_{\text{scale}}(S_x, S_y) = \begin{bmatrix} S_x & 0 & 0 \\ 0 & S_y & 0 \\ 0 & 0 & 1 \end{bmatrix}$$
- **Rotation by $\theta$ around origin $(0, 0)$:**
  - Counter-Clockwise (mathematical CCW):
    $$T_{\text{rot,CCW}}(\theta) = \begin{bmatrix} \cos\theta & \sin\theta & 0 \\ -\sin\theta & \cos\theta & 0 \\ 0 & 0 & 1 \end{bmatrix}$$
  - Clockwise (mathematical CW):
    $$T_{\text{rot,CW}}(\theta) = \begin{bmatrix} \cos\theta & -\sin\theta & 0 \\ \sin\theta & \cos\theta & 0 \\ 0 & 0 & 1 \end{bmatrix}$$
  *(Note: On a Y-down screen canvas, increasing angle $\theta$ in `T_rot,CCW` moves visually clockwise from $+X$ toward $+Y$; document clearly which angle direction corresponds to screen heading.)*

### C. Composite Transformations (Required for Tactics Board Features)
1. **Arbitrary-Center Rotation around $(m, n)$** *(used for player orientation arrows, vision cones, and arrowheads)*:
   $$T_{\text{total}} = T_{\text{trans}}(-m, -n) \cdot T_{\text{rot}}(\theta) \cdot T_{\text{trans}}(+m, +n)$$
2. **Vertical-Axis Reflection across $x = k$** *(used for **Mirror Tactic** horizontally across the pitch halfway line $x = \text{pitchCenterX}$)*:
   $$T_{\text{total}} = T_{\text{trans}}(-k, 0) \cdot T_{\text{reflectY}} \cdot T_{\text{trans}}(+k, 0), \quad T_{\text{reflectY}} = \begin{bmatrix} -1 & 0 & 0 \\ 0 & 1 & 0 \\ 0 & 0 & 1 \end{bmatrix}$$
3. **Horizontal-Axis Reflection across $y = k$** *(optional vertical wing-flip across $y = \text{pitchCenterY}$)*:
   $$T_{\text{total}} = T_{\text{trans}}(0, -k) \cdot T_{\text{reflectX}} \cdot T_{\text{trans}}(0, +k), \quad T_{\text{reflectX}} = \begin{bmatrix} 1 & 0 & 0 \\ 0 & -1 & 0 \\ 0 & 0 & 1 \end{bmatrix}$$
4. **Arbitrary-Line Reflection across $y = mx + c$** (5-step composite):
   $$T_{\text{total}} = T_{\text{trans}}(0, -c) \cdot T_{\text{rot,CCW}}(-\alpha) \cdot T_{\text{reflectX}} \cdot T_{\text{rot,CCW}}(+\alpha) \cdot T_{\text{trans}}(0, +c), \quad \alpha = \arctan(m)$$
