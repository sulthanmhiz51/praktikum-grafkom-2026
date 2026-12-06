using System;
using System.Collections.Generic;
using TacticsBoard.Core;

namespace TacticsBoard.Tests
{
    internal static class TestRunner
    {
        private static int passedCount = 0;
        private static int failedCount = 0;

        private static int Main(string[] args)
        {
            bool noPause = false;
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--no-pause", StringComparison.OrdinalIgnoreCase))
                {
                    noPause = true;
                }
            }

            int exitCode = 0;
            try
            {
                RunTest("MatrixMath_ModuleExample2x2", new Action(TestMatrixMathModuleExample));
                RunTest("MatrixMath_RectangularAndValidation", new Action(TestMatrixMathRectangularAndValidation));
                RunTest("Transform2D_TranslationAndScaling", new Action(TestTransformTranslationAndScaling));
                RunTest("Transform2D_OriginRotations", new Action(TestTransformOriginRotations));
                RunTest("Transform2D_ArbitraryCenterRotation", new Action(TestTransformArbitraryCenterRotation));
                RunTest("Transform2D_ReflectionsAndDoubleReflection", new Action(TestTransformReflections));
                RunTest("BresenhamLine_SinglePointHorizontalVertical", new Action(TestBresenhamLineCardinal));
                RunTest("BresenhamLine_AllFourQuadrantsAnd8Connected", new Action(TestBresenhamLineAllQuadrants));
                RunTest("BresenhamLine_DashedSparsityAndValidation", new Action(TestBresenhamLineDashed));
                RunTest("BresenhamCircle_ZeroNegativeAndPositiveSymmetry", new Action(TestBresenhamCircle));
                RunTest("BresenhamCircle_ArcFilteringAndWrapAround", new Action(TestBresenhamCircleArc));
                RunTest("CohenSutherland_AllClipCases", new Action(TestCohenSutherlandClipper));
                RunTest("ViewportMapper_ModuleExampleAndValidation", new Action(TestViewportMapper));
                RunTest("Transform2D_ArrowHeadRotationGeometry", new Action(TestArrowHeadRotationGeometry));
                RunTest("Transform2D_PitchCenterMirrorRoundTrip", new Action(TestPitchCenterMirrorRoundTrip));
                RunTest("Pipeline_ClipThenMapViewportBounds", new Action(TestClipThenMapPipelineBounds));

                Console.WriteLine();
                Console.WriteLine(string.Format("Summary: {0} passed, {1} failed.", passedCount, failedCount));
                exitCode = failedCount == 0 ? 0 : 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[UNHANDLED EXCEPTION]");
                Console.Error.WriteLine(ex.ToString());
                exitCode = 1;
            }

            if (exitCode != 0 && !noPause && !Console.IsInputRedirected)
            {
                Console.WriteLine("Press Enter to exit...");
                Console.ReadLine();
            }

            return exitCode;
        }

        private static void RunTest(string name, Action test)
        {
            try
            {
                test();
                passedCount++;
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                failedCount++;
                Console.Error.WriteLine("[FAIL] " + name + ": " + ex.Message);
            }
        }

        private static void AssertTrue(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void AssertEqual(int expected, int actual, string message)
        {
            if (expected != actual)
            {
                throw new Exception(string.Format("{0} (expected {1}, got {2})", message, expected, actual));
            }
        }

        private static void AssertClose(double expected, double actual, string message)
        {
            if (Math.Abs(expected - actual) > 1e-6)
            {
                throw new Exception(string.Format("{0} (expected {1:0.######}, got {2:0.######})", message, expected, actual));
            }
        }

        private static void AssertPoint(double ex, double ey, Point2D actual, string message)
        {
            AssertClose(ex, actual.X, message + " X");
            AssertClose(ey, actual.Y, message + " Y");
        }

        private static void AssertContains(List<PixelPoint> points, PixelPoint target, string context)
        {
            if (!points.Contains(target))
            {
                throw new Exception(string.Format("{0}: missing expected pixel {1}", context, target));
            }
        }

        // ============================================================
        // 1. MatrixMath Tests
        // ============================================================

        private static void TestMatrixMathModuleExample()
        {
            double[,] a = new double[,]
            {
                { 8.0, 7.0 },
                { 6.0, 10.0 }
            };
            double[,] b = new double[,]
            {
                { 4.0, 3.0 },
                { 2.0, 1.0 }
            };
            double[,] c = MatrixMath.Multiply(a, b);

            AssertEqual(2, c.GetLength(0), "Result row count");
            AssertEqual(2, c.GetLength(1), "Result col count");
            AssertClose(46.0, c[0, 0], "C[0,0]");
            AssertClose(31.0, c[0, 1], "C[0,1]");
            AssertClose(44.0, c[1, 0], "C[1,0]");
            AssertClose(28.0, c[1, 1], "C[1,1]");
        }

        private static void TestMatrixMathRectangularAndValidation()
        {
            double[,] pts = new double[,]
            {
                { 2.0, 3.0, 1.0 },
                { -1.0, 4.0, 1.0 }
            };
            double[,] t = Transform2D.TranslationMatrix(5.0, -2.0);
            double[,] res = MatrixMath.Multiply(pts, t);

            AssertEqual(2, res.GetLength(0), "Batch row count");
            AssertEqual(3, res.GetLength(1), "Batch col count");
            AssertClose(7.0, res[0, 0], "Row 0 X");
            AssertClose(1.0, res[0, 1], "Row 0 Y");
            AssertClose(1.0, res[0, 2], "Row 0 W");
            AssertClose(4.0, res[1, 0], "Row 1 X");
            AssertClose(2.0, res[1, 1], "Row 1 Y");

            bool threw = false;
            try
            {
                MatrixMath.Multiply(new double[2, 2], new double[3, 3]);
            }
            catch (ArgumentException)
            {
                threw = true;
            }
            AssertTrue(threw, "Mismatched dimensions must throw ArgumentException");
        }

        // ============================================================
        // 2. Transform2D Tests
        // ============================================================

        private static void TestTransformTranslationAndScaling()
        {
            Point2D p = new Point2D(3.0, 4.0);
            AssertPoint(8.0, 1.0, Transform2D.ApplyPoint(p, Transform2D.TranslationMatrix(5.0, -3.0)), "Translate");
            AssertPoint(6.0, 12.0, Transform2D.ApplyPoint(p, Transform2D.ScalingMatrix(2.0, 3.0)), "Scale");

            List<Point2D> batch = new List<Point2D>();
            batch.Add(new Point2D(1.0, 2.0));
            batch.Add(new Point2D(4.0, -1.0));
            List<Point2D> moved = Transform2D.ApplyPoints(batch, Transform2D.TranslationMatrix(10.0, 20.0));
            AssertEqual(2, moved.Count, "Batch count");
            AssertPoint(11.0, 22.0, moved[0], "Batch[0]");
            AssertPoint(14.0, 19.0, moved[1], "Batch[1]");

            Segment2D seg = new Segment2D(0.0, 0.0, 2.0, 3.0);
            Segment2D scaledSeg = Transform2D.ApplySegment(seg, Transform2D.ScalingMatrix(3.0, 2.0));
            AssertPoint(0.0, 0.0, scaledSeg.Start, "Segment start");
            AssertPoint(6.0, 6.0, scaledSeg.End, "Segment end");
        }

        private static void TestTransformOriginRotations()
        {
            Point2D p = new Point2D(1.0, 0.0);
            AssertPoint(0.0, 1.0, Transform2D.ApplyPoint(p, Transform2D.RotationMatrix(90.0, false)), "Origin CCW 90");
            AssertPoint(0.0, -1.0, Transform2D.ApplyPoint(p, Transform2D.RotationMatrix(90.0, true)), "Origin CW 90");
            AssertPoint(-1.0, 0.0, Transform2D.ApplyPoint(p, Transform2D.RotationMatrix(180.0, false)), "Origin CCW 180");
            AssertPoint(-1.0, 0.0, Transform2D.ApplyPoint(p, Transform2D.RotationMatrix(180.0, true)), "Origin CW 180");
        }

        private static void TestTransformArbitraryCenterRotation()
        {
            // Center point remains invariant
            double[,] rotCenter = Transform2D.RotationAroundPointMatrix(73.0, false, 2.0, 2.0);
            AssertPoint(2.0, 2.0, Transform2D.ApplyPoint(new Point2D(2.0, 2.0), rotCenter), "Center invariant");

            // (3, 2) rotated 90 deg around (2, 2)
            double[,] rotCcw90 = Transform2D.RotationAroundPointMatrix(90.0, false, 2.0, 2.0);
            double[,] rotCw90 = Transform2D.RotationAroundPointMatrix(90.0, true, 2.0, 2.0);
            AssertPoint(2.0, 3.0, Transform2D.ApplyPoint(new Point2D(3.0, 2.0), rotCcw90), "Arbitrary CCW 90");
            AssertPoint(2.0, 1.0, Transform2D.ApplyPoint(new Point2D(3.0, 2.0), rotCw90), "Arbitrary CW 90");
        }

        private static void TestTransformReflections()
        {
            Point2D p = new Point2D(3.0, 5.0);
            AssertPoint(3.0, -5.0, Transform2D.ApplyPoint(p, Transform2D.ReflectionXMatrix()), "Reflect X");
            AssertPoint(-3.0, 5.0, Transform2D.ApplyPoint(p, Transform2D.ReflectionYMatrix()), "Reflect Y");

            // Vertical axis reflection x = 420 (pitch center line Mirror Tactic)
            double[,] mirrorX = Transform2D.ReflectionAcrossVerticalLineMatrix(420.0);
            Point2D player = new Point2D(200.0, 150.0);
            Point2D mirrored = Transform2D.ApplyPoint(player, mirrorX);
            AssertPoint(640.0, 150.0, mirrored, "Mirror across x=420");
            AssertPoint(200.0, 150.0, Transform2D.ApplyPoint(mirrored, mirrorX), "Double mirror X identity");

            // Horizontal axis reflection y = 270
            double[,] mirrorY = Transform2D.ReflectionAcrossHorizontalLineMatrix(270.0);
            AssertPoint(200.0, 390.0, Transform2D.ApplyPoint(player, mirrorY), "Mirror across y=270");

            // Arbitrary line reflection: (0, 2) across y = x + 1 -> (1, 1)
            double[,] refLine = Transform2D.ReflectionAcrossLineMatrix(1.0, 1.0);
            AssertPoint(1.0, 1.0, Transform2D.ApplyPoint(new Point2D(0.0, 2.0), refLine), "Reflect across y=x+1");

            // Double reflection across arbitrary line y = 2x - 3 returns original point
            double[,] refArb = Transform2D.ReflectionAcrossLineMatrix(2.0, -3.0);
            Point2D orig = new Point2D(-4.0, 7.0);
            Point2D once = Transform2D.ApplyPoint(orig, refArb);
            Point2D twice = Transform2D.ApplyPoint(once, refArb);
            AssertPoint(orig.X, orig.Y, twice, "Double arbitrary reflection identity");
        }

        // ============================================================
        // 3. BresenhamLine Tests
        // ============================================================

        private static void TestBresenhamLineCardinal()
        {
            List<PixelPoint> single = BresenhamLine.Rasterize(7, 9, 7, 9);
            AssertEqual(1, single.Count, "Single point count");
            AssertTrue(single[0] == new PixelPoint(7, 9), "Single point coordinate");

            // Horizontal LR and RL
            List<PixelPoint> hLr = BresenhamLine.Rasterize(2, 5, 10, 5);
            List<PixelPoint> hRl = BresenhamLine.Rasterize(10, 5, 2, 5);
            AssertEqual(9, hLr.Count, "Horizontal LR count");
            AssertEqual(9, hRl.Count, "Horizontal RL count");
            for (int x = 2; x <= 10; x++)
            {
                AssertContains(hLr, new PixelPoint(x, 5), "Horizontal LR");
                AssertContains(hRl, new PixelPoint(x, 5), "Horizontal RL");
            }

            // Vertical TB and BT
            List<PixelPoint> vTb = BresenhamLine.Rasterize(4, 1, 4, 9);
            List<PixelPoint> vBt = BresenhamLine.Rasterize(4, 9, 4, 1);
            AssertEqual(9, vTb.Count, "Vertical TB count");
            AssertEqual(9, vBt.Count, "Vertical BT count");
            for (int y = 1; y <= 9; y++)
            {
                AssertContains(vTb, new PixelPoint(4, y), "Vertical TB");
                AssertContains(vBt, new PixelPoint(4, y), "Vertical BT");
            }
        }

        private static void TestBresenhamLineAllQuadrants()
        {
            int[][] cases = new int[][]
            {
                new int[] { 10, 10, 30, 18 }, // Q1 shallow
                new int[] { 10, 10, 18, 30 }, // Q1 steep
                new int[] { 30, 10, 10, 18 }, // Q2 shallow
                new int[] { 18, 10, 10, 30 }, // Q2 steep
                new int[] { 30, 30, 10, 22 }, // Q3 shallow
                new int[] { 30, 30, 22, 10 }, // Q3 steep
                new int[] { 10, 30, 30, 22 }, // Q4 shallow
                new int[] { 10, 30, 18, 10 }, // Q4 steep
                new int[] { -5, -5, 5, 5 },   // 45 deg diagonal
                new int[] { 5, -5, -5, 5 }    // -45 deg diagonal
            };

            for (int i = 0; i < cases.Length; i++)
            {
                int x1 = cases[i][0];
                int y1 = cases[i][1];
                int x2 = cases[i][2];
                int y2 = cases[i][3];

                List<PixelPoint> pts = BresenhamLine.Rasterize(x1, y1, x2, y2);
                int expectedCount = Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1)) + 1;
                AssertEqual(expectedCount, pts.Count, "Bresenham count case " + i);
                AssertTrue(pts[0] == new PixelPoint(x1, y1), "Bresenham start case " + i);
                AssertTrue(pts[pts.Count - 1] == new PixelPoint(x2, y2), "Bresenham end case " + i);

                for (int k = 1; k < pts.Count; k++)
                {
                    int sx = Math.Abs(pts[k].X - pts[k - 1].X);
                    int sy = Math.Abs(pts[k].Y - pts[k - 1].Y);
                    AssertTrue(sx <= 1 && sy <= 1, "8-connected step check case " + i);
                }
            }
        }

        private static void TestBresenhamLineDashed()
        {
            List<PixelPoint> solid = BresenhamLine.Rasterize(0, 0, 59, 0);
            List<PixelPoint> dashed = BresenhamLine.RasterizeDashed(0, 0, 59, 0, 6, 4);

            AssertEqual(60, solid.Count, "Solid reference count");
            // 60 pixels = 6 cycles of (6 on + 4 off) -> 36 pixels drawn
            AssertEqual(36, dashed.Count, "Dashed pixel count");
            AssertTrue(dashed[0] == new PixelPoint(0, 0), "Dashed starts on");
            AssertTrue(!dashed.Contains(new PixelPoint(6, 0)), "Dashed gap pixel omitted");
            AssertContains(dashed, new PixelPoint(10, 0), "Dashed second dash starts");

            bool threw = false;
            try
            {
                BresenhamLine.RasterizeDashed(0, 0, 10, 0, 0, 4);
            }
            catch (ArgumentOutOfRangeException)
            {
                threw = true;
            }
            AssertTrue(threw, "Zero dashLength must throw");
        }

        // ============================================================
        // 4. BresenhamCircle Tests
        // ============================================================

        private static void TestBresenhamCircle()
        {
            List<PixelPoint> zero = BresenhamCircle.Rasterize(50, 60, 0);
            AssertEqual(1, zero.Count, "r=0 count");
            AssertTrue(zero[0] == new PixelPoint(50, 60), "r=0 center");

            bool threw = false;
            try
            {
                BresenhamCircle.Rasterize(0, 0, -3);
            }
            catch (ArgumentOutOfRangeException)
            {
                threw = true;
            }
            AssertTrue(threw, "Negative radius must throw");

            int[] radii = new int[] { 1, 10, 40 };
            int xc = 100;
            int yc = 80;
            for (int i = 0; i < radii.Length; i++)
            {
                int r = radii[i];
                List<PixelPoint> pts = BresenhamCircle.Rasterize(xc, yc, r);
                AssertTrue(pts.Count >= 4 * r, "Circle pixel count sanity r=" + r);

                AssertContains(pts, new PixelPoint(xc + r, yc), "East r=" + r);
                AssertContains(pts, new PixelPoint(xc - r, yc), "West r=" + r);
                AssertContains(pts, new PixelPoint(xc, yc + r), "South r=" + r);
                AssertContains(pts, new PixelPoint(xc, yc - r), "North r=" + r);

                HashSet<PixelPoint> set = new HashSet<PixelPoint>(pts);
                foreach (PixelPoint p in set)
                {
                    int dx = p.X - xc;
                    int dy = p.Y - yc;
                    double dist = Math.Sqrt((dx * dx) + (dy * dy));
                    AssertTrue(Math.Abs(dist - r) <= 1.0, "Radial tolerance r=" + r);

                    // 8-way symmetry check
                    AssertTrue(set.Contains(new PixelPoint(xc - dx, yc + dy)), "Sym (-dx,+dy)");
                    AssertTrue(set.Contains(new PixelPoint(xc + dx, yc - dy)), "Sym (+dx,-dy)");
                    AssertTrue(set.Contains(new PixelPoint(xc - dx, yc - dy)), "Sym (-dx,-dy)");
                    AssertTrue(set.Contains(new PixelPoint(xc + dy, yc + dx)), "Sym (+dy,+dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc - dy, yc + dx)), "Sym (-dy,+dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc + dy, yc - dx)), "Sym (+dy,-dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc - dy, yc - dx)), "Sym (-dy,-dx)");
                }
            }
        }

        private static void TestBresenhamCircleArc()
        {
            int xc = 100;
            int yc = 100;
            int r = 30;

            // Wrap-around arc across 0 deg: from 315 deg sweep +90 deg -> [-45 deg, +45 deg]
            List<PixelPoint> rightArc = BresenhamCircle.RasterizeArc(xc, yc, r, 315.0, 90.0);
            AssertTrue(rightArc.Count > 0, "Wrap-around arc non-empty");
            AssertContains(rightArc, new PixelPoint(xc + r, yc), "Wrap-around includes 0 deg East");
            AssertTrue(!rightArc.Contains(new PixelPoint(xc - r, yc)), "Wrap-around excludes 180 deg West");

            // Negative sweep equivalence: start 45 deg sweep -90 deg equals start 315 deg sweep +90 deg
            List<PixelPoint> negSweep = BresenhamCircle.RasterizeArc(xc, yc, r, 45.0, -90.0);
            HashSet<PixelPoint> setA = new HashSet<PixelPoint>(rightArc);
            HashSet<PixelPoint> setB = new HashSet<PixelPoint>(negSweep);
            AssertEqual(setA.Count, setB.Count, "Negative sweep unique pixel count matches");
            foreach (PixelPoint p in setA)
            {
                AssertTrue(setB.Contains(p), "Negative sweep pixel match");
            }
        }

        // ============================================================
        // 5. CohenSutherlandClipper Tests
        // ============================================================

        private static void TestCohenSutherlandClipper()
        {
            RectBounds win = new RectBounds(10.0, 10.0, 110.0, 110.0);

            // Trivially accepted
            ClippedSegment acc = CohenSutherlandClipper.Clip(new Segment2D(20.0, 30.0, 90.0, 80.0), win);
            AssertTrue(acc.IsVisible, "Trivial accept visible");
            AssertPoint(20.0, 30.0, acc.Start, "Accept start");
            AssertPoint(90.0, 80.0, acc.End, "Accept end");

            // Trivially rejected (outside left)
            ClippedSegment rej1 = CohenSutherlandClipper.Clip(new Segment2D(0.0, 20.0, 5.0, 90.0), win);
            AssertTrue(!rej1.IsVisible, "Trivial reject left");

            // Non-trivial corner rejection
            ClippedSegment rej2 = CohenSutherlandClipper.Clip(new Segment2D(0.0, 15.0, 15.0, 0.0), win);
            AssertTrue(!rej2.IsVisible, "Corner reject");

            // Single-edge clip (exits right)
            ClippedSegment single = CohenSutherlandClipper.Clip(new Segment2D(60.0, 60.0, 160.0, 60.0), win);
            AssertTrue(single.IsVisible, "Single edge visible");
            AssertPoint(60.0, 60.0, single.Start, "Single start");
            AssertPoint(110.0, 60.0, single.End, "Single end");

            // Double-edge diagonal clip
            ClippedSegment diag = CohenSutherlandClipper.Clip(new Segment2D(0.0, 0.0, 120.0, 120.0), win);
            AssertTrue(diag.IsVisible, "Double diagonal visible");
            AssertPoint(10.0, 10.0, diag.Start, "Diagonal start");
            AssertPoint(110.0, 110.0, diag.End, "Diagonal end");

            // Horizontal clip (left & right)
            ClippedSegment horiz = CohenSutherlandClipper.Clip(new Segment2D(-20.0, 45.0, 200.0, 45.0), win);
            AssertTrue(horiz.IsVisible, "Horizontal clip visible");
            AssertPoint(10.0, 45.0, horiz.Start, "Horizontal start");
            AssertPoint(110.0, 45.0, horiz.End, "Horizontal end");

            // Vertical clip (top & bottom)
            ClippedSegment vert = CohenSutherlandClipper.Clip(new Segment2D(50.0, 0.0, 50.0, 150.0), win);
            AssertTrue(vert.IsVisible, "Vertical clip visible");
            AssertPoint(50.0, 10.0, vert.Start, "Vertical start");
            AssertPoint(50.0, 110.0, vert.End, "Vertical end");
        }

        // ============================================================
        // 6. ViewportMapper Tests
        // ============================================================

        private static void TestViewportMapper()
        {
            // Module example: Window (3,3,24,24), Viewport (2,2,8,8), Object (3,3) -> (2,2)
            RectBounds win = new RectBounds(3.0, 3.0, 24.0, 24.0);
            RectBounds vp = new RectBounds(2.0, 2.0, 8.0, 8.0);

            AssertPoint(2.0, 2.0, ViewportMapper.MapPoint(new Point2D(3.0, 3.0), win, vp), "Module min corner");
            AssertPoint(8.0, 8.0, ViewportMapper.MapPoint(new Point2D(24.0, 24.0), win, vp), "Module max corner");
            AssertPoint(5.0, 5.0, ViewportMapper.MapPoint(new Point2D(13.5, 13.5), win, vp), "Module midpoint");

            Segment2D mappedSeg = ViewportMapper.MapSegment(new Segment2D(3.0, 24.0, 24.0, 3.0), win, vp);
            AssertPoint(2.0, 8.0, mappedSeg.Start, "MapSegment start");
            AssertPoint(8.0, 2.0, mappedSeg.End, "MapSegment end");

            bool threwZeroW = false;
            try
            {
                ViewportMapper.MapPoint(new Point2D(5.0, 5.0), new RectBounds(10.0, 0.0, 10.0, 20.0), vp);
            }
            catch (ArgumentException)
            {
                threwZeroW = true;
            }
            AssertTrue(threwZeroW, "Zero-width window must throw ArgumentException");

            bool threwZeroH = false;
            try
            {
                ViewportMapper.MapPoint(new Point2D(5.0, 5.0), new RectBounds(0.0, 5.0, 20.0, 5.0), vp);
            }
            catch (ArgumentException)
            {
                threwZeroH = true;
            }
            AssertTrue(threwZeroH, "Zero-height window must throw ArgumentException");
        }

        // ============================================================
        // 7. Task 03 Tactical Transform Tests (Arrowheads & Mirror Tactic)
        // ============================================================

        private static void TestArrowHeadRotationGeometry()
        {
            // Horizontal arrow pointing right from (0, 50) -> (100, 50), angle = 0 deg
            Point2D tip = new Point2D(100.0, 50.0);
            double barbLen = 12.0;
            Point2D backTemplate = new Point2D(tip.X - barbLen, tip.Y);

            double[,] rotLeft = Transform2D.RotationAroundPointMatrix(30.0, false, tip.X, tip.Y);
            double[,] rotRight = Transform2D.RotationAroundPointMatrix(-30.0, false, tip.X, tip.Y);
            Point2D leftEnd = Transform2D.ApplyPoint(backTemplate, rotLeft);
            Point2D rightEnd = Transform2D.ApplyPoint(backTemplate, rotRight);

            // Both barbs must have exact length barbLen from tip and symmetric Y around tip.Y
            double distLeft = Math.Sqrt(((leftEnd.X - tip.X) * (leftEnd.X - tip.X)) + ((leftEnd.Y - tip.Y) * (leftEnd.Y - tip.Y)));
            double distRight = Math.Sqrt(((rightEnd.X - tip.X) * (rightEnd.X - tip.X)) + ((rightEnd.Y - tip.Y) * (rightEnd.Y - tip.Y)));
            AssertClose(barbLen, distLeft, "Left barb length");
            AssertClose(barbLen, distRight, "Right barb length");
            AssertTrue(leftEnd.X < tip.X && rightEnd.X < tip.X, "Both barbs point backward behind tip");
            AssertClose(leftEnd.X, rightEnd.X, "Barbs symmetric X");
            AssertClose(tip.Y - leftEnd.Y, rightEnd.Y - tip.Y, "Barbs symmetric Y");
        }

        private static void TestPitchCenterMirrorRoundTrip()
        {
            double pitchCenterX = 450.0;
            double[,] mirrorMtu = Transform2D.ReflectionAcrossVerticalLineMatrix(pitchCenterX);

            List<Point2D> squad = new List<Point2D>();
            squad.Add(new Point2D(120.0, 270.0));
            squad.Add(new Point2D(310.5, 140.25));
            squad.Add(new Point2D(690.0, 410.0));

            Segment2D passArrow = new Segment2D(200.0, 180.0, 520.0, 310.0);

            // First mirror
            List<Point2D> mirroredSquad = Transform2D.ApplyPoints(squad, mirrorMtu);
            Segment2D mirroredArrow = Transform2D.ApplySegment(passArrow, mirrorMtu);

            AssertPoint(780.0, 270.0, mirroredSquad[0], "Mirrored GK");
            AssertPoint(589.5, 140.25, mirroredSquad[1], "Mirrored CM");
            AssertPoint(700.0, 180.0, mirroredArrow.Start, "Mirrored arrow start");
            AssertPoint(380.0, 310.0, mirroredArrow.End, "Mirrored arrow end");

            // Second mirror must restore every coordinate identically
            List<Point2D> restoredSquad = Transform2D.ApplyPoints(mirroredSquad, mirrorMtu);
            Segment2D restoredArrow = Transform2D.ApplySegment(mirroredArrow, mirrorMtu);

            for (int i = 0; i < squad.Count; i++)
            {
                AssertPoint(squad[i].X, squad[i].Y, restoredSquad[i], "Round-trip player " + i);
            }
            AssertPoint(passArrow.Start.X, passArrow.Start.Y, restoredArrow.Start, "Round-trip arrow start");
            AssertPoint(passArrow.End.X, passArrow.End.Y, restoredArrow.End, "Round-trip arrow end");
        }

        // ============================================================
        // 8. Task 04 End-to-End Clip -> ViewportMap Pipeline Test
        // ============================================================

        private static void TestClipThenMapPipelineBounds()
        {
            RectBounds zoomWin = new RectBounds(250.0, 140.0, 600.0, 400.0);
            RectBounds viewport = new RectBounds(3.0, 3.0, 308.0, 186.0);

            List<Segment2D> pitchSegments = new List<Segment2D>();
            // Halfway line crossing top & bottom of zoom window
            pitchSegments.Add(new Segment2D(425.0, 20.0, 425.0, 520.0));
            // Diagonal pass crossing left & right of zoom window
            pitchSegments.Add(new Segment2D(100.0, 180.0, 750.0, 360.0));
            // Fully inside segment
            pitchSegments.Add(new Segment2D(300.0, 200.0, 500.0, 300.0));
            // Fully outside left (should be rejected)
            pitchSegments.Add(new Segment2D(30.0, 50.0, 120.0, 450.0));
            // Fully outside bottom (should be rejected)
            pitchSegments.Add(new Segment2D(200.0, 460.0, 700.0, 510.0));
            // Corner miss (should be rejected)
            pitchSegments.Add(new Segment2D(200.0, 170.0, 270.0, 110.0));

            int visibleCount = 0;
            for (int i = 0; i < pitchSegments.Count; i++)
            {
                ClippedSegment clipped = CohenSutherlandClipper.Clip(pitchSegments[i], zoomWin);
                if (!clipped.IsVisible)
                {
                    continue;
                }

                visibleCount++;
                Segment2D mapped = ViewportMapper.MapSegment(clipped.ToSegment(), zoomWin, viewport);

                AssertTrue(
                    mapped.Start.X >= viewport.XMin - 1e-6 && mapped.Start.X <= viewport.XMax + 1e-6,
                    "Mapped start X within viewport bounds (seg " + i + ")");
                AssertTrue(
                    mapped.Start.Y >= viewport.YMin - 1e-6 && mapped.Start.Y <= viewport.YMax + 1e-6,
                    "Mapped start Y within viewport bounds (seg " + i + ")");
                AssertTrue(
                    mapped.End.X >= viewport.XMin - 1e-6 && mapped.End.X <= viewport.XMax + 1e-6,
                    "Mapped end X within viewport bounds (seg " + i + ")");
                AssertTrue(
                    mapped.End.Y >= viewport.YMin - 1e-6 && mapped.End.Y <= viewport.YMax + 1e-6,
                    "Mapped end Y within viewport bounds (seg " + i + ")");
            }

            // Exactly the first 3 segments intersect zoomWin; the last 3 must be rejected
            AssertEqual(3, visibleCount, "Visible clipped segment count");
        }
    }
}
