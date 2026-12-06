---
name: tactical-ui
description: Minimalist, high-contrast UI/UX layout, color palette, 70/30 workspace structure, tactical zoom viewport, formation controls, and playback toolbar for the 2D Football Tactics Board.
---

# Skill: Tactical Board UI Design & Interaction Guidelines

Use this skill when building or modifying Windows Forms controls and rendering visuals inside `final-project-tactics-board/UI/`.

## 1. Visual Identity & High-Contrast Palette

Keep the interface minimalist, crisp, and tactical — inspired by modern match-analysis boards without visual clutter:

| Role | Color Name | Hex Code | RGB |
|---|---|---|---|
| Sidebar Background | Dark Slate | `#1F1F1F` | `(31, 31, 31)` |
| Sidebar Card / Group Surface | Charcoal Panel | `#2A2A2A` | `(42, 42, 42)` |
| Sidebar Border / Divider | Muted Graphite | `#3A3A3A` | `(58, 58, 58)` |
| Main Pitch Turf (Primary) | Deep Tactical Green | `#1B4D3E` | `(27, 77, 62)` |
| Pitch Alternating Mow Stripe | Subtle Turf Dark | `#174235` | `(23, 66, 53)` |
| Pitch Markings (All Lines & Arcs) | Crisp White | `#FFFFFF` | `(255, 255, 255)` |
| Home Team Token Fill | Deep Navy | `#00205D` | `(0, 32, 93)` |
| Home Team Token Rim / Accent | Tactical Gold | `#D4AF37` | `(212, 175, 55)` |
| Away Team Token Fill | Crimson Red | `#C0392B` | `(192, 57, 43)` |
| Away Team Token Rim / Accent | Warm Amber | `#E49F46` | `(228, 159, 70)` |
| Pass Arrow (Solid) | Bright Gold | `#F4D03F` | `(244, 208, 63)` |
| Run Arrow (Dashed) | Cyan / Sky | `#5DADE2` | `(93, 173, 226)` |
| Vision / Orientation Cone | Soft Translucent Gold | `#D4AF37` | `(212, 175, 55)` |
| Zoom Selection Rectangle | Highlight Amber | `#E49F46` | `(228, 159, 70)` |
| Primary Text | Crisp White | `#FFFFFF` | `(255, 255, 255)` |
| Secondary / Muted Text | Cool Gray | `#B0B8C1` | `(176, 184, 193)` |

- **Typography:** Clean sans-serif (`Segoe UI`, fallback `Arial`). Bold `8.5pt–9.5pt` for jersey numbers and section headers; `8pt` regular for status readouts and coordinate hints.
- **Active Tool Feedback:** Highlight the active tool button with a distinct accent border/fill (e.g., `#00205D` or `#D4AF37` text highlight) so the user immediately knows whether they are dragging players, drawing passes/runs, or selecting a zoom window.

## 2. Workspace Layout (70% Left Pitch / 30% Right Sidebar)

Target default window size: **`1280 × 760`** (minimum `1080 × 680`), split cleanly into two columns:

```text
+-------------------------------------------------------+---------------------------+
|                                                       |  [1] TACTICAL ZOOM        |
|                                                       |  +---------------------+  |
|                                                       |  |  Magnified Clipped  |  |
|                MAIN PITCH CANVAS (~70%)               |  |  Viewport Canvas    |  |
|                                                       |  +---------------------+  |
|        Full 2D Pitch (Bresenham Line & Circle)        |  Zoom: (x1,y1)-(x2,y2)    |
|        11v11 Draggable Tokens + Ball                  |---------------------------|
|        Pass Arrows (Solid), Run Arrows (Dashed)       |  [2] FORMATIONS & TOOLS   |
|        Vision Cones + Draggable Zoom Window Box       |  Formation: [4-3-3 v]     |
|                                                       |  [Drag Player] [Draw Pass]|
|                                                       |  [Draw Run]  [Zoom Window]|
|                                                       |  [Mirror Tactic] [Clear]  |
|                                                       |---------------------------|
|                                                       |  [3] PLAYBACK CONTROLS    |
|                                                       |  Keyframes: 3  Frame: 1/3 |
|                                                       |  [+ Keyframe] [Play/Pause]|
|                                                       |  [Reset] Speed: [1.0x v]  |
+-------------------------------------------------------+---------------------------+
```

### Left Column (~70% Width): Main Pitch Canvas
- Double-buffered custom panel (`MainPitchCanvas`) blitting a cached off-screen `Bitmap` pixel buffer.
- Renders a full horizontal football pitch with proportional FIFA-style geometry: outer touchlines/goal lines, halfway line, center circle + spot, left & right penalty areas, 6-yard boxes, penalty spots, penalty arcs, 4 corner arcs, and goal nets/frames — **all rasterized via `Core/` Bresenham algorithms**.
- Renders 11 Home tokens (`1–11`), 11 Away tokens (`1–11`), and 1 Ball token with subtle drop-shadow/rim rings (`BresenhamCircle`) and crisp centered jersey numbers.
- Displays a subtle bottom status bar or overlay showing active tool mode and live cursor pitch coordinates.

### Right Column (~30% Width, Dark `#1F1F1F` Sidebar)
Organized vertically into **3 clean sections**:

1. **Top — Tactical Zoom Viewport:**
   - Dedicated double-buffered secondary canvas (`ZoomViewportCanvas`, e.g., `~330 × 210` px) with `#1B4D3E` turf background and crisp border.
   - Displays the live clipped (`CohenSutherlandClipper`) and projected (`ViewportMapper`) view of the selected Zoom Window from the main pitch: magnified pitch lines, magnified pass/run arrows, magnified players, and ball.
   - Small readout label underneath showing active zoom window bounds `(Xwmin, Ywmin) -> (Xwmax, Ywmax)` and a `Reset Zoom` action.

2. **Middle — Formation Presets, Tool Modes & Tactical Actions:**
   - **Formation Selector:** Presets for **`4-3-3`**, **`4-4-2`**, and **`3-5-2`** (applying clean tactical coordinates for Home team, and mirrored opposing coordinates for Away team or independent Home/Away selector).
   - **Tool Mode Toggle Buttons (4 mutually exclusive modes):**
     - `Drag Player` — Grab and move any player token or the ball; right-click or shift-drag (or quick rotate handle) adjusts player facing angle for the vision cone.
     - `Draw Pass` — Click-and-drag between two points/players to add a **solid pass arrow** (`BresenhamLine` + rotated arrowhead).
     - `Draw Run` — Click-and-drag to add a **dashed off-the-ball run arrow** (`BresenhamLine` dashed + rotated arrowhead).
     - `Set Zoom Window` — Click-and-drag a rectangle on the main pitch to define the clipping window for the Tactical Zoom Viewport.
   - **Tactical Actions:**
     - `Mirror Tactic` — Applies 3×3 homogeneous reflection (`Transform2D`) across the pitch center axis to mirror all player positions, ball position, facing angles, and tactical arrows instantaneously!
     - `Clear Arrows` — Clears drawn pass/run arrows without resetting player positions.

3. **Bottom — Play Animator Playback Controls:**
   - Keyframe indicator (e.g., `Keyframes: 3 | Current: 1.5`).
   - `Add Keyframe` — Captures a snapshot of all 22 player positions, facing angles, and ball position as a new step in the tactical sequence.
   - `Play / Pause` — Toggles smooth `Timer`-driven linear interpolation across recorded keyframes (updating both the Main Pitch and the Tactical Zoom Viewport live at 30–60 FPS!).
   - `Reset` — Stops playback and restores Keyframe 1 (or clears keyframes via secondary button / confirmation).
   - **Speed Control:** Simple selector or trackbar (`0.5x`, `1.0x`, `1.5x`, `2.0x`) scaling interpolation speed.

## 3. Interaction & Usability Polish
- **Hit-Testing:** Use squared distance (`dx*dx + dy*dy <= r*r`) for picking players and the ball (`radius ~ 13–15 px` for players, `~8 px` for ball).
- **Live Drag Previews:** Show a live rubber-band arrow when drawing passes/runs and a live dashed/highlighted rectangle when dragging the Zoom Window.
- **Zero-Crash Guarantees:** Never allow zero-width/zero-height zoom windows (enforce minimum size e.g. `20 × 20` px) and disable `Play` or show a friendly status hint when fewer than 2 keyframes exist.
