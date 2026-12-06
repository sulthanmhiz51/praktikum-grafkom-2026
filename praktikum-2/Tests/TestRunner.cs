using System;
using System.Collections.Generic;
using Praktikum2.Core;

namespace Praktikum2.Tests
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
                RunTest("Line_SinglePoint", new Action(TestLineSinglePoint));
                RunTest("Line_HorizontalBothDirections", new Action(TestLineHorizontal));
                RunTest("Line_VerticalBothDirections", new Action(TestLineVertical));
                RunTest("Line_AllFourQuadrantsAndSlopes", new Action(TestLineAllFourQuadrants));
                RunTest("Circle_RadiusZero", new Action(TestCircleRadiusZero));
                RunTest("Circle_NegativeRadiusThrows", new Action(TestCircleNegativeRadiusThrows));
                RunTest("Circle_PositiveRadiiSymmetryAndDistance", new Action(TestCirclePositiveRadii));

                Console.WriteLine();
                Console.WriteLine(string.Format("Total: {0} passed, {1} failed.", passedCount, failedCount));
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

        private static void AssertContains(List<PixelPoint> points, PixelPoint target, string context)
        {
            if (!points.Contains(target))
            {
                throw new Exception(string.Format("{0}: expected pixel {1} was not found.", context, target));
            }
        }

        private static void TestLineSinglePoint()
        {
            List<PixelPoint> basic = PrimitiveAlgorithms.LineBasic(7, 9, 7, 9);
            List<PixelPoint> dda = PrimitiveAlgorithms.LineDda(7, 9, 7, 9);
            List<PixelPoint> bres = PrimitiveAlgorithms.LineBresenham(7, 9, 7, 9);

            AssertEqual(1, basic.Count, "LineBasic single point count");
            AssertEqual(1, dda.Count, "LineDda single point count");
            AssertEqual(1, bres.Count, "LineBresenham single point count");

            PixelPoint expected = new PixelPoint(7, 9);
            AssertTrue(basic[0] == expected, "LineBasic single point value");
            AssertTrue(dda[0] == expected, "LineDda single point value");
            AssertTrue(bres[0] == expected, "LineBresenham single point value");
        }

        private static void TestLineHorizontal()
        {
            // Kiri ke kanan & kanan ke kiri
            VerifyHorizontalLine("LineBasic LR", PrimitiveAlgorithms.LineBasic(2, 5, 10, 5), 2, 10, 5);
            VerifyHorizontalLine("LineDda LR", PrimitiveAlgorithms.LineDda(2, 5, 10, 5), 2, 10, 5);
            VerifyHorizontalLine("LineBresenham LR", PrimitiveAlgorithms.LineBresenham(2, 5, 10, 5), 2, 10, 5);

            VerifyHorizontalLine("LineBasic RL", PrimitiveAlgorithms.LineBasic(10, 5, 2, 5), 2, 10, 5);
            VerifyHorizontalLine("LineDda RL", PrimitiveAlgorithms.LineDda(10, 5, 2, 5), 2, 10, 5);
            VerifyHorizontalLine("LineBresenham RL", PrimitiveAlgorithms.LineBresenham(10, 5, 2, 5), 2, 10, 5);
        }

        private static void VerifyHorizontalLine(string label, List<PixelPoint> pts, int minX, int maxX, int y)
        {
            AssertEqual((maxX - minX) + 1, pts.Count, label + " pixel count");
            for (int x = minX; x <= maxX; x++)
            {
                AssertContains(pts, new PixelPoint(x, y), label);
            }
        }

        private static void TestLineVertical()
        {
            // Atas ke bawah & bawah ke atas (menguji aman dari division by zero)
            VerifyVerticalLine("LineBasic TB", PrimitiveAlgorithms.LineBasic(4, 1, 4, 9), 4, 1, 9);
            VerifyVerticalLine("LineDda TB", PrimitiveAlgorithms.LineDda(4, 1, 4, 9), 4, 1, 9);
            VerifyVerticalLine("LineBresenham TB", PrimitiveAlgorithms.LineBresenham(4, 1, 4, 9), 4, 1, 9);

            VerifyVerticalLine("LineBasic BT", PrimitiveAlgorithms.LineBasic(4, 9, 4, 1), 4, 1, 9);
            VerifyVerticalLine("LineDda BT", PrimitiveAlgorithms.LineDda(4, 9, 4, 1), 4, 1, 9);
            VerifyVerticalLine("LineBresenham BT", PrimitiveAlgorithms.LineBresenham(4, 9, 4, 1), 4, 1, 9);
        }

        private static void VerifyVerticalLine(string label, List<PixelPoint> pts, int x, int minY, int maxY)
        {
            AssertEqual((maxY - minY) + 1, pts.Count, label + " pixel count");
            for (int y = minY; y <= maxY; y++)
            {
                AssertContains(pts, new PixelPoint(x, y), label);
            }
        }

        private static void TestLineAllFourQuadrants()
        {
            int[][] cases = new int[][]
            {
                // Kuadran I (+dx, +dy): landai dan curam
                new int[] { 10, 10, 30, 18 },
                new int[] { 10, 10, 18, 30 },
                // Kuadran II (-dx, +dy): landai dan curam
                new int[] { 30, 10, 10, 18 },
                new int[] { 18, 10, 10, 30 },
                // Kuadran III (-dx, -dy): landai dan curam
                new int[] { 30, 30, 10, 22 },
                new int[] { 30, 30, 22, 10 },
                // Kuadran IV (+dx, -dy): landai dan curam
                new int[] { 10, 30, 30, 22 },
                new int[] { 10, 30, 18, 10 },
                // Diagonal 45 derajat
                new int[] { -5, -5, 5, 5 },
                new int[] { 5, -5, -5, 5 }
            };

            for (int i = 0; i < cases.Length; i++)
            {
                int x1 = cases[i][0];
                int y1 = cases[i][1];
                int x2 = cases[i][2];
                int y2 = cases[i][3];

                PixelPoint start = new PixelPoint(x1, y1);
                PixelPoint end = new PixelPoint(x2, y2);
                int expectedDominantCount = Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1)) + 1;

                List<PixelPoint> basic = PrimitiveAlgorithms.LineBasic(x1, y1, x2, y2);
                List<PixelPoint> dda = PrimitiveAlgorithms.LineDda(x1, y1, x2, y2);
                List<PixelPoint> bres = PrimitiveAlgorithms.LineBresenham(x1, y1, x2, y2);

                AssertContains(basic, start, "LineBasic start");
                AssertContains(basic, end, "LineBasic end");
                AssertEqual(Math.Abs(x2 - x1) + 1, basic.Count, "LineBasic X-step count");

                AssertContains(dda, start, "LineDda start");
                AssertContains(dda, end, "LineDda end");
                AssertEqual(expectedDominantCount, dda.Count, "LineDda count");

                AssertContains(bres, start, "LineBresenham start");
                AssertContains(bres, end, "LineBresenham end");
                AssertEqual(expectedDominantCount, bres.Count, "LineBresenham count");

                // Pastikan langkah Bresenham selalu terhubung 8-tetangga (|dx|<=1 dan |dy|<=1)
                for (int k = 1; k < bres.Count; k++)
                {
                    int stepX = Math.Abs(bres[k].X - bres[k - 1].X);
                    int stepY = Math.Abs(bres[k].Y - bres[k - 1].Y);
                    AssertTrue(stepX <= 1 && stepY <= 1, "Bresenham 8-connected step check");
                }
            }
        }

        private static void TestCircleRadiusZero()
        {
            PixelPoint center = new PixelPoint(50, 60);

            List<PixelPoint> basic = PrimitiveAlgorithms.CircleBasic(50, 60, 0);
            List<PixelPoint> polar = PrimitiveAlgorithms.CirclePolar(50, 60, 0);
            List<PixelPoint> bres = PrimitiveAlgorithms.CircleBresenham(50, 60, 0);

            AssertEqual(1, basic.Count, "CircleBasic r=0 count");
            AssertEqual(1, polar.Count, "CirclePolar r=0 count");
            AssertEqual(1, bres.Count, "CircleBresenham r=0 count");

            AssertTrue(basic[0] == center, "CircleBasic r=0 center");
            AssertTrue(polar[0] == center, "CirclePolar r=0 center");
            AssertTrue(bres[0] == center, "CircleBresenham r=0 center");
        }

        private static void TestCircleNegativeRadiusThrows()
        {
            AssertThrowsArgumentOutOfRange("CircleBasic", delegate { PrimitiveAlgorithms.CircleBasic(0, 0, -1); });
            AssertThrowsArgumentOutOfRange("CirclePolar", delegate { PrimitiveAlgorithms.CirclePolar(0, 0, -5); });
            AssertThrowsArgumentOutOfRange("CircleBresenham", delegate { PrimitiveAlgorithms.CircleBresenham(0, 0, -10); });
        }

        private static void AssertThrowsArgumentOutOfRange(string name, Action action)
        {
            bool threw = false;
            try
            {
                action();
            }
            catch (ArgumentOutOfRangeException)
            {
                threw = true;
            }
            AssertTrue(threw, name + " must throw ArgumentOutOfRangeException for negative radius");
        }

        private static void TestCirclePositiveRadii()
        {
            int[] radii = new int[] { 1, 10, 40 };
            int xc = 100;
            int yc = 80;

            for (int i = 0; i < radii.Length; i++)
            {
                int r = radii[i];
                List<PixelPoint> basic = PrimitiveAlgorithms.CircleBasic(xc, yc, r);
                List<PixelPoint> polar = PrimitiveAlgorithms.CirclePolar(xc, yc, r);
                List<PixelPoint> bres = PrimitiveAlgorithms.CircleBresenham(xc, yc, r);

                // Pemeriksaan jumlah piksel minimum
                AssertTrue(basic.Count >= 4 * r, "CircleBasic pixel count sanity");
                AssertTrue(polar.Count >= 360, "CirclePolar pixel count sanity");
                AssertTrue(bres.Count >= 4 * r, "CircleBresenham pixel count sanity");

                // Pastikan 4 titik kardinal ada di semua algoritma
                VerifyCardinalPoints("CircleBasic r=" + r, basic, xc, yc, r);
                VerifyCardinalPoints("CirclePolar r=" + r, polar, xc, yc, r);
                VerifyCardinalPoints("CircleBresenham r=" + r, bres, xc, yc, r);

                // Pastikan setiap piksel berada dekat keliling radius (|dist - r| <= 1.0)
                VerifyCircleRadialTolerance("CircleBasic r=" + r, basic, xc, yc, r);
                VerifyCircleRadialTolerance("CirclePolar r=" + r, polar, xc, yc, r);
                VerifyCircleRadialTolerance("CircleBresenham r=" + r, bres, xc, yc, r);

                // Verifikasi simetri 4-arah untuk Dasar dan simetri 8-arah untuk Polar & Bresenham
                VerifySymmetry("CircleBasic r=" + r, basic, xc, yc, false);
                VerifySymmetry("CirclePolar r=" + r, polar, xc, yc, true);
                VerifySymmetry("CircleBresenham r=" + r, bres, xc, yc, true);
            }
        }

        private static void VerifyCardinalPoints(string label, List<PixelPoint> pts, int xc, int yc, int r)
        {
            AssertContains(pts, new PixelPoint(xc + r, yc), label + " East");
            AssertContains(pts, new PixelPoint(xc - r, yc), label + " West");
            AssertContains(pts, new PixelPoint(xc, yc + r), label + " South");
            AssertContains(pts, new PixelPoint(xc, yc - r), label + " North");
        }

        private static void VerifyCircleRadialTolerance(string label, List<PixelPoint> pts, int xc, int yc, int r)
        {
            for (int i = 0; i < pts.Count; i++)
            {
                double dx = pts[i].X - xc;
                double dy = pts[i].Y - yc;
                double dist = Math.Sqrt((dx * dx) + (dy * dy));
                AssertTrue(
                    Math.Abs(dist - r) <= 1.0,
                    string.Format("{0}: pixel {1} distance {2:F2} deviates from radius {3}", label, pts[i], dist, r));
            }
        }

        private static void VerifySymmetry(string label, List<PixelPoint> pts, int xc, int yc, bool eightWay)
        {
            HashSet<PixelPoint> set = new HashSet<PixelPoint>(pts);
            foreach (PixelPoint p in set)
            {
                int dx = p.X - xc;
                int dy = p.Y - yc;

                AssertTrue(set.Contains(new PixelPoint(xc - dx, yc + dy)), label + " missing X-mirror");
                AssertTrue(set.Contains(new PixelPoint(xc + dx, yc - dy)), label + " missing Y-mirror");
                AssertTrue(set.Contains(new PixelPoint(xc - dx, yc - dy)), label + " missing origin-mirror");

                if (eightWay)
                {
                    AssertTrue(set.Contains(new PixelPoint(xc + dy, yc + dx)), label + " missing 8-way (+dy,+dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc - dy, yc + dx)), label + " missing 8-way (-dy,+dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc + dy, yc - dx)), label + " missing 8-way (+dy,-dx)");
                    AssertTrue(set.Contains(new PixelPoint(xc - dy, yc - dx)), label + " missing 8-way (-dy,-dx)");
                }
            }
        }
    }
}
