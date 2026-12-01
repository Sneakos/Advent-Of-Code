namespace AOC_2023
{
    public class Day10 : Solution
    {
        private List<List<Paths>> board = [];
        private List<Point> bounds = [];
        HashSet<Point> winners = [];
        List<int[]> vertexes = [];

        public override string GetPartOneSolution()
        {
            string[] input = Input;

            Point startingSpot = LoadBoard(input);
            Point currPoint = GetFirstMove(startingSpot, input).Item1;
            Point lastPoint = startingSpot;
            int total = 1;

            while (currPoint.Equals(startingSpot) == false)
            {
                Point temp = currPoint;
                currPoint = board[currPoint.Row][currPoint.Col].GetNextSpot(lastPoint);
                lastPoint = temp;
                total++;
            }

            return (total / 2).ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            Point startingSpot = LoadBoard(input);
            bounds.Add(startingSpot);
            var firstMove = GetFirstMove(startingSpot, input);
            Point currPoint = firstMove.Item1;
            Direction dir = firstMove.Item2;
            Point lastPoint = startingSpot;
            List<char> verts = ['L', 'J', '7', 'F'];

            while (currPoint.Equals(startingSpot) == false)
            {
                Point temp = currPoint;
                if (verts.Contains(input[temp.Row][temp.Col]))
                {
                    vertexes.Add([temp.Col, temp.Row]);
                }

                bounds.Add(currPoint);
                currPoint = board[currPoint.Row][currPoint.Col].GetNextSpot(lastPoint);
                lastPoint = temp;
            }

            char s = GetStartingCharacter(dir, lastPoint, currPoint);
            if (s == 'J' || s == 'F' || s == 'L' || s == '7')
            {
                vertexes.Insert(0, [startingSpot.Col, startingSpot.Row]);
            }

            TestPointsWithRayTest(input);
            PrintBoard(input, s);

            return winners.Count.ToString();
        }

        private bool TestPointsWithRayTest(string[] input)
        {
            int[][] shape = new int[vertexes.Count][];

            for(int i = 0; i < vertexes.Count; i++)
            {
                shape[i] = vertexes[i];
            }

            for(int i = 0;  i < input.Length; i++)
            {
                for(int j = 0; j < input[i].Length; j++)
                {
                    Point checkPoint = new(i, j);
                    if (bounds.Contains(checkPoint)) continue;
                    if (Contains(shape, [j, i]))
                    {
                        winners.Add(checkPoint);
                    }
                }
            }

            return true;
        }

        private bool Intersects(int[] A, int[] B, double[] P)
        {
            if (A[1] > B[1])
                return Intersects(B, A, P);

            if (P[1] == A[1] || P[1] == B[1])
                P[1] += 0.0001;

            if (P[1] > B[1] || P[1] < A[1] || P[0] >= Math.Max(A[0], B[0]))
                return false;

            if (P[0] < Math.Min(A[0], B[0]))
                return true;

            double red = (P[1] - A[1]) / (P[0] - A[0]);
            double blue = (B[1] - A[1]) / (B[0] - A[0]);
            return red >= blue;
        }

        private bool Contains(int[][] shape, double[] pnt)
        {
            bool inside = false;
            int len = shape.Length;
            for (int i = 0; i < len; i++)
            {
                if (Intersects(shape[i], shape[(i + 1) % len], pnt))
                    inside = !inside;
            }
            return inside;
        }

        private (Point, Direction) GetFirstMove(Point startingSpot, string[] input)
        {
            int maxRows = input.Length;
            int maxCols = input[0].Length;

            Point northPoint = new(startingSpot.Row - 1, startingSpot.Col);

            if (northPoint.Valid(maxRows, maxCols))
            {
                char north = input[northPoint.Row][northPoint.Col];
                if (north == '|' || north == '7' || north == 'F')
                {
                    return (northPoint, Direction.North);
                }
            }

            Point eastPoint = new(startingSpot.Row, startingSpot.Col + 1);
            if (eastPoint.Valid(maxRows, maxCols))
            {
                char east = input[eastPoint.Row][eastPoint.Col];
                if (east == '-' || east == 'J' || east == '7')
                {
                    return (eastPoint, Direction.East);
                }
            }


            Point southPoint = new(startingSpot.Row + 1, startingSpot.Col);
            if (southPoint.Valid(maxRows, maxCols))
            {
                char south = input[southPoint.Row][southPoint.Col];
                if (south == '|' || south == 'L' || south == 'J')
                {
                    return (southPoint, Direction.South);
                }
            }

            Point westPoint = new(startingSpot.Row, startingSpot.Col - 1);
            if (westPoint.Valid(maxRows, maxCols))
            {
                char west = input[westPoint.Row][westPoint.Col];
                if (west == '-' || west == 'L' || west == 'F')
                {
                    return (westPoint, Direction.West);
                }
            }

            return (startingSpot, Direction.North);
        }

        private Point LoadBoard(string[] input)
        {
            Point startingPoint = new(0, 0);

            for (int i = 0; i < input.Length; i++)
            {
                board.Add([]);
                for (int j = 0; j < input[i].Length; j++)
                {
                    char spot = input[i][j];
                    Paths paths = new(new(i, j), new(i, j));

                    switch (spot)
                    {
                        case '|':
                            paths.Option1.Row = i - 1; paths.Option2.Row = i + 1;
                            break;
                        case '-':
                            paths.Option1.Col = j - 1; paths.Option2.Col = j + 1;
                            break;
                        case 'L':
                            paths.Option1.Row = i - 1; paths.Option2.Col = j + 1;
                            break;
                        case 'J':
                            paths.Option1.Row = i - 1; paths.Option2.Col = j - 1;
                            break;
                        case '7':
                            paths.Option1.Row = i + 1; paths.Option2.Col = j - 1; 
                            break;
                        case 'F':
                            paths.Option1.Row = i + 1; paths.Option2.Col = j + 1;
                            break;
                        case 'S':
                            startingPoint.Row = i; startingPoint.Col = j;
                            break;
                    }

                    board[i].Add(paths);
                }
            }

            return startingPoint;
        }

        private void PrintBoard(string[] input, char startingChar)
        {
            Console.Clear();
            for (int i = 0; i < input.Length; i++)
            {
                string line = "";
                for (int j = 0; j < input[i].Length; j++)
                {
                    char c = input[i][j];
                    if (c == 'S') c = startingChar;
                    Point check = new(i, j);
                    if (winners.Contains(check))
                    {
                        line += "I";
                    }
                    else
                    {
                        if (bounds.Contains(check))
                        {
                            switch (c)
                            {
                                case 'L': line += "└"; break;
                                case 'J': line += "┘"; break;
                                case '7': line += "┐"; break;
                                case 'F': line += "┌"; break;
                                case '|': line += "│"; break;
                                case '-': line += "─"; break;
                                default: line += c; break;
                            }
                        }
                        else
                        {
                            line += '.';
                        }
                    }
                }
                Console.WriteLine(line);
            }
        }

        private char GetStartingCharacter(Direction dir1, Point lastPoint, Point currPoint)
        {
            Direction dir2;
            if (lastPoint.Row < currPoint.Row)
            {
                dir2 = Direction.South;
            }
            else if (lastPoint.Row > currPoint.Row)
            {
                dir2 = Direction.North;
            }
            else if (lastPoint.Col < currPoint.Col)
            {
                dir2 = Direction.East;
            }
            else
            {
                dir2 = Direction.West;
            }

            if (dir1 == Direction.North)
            {
                if (dir2 == Direction.East)
                {
                    return 'J';
                }
                else if (dir2 == Direction.West)
                {
                    return 'L';
                }
            }
            if (dir1 == Direction.East)
            {
                if (dir2 == Direction.North)
                {
                    return 'F';
                }
                else if (dir2 == Direction.South)
                {
                    return 'L';
                }
            }
            if (dir1 == Direction.South)
            {
                if (dir2 == Direction.East)
                {
                    return '7';
                }
                else if (dir2 == Direction.West)
                {
                    return 'F';
                }
            }
            if (dir1 == Direction.West)
            {
                if (dir2 == Direction.North)
                {
                    return '7';
                }
                else if (dir2 == Direction.South)
                {
                    return 'J';
                }
            }

            return 'S';
        }
    }

    public class Paths(Point option1, Point option2)
    {
        public Point Option1 = option1;
        public Point Option2 = option2;

        public Point GetNextSpot(Point currentSpot)
        {
            if (currentSpot.Equals(Option1))
            {
                return Option2;
            }

            return Option1;
        }

        public override string ToString()
        {
            return $"({Option1}, {Option2})";
        }
    }

    public enum Direction
    {
        North,
        East,
        South,
        West
    }
}