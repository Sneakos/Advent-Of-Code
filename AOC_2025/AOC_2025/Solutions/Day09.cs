using System.Drawing;
using System.Runtime.InteropServices;

namespace AOC_2025
{
    public class Day09 : Solution
    {
        public override string GetPartOneSolution()
        {
            var input = Input;
            long maxArea = 0;

            List<Point> points = [];

            foreach(string line in input)
            {
                var parts = line.Split(",");
                var p = new Point(int.Parse(parts[0]), int.Parse(parts[1]));
                foreach(Point point in points)
                {
                    long length = Math.Abs(point.X - p.X) + 1;
                    long width = Math.Abs(point.Y - p.Y) + 1;
                    long area = length * width;
                    if (area > maxArea)
                    {
                        maxArea = area;
                    }
                }
                points.Add(p);
            }

            return maxArea.ToString();
        }

        public override string GetPartTwoSolution()
        {
            var input = Input;
            long maxArea = 0;

            List<Point> points = [];

            foreach (string line in input)
            {
                var parts = line.Split(",");
                var p = new Point(int.Parse(parts[0]), int.Parse(parts[1]));
                points.Add(p);
            }

            for(int i = 0; i < points.Count; i++)
            {
                Point point1 = points[i];
                for (int j = i + 1; j < points.Count; j++)
                {
                    Point point2 = points[j];
                    long length = Math.Abs(point1.X - point2.X) + 1;
                    long width = Math.Abs(point1.Y - point2.Y) + 1;
                    long area = length * width;
                    if (area > maxArea)
                    {
                        Point check1 = new(point2.X, point1.Y);
                        Point check2 = new(point1.X, point2.Y);

                        bool check1Inside = points.Contains(check1) || PointInPolygon(check1, points);
                        if (check1Inside)
                        {
                            bool check2Inside = points.Contains(check2) || PointInPolygon(check2, points);
                            if (check2Inside)
                            {
                                if (RectangleValid(check1.X, check1.Y, check2.X, check2.Y, points))
                                {
                                    maxArea = area;
                                }
                            }
                        }
                    }
                }
            }

            return maxArea.ToString();
        }

        private bool RectangleValid(int x1, int y1, int x2, int y2, List<Point> poly)
        {
            int rx1 = Math.Min(x1, x2), rx2 = Math.Max(x1, x2);
            int ry1 = Math.Min(y1, y2), ry2 = Math.Max(y1, y2);

            int n = poly.Count;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                var a = poly[j];
                var b = poly[i];

                if (a.X == b.X) // vertical polygon edge
                {
                    int ex = a.X;
                    int ey1 = Math.Min(a.Y, b.Y), ey2 = Math.Max(a.Y, b.Y);

                    // crosses rectangle's vertical span, strictly inside x-range
                    if (ex > rx1 && ex < rx2 && ey1 < ry2 && ey2 > ry1)
                        return false;
                }
                else // horizontal polygon edge
                {
                    int ey = a.Y;
                    int ex1 = Math.Min(a.X, b.X), ex2 = Math.Max(a.X, b.X);

                    if (ey > ry1 && ey < ry2 && ex1 < rx2 && ex2 > rx1)
                        return false;
                }
            }

            return true;
        }

        private bool PointInPolygon(Point point, List<Point> poly)
        {
            if (_checked.ContainsKey(point))
            {
                return _checked[point];
            }

            bool inside = false;
            int n = poly.Count;

            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double xi = poly[i].X, yi = poly[i].Y;
                double xj = poly[j].X, yj = poly[j].Y;

                // Boundary check: point on segment i-j
                if (OnSegment(xi, yi, xj, yj, point.X, point.Y))
                {
                    _checked[point] = true;
                    return true;
                }

                bool intersect = ((yi > point.Y) != (yj > point.Y)) &&
                    (point.X < (xj - xi) * (point.Y - yi) / (yj - yi) + xi);

                if (intersect) inside = !inside;
            }

            _checked.Add(point, inside);
            return inside;
        }

        private bool OnSegment(double xi, double yi, double xj, double yj, double px, double py)
        {
            double cross = (xj - xi) * (py - yi) - (yj - yi) * (px - xi);
            if (Math.Abs(cross) > 1e-9) return false; // not collinear

            double dot = (px - xi) * (px - xj) + (py - yi) * (py - yj);
            return dot <= 0; // between endpoints
        }

        private Dictionary<Point, bool> _checked = [];
    }
}