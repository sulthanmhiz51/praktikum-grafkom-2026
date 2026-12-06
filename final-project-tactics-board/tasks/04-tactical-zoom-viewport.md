# Task 04 — Interactive Tactical Zoom Viewport (Cohen-Sutherland + ViewportMapper)

## Objective
Implement the **Tactical Zoom Viewport** in the top-right sidebar: allow the user to drag-select any rectangular Zoom Window on the main pitch, clip all pitch lines and tactical arrows against that window using `CohenSutherlandClipper`, project the clipped geometry into the sidebar canvas via `ViewportMapper`, and render the magnified view live (including during active Play Animator playback!).

## Prerequisites & Skills
- Tasks 01, 02, and 03 must be completed and compiling cleanly.
- Consult `.agents/skills/grafkom-math/SKILL.md` (Cohen-Sutherland 4-bit outcode clipping and Window-to-Viewport linear mapping).
- Consult `.agents/skills/tactical-ui/SKILL.md` (sidebar top viewport layout and `#E49F46` zoom selection box).

## Requirements
1. **Interactive Zoom Window Selection on Main Pitch:**
   - Wire the `Set Zoom Window` tool mode button in the sidebar.
   - Clicking and dragging on the Main Pitch Canvas draws a live rubber-band highlight box (`#E49F46`, rasterized with `BresenhamLine`) and commits the normalized `RectBounds zoomWindow` on `MouseUp`.
   - Enforce minimum window dimensions (e.g., `24 × 24` px) to prevent zero-width/zero-height `ViewportMapper` errors; provide a sensible default zoom window (e.g., centered around the midfield circle or right penalty box) on startup plus a `Reset Zoom` button.
   - Draw the active `zoomWindow` rectangle persistently on the Main Pitch Canvas in `#E49F46` so the user always sees what area is magnified.
2. **Full Clipping & Viewport Projection Pipeline (`UI/ZoomViewportRenderer.cs`):**
   - Maintains its own reusable off-screen `PixelBuffer` sized to the sidebar `ZoomViewportCanvas` (`IDisposable`, zero per-frame `Bitmap` allocations).
   - Given `RectBounds zoomWindow` (in pitch coordinates) and `RectBounds viewportBounds` (inner bounds of the sidebar canvas):
     - **Pitch Lines:** Iterate every `Segment2D` from `PitchRenderer`'s pitch geometry list -> clip with `CohenSutherlandClipper.Clip(seg, zoomWindow)` -> if `IsVisible`, map both endpoints via `ViewportMapper.MapSegment(..., zoomWindow, viewportBounds)` -> rasterize onto the zoom `PixelBuffer` via `BresenhamLine.Rasterize`!
     - **Pitch Circles & Arcs:** Approximate or sample clipped circle/arc points (or subdivide into short `Segment2D` chords clipped via `CohenSutherlandClipper` and mapped via `ViewportMapper`) so center circles, penalty arcs, and corner arcs magnify accurately inside the zoom viewport without calling `Graphics.DrawEllipse`!
     - **Tactical Pass & Run Arrows:** Clip each `TacticalArrow` shaft (and its rotated arrowhead segments) with `CohenSutherlandClipper.Clip`, project visible segments via `ViewportMapper.MapSegment`, and rasterize solid (`BresenhamLine.Rasterize`) or dashed (`BresenhamLine.RasterizeDashed`) onto the zoom `PixelBuffer`.
     - **Players, Vision Cones & Ball:** For every player/ball overlapping `zoomWindow` (with radius margin), project center via `ViewportMapper.MapPoint`, scale token radius proportionally (`scale = min(scaleX, scaleY)`), clip vision cone rays via `CohenSutherlandClipper`, and render magnified Bresenham circle tokens + jersey numbers inside the viewport (clipped to `PixelBuffer` bounds).
3. **Live Synchronization with All Interactions & Playback:**
   - Whenever a player is dragged, a pass/run arrow is drawn, `Mirror Tactic` is clicked, a formation is switched, or `PlayAnimator` ticks a frame during playback, call `zoomViewportCanvas.Invalidate()` so the magnified Tactical Zoom Viewport updates seamlessly in real time!
   - Display current zoom window coordinates (`Zoom: (x1, y1) -> (x2, y2)`) beneath the sidebar viewport canvas.
4. **Unit Tests Update (`Tests/TestRunner.cs`):**
   - Add an end-to-end `Core/` pipeline test: clip a set of pitch-like segments against a sub-window via `CohenSutherlandClipper` and project visible results via `ViewportMapper`, verifying that every projected endpoint lies strictly within `[viewport.XMin, viewport.XMax] x [viewport.YMin, viewport.YMax]`.

## Files to Create / Modify
- Create `UI/ZoomViewportRenderer.cs`
- Modify `UI/PitchRenderer.cs` (expose pitch `Segment2D` / circle-chord geometry cleanly and draw the active `#E49F46` Zoom Window box via `BresenhamLine`)
- Modify `UI/MainForm.cs` (add `ZoomViewportCanvas`, zoom bounds readout, `Set Zoom Window` drag interaction, `Reset Zoom`, and live invalidation hooks)
- Modify `build.bat` (include `UI\ZoomViewportRenderer.cs`)
- Modify `Tests/TestRunner.cs` (add clip-then-map pipeline bounds verification test)

## Exit Criteria
- Dragging a zoom rectangle on the Main Pitch immediately renders the magnified, clipped pitch markings, arrows, players, and ball in the sidebar **Tactical Zoom Viewport**.
- Every line segment outside the zoom window is rejected, and crossing lines are cleanly clipped right at the viewport edges via `CohenSutherlandClipper` + `ViewportMapper` + `BresenhamLine` (zero `Graphics.DrawLine` / `Graphics.DrawEllipse` calls).
- During keyframe playback (`Play`), the Tactical Zoom Viewport updates live at 30–60 FPS with zero flicker and zero GDI handle leaks.
- Strict C# 5.0 build (**0 warnings, 0 errors**) and `Tests/TestRunner.cs` (**100% pass**) succeed.
