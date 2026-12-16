using System.Numerics;

namespace AOC_2026
{
    public class Day10 : Solution
    {
        int[,] grid;
        Dictionary<Location, int> moveCache = [];
        List<List<int>> robotPaths = [];

        public override string GetPartOneSolution()
        {
            string[] input = Input;

            List<string> board = [];
            long total = 1;
            bool startedRegion = false;
            for(int i = 0; i < input.Length; i++)
            {
                string line = input[i];
                board.Add(line);
                if (line.Count(x => x == '#') == line.Length)
                {
                    if (startedRegion)
                    {
                        int moves = SolveRegion(board);
                        total *= moves;
                        i += 1;
                        startedRegion = false;
                        board = [];
                    }
                    else
                    {
                        startedRegion = true;
                    }
                }
            }

            return total.ToString();
        }

        private int SolveRegion(List<string> board)
        {
            moveCache = [];
            robotPaths = [];
            grid = new int[board.Count, board[0].Length];

            List<Location> robots = [];

            for (int i = 0; i < board.Count; i++)
            {
                for (int j = 0; j < board[i].Length; j++)
                {
                    if (board[i][j] == '#')
                    {
                        grid[i, j] = 1;
                    }
                    else if (board[i][j] == '.')
                    {
                        grid[i, j] = 0;
                    }
                    else if (board[i][j] == '@')
                    {
                        grid[i, j] = 0;
                        robots.Add(new Location(i, j));
                    }
                    else if (board[i][j] == 'S')
                    {
                        grid[i, j] = 2;
                    }
                }
            }

            int total = 0;

            for (int i = 0; i < robots.Count; i++)
            {
                robotPaths.Add([]);
                GetMovesToSolution(i, robots[i], new(-1, -1), 0);
                int best = robotPaths[i].Min();
                total += best;
            }

            return total;
        }

        //I don't think my memoization is doing much here...
        public int GetMovesToSolution(int robot, Location currentLocation, Location lastLocation, int totalMoves)
        {
            if (moveCache.TryGetValue(currentLocation, out int cachedMoves))
            {
                if (cachedMoves != -1)
                {
                    return cachedMoves;
                }
                else
                {
                    return 0;
                }
            }

            if (grid[currentLocation.Row, currentLocation.Col] == 2)
            {
                moveCache[currentLocation] = totalMoves;
                robotPaths[robot].Add(totalMoves);
                return 1;
            }

            List<Location> moves = GetMoves(currentLocation, lastLocation);

            if (moves.Count == 0)
            {
                moveCache[currentLocation] = -1;
                return 0;
            }

            int movesToEnd = 0;

            foreach(Location move in moves)
            {
                int moveCount = GetMovesToSolution(robot, move, currentLocation, totalMoves + 1);

                if (moveCount <= 0)
                {
                    continue;
                }
                else if (moveCount < movesToEnd || movesToEnd == 0)
                {
                    movesToEnd = moveCount;
                }
            }

            if (movesToEnd == 0)
            {
                moveCache[currentLocation] = -1;
            }
            else
            {
                if (moveCache.TryGetValue(currentLocation, out int cachedMoveCount))
                {
                    if (movesToEnd < cachedMoveCount)
                    {
                        moveCache[currentLocation] = movesToEnd;
                    }
                }
                else
                {
                    moveCache[currentLocation] = movesToEnd;
                }
            }

            return movesToEnd;
        }

        public List<Location> GetMoves(Location startingLocation, Location lastLocation)
        {
            List<Location> moves = [];

            Location above = new(startingLocation.Row - 1, startingLocation.Col);
            Location below = new(startingLocation.Row + 1, startingLocation.Col);
            Location left = new(startingLocation.Row, startingLocation.Col - 1);
            Location right = new(startingLocation.Row, startingLocation.Col + 1);

            List<Location> checkLocations = [above, below, left, right];

            foreach(Location location in checkLocations)
            {
                if (moveCache.TryGetValue(location, out int cachedMoves))
                {
                    if (cachedMoves == -1)
                    {
                        continue;
                    }
                }
                else
                {
                    if (location.Equals(lastLocation) == false && location.Row >= 0 && location.Row < grid.GetLength(0) && location.Col >= 0 && location.Col < grid.GetLength(1) && (grid[location.Row, location.Col] == 0 || grid[location.Row, location.Col] == 2))
                    {
                        moves.Add(location);
                    }
                }
            }

            return moves;
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            return total.ToString();
        }
    }
}