namespace AOC_2022
{
    public class Day12 : Solution
    {
        Dictionary<Location, int> _visited = [];
        private int _minSteps = int.MaxValue;
        private int _minMINSteps = int.MaxValue;

        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int[,] board = new int[input.Length,input[0].Length];

            Location start = new(0, 0);
            Location end = new(0, 0);

            for(int i = 0; i < input.Length; i++)
            {
                for(int j = 0; j < input[i].Length; j++)
                {
                    char c = input[i][j];
                    int value = c - 'a';
                    if (c == 'S')
                    {
                        value = 0;
                        start = new(i, j);
                    }
                    if (c == 'E')
                    {
                        value = 25;
                        end = new(i, j);
                    }
                    board[i,j] = value;
                }
            }
            _visited.Add(start, 0);
            MoveToGoal(start, end, board, 0);
            
            return _minSteps.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int[,] board = new int[input.Length, input[0].Length];

            List<Location> starts = [];
            Location end = new(0, 0);

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input[i].Length; j++)
                {
                    char c = input[i][j];
                    int value = c - 'a';
                    if (c == 'S' || value == 0)
                    {
                        value = 0;
                        starts.Add(new(i, j));
                    }
                    if (c == 'E')
                    {
                        value = 25;
                        end = new(i, j);
                    }
                    board[i, j] = value;
                }
            }
            foreach(Location start in starts)
            {
                _visited.Clear(); //so ideally I completely rewrite this dictionary so I can use it with future start locations. But like, this still finished in under 30 seconds, so I'm just gonna go with this
                _visited.Add(start, 0);
                MoveToGoal(start, end, board, 0);
                if (_minSteps < _minMINSteps)
                {
                    _minMINSteps = _minSteps;
                }
                _minSteps = int.MaxValue;
            }

            return _minMINSteps.ToString();
        }

        private void MoveToGoal(Location curr, Location goal, int[,] board, int steps)
        {
            if (curr.Equals(goal))
            {
                if (steps < _minSteps)
                {
                    _minSteps = steps;
                }
                return;
            }

            var moves = GetMoves(curr, board, steps);

            if (moves.Count == 0)
            {
                return;
            }

            foreach (var move in moves)
            {
                MoveToGoal(move, goal, board, steps + 1);

            }
        }

        private List<Location> GetMoves(Location loc, int[,] board, int moves)
        {
            List<Location> locs = [];
            int compare = board[loc.Row, loc.Col];

            Location up = new(loc.Row - 1, loc.Col);
            Location down = new(loc.Row + 1, loc.Col);
            Location left = new(loc.Row, loc.Col - 1);
            Location right = new(loc.Row, loc.Col + 1);

            Location[] locsToCheck = { up, down, left, right };

            foreach (var spot in locsToCheck)
            {
                if (spot.Row < 0 || spot.Row >= board.GetLength(0) || spot.Col < 0 || spot.Col >= board.GetLength(1))
                {
                    continue;
                }

                if (board[spot.Row, spot.Col] <= compare + 1)
                {
                    if (_visited.ContainsKey(spot))
                    {
                        if (_visited[spot] <= moves + 1)
                        {
                            continue;
                        }
                        else
                        {
                            _visited[spot] = moves + 1;
                        }
                    }
                    else
                    {
                        _visited.Add(spot, moves + 1);
                    }

                    locs.Add(spot);
                }
            }

            return locs;
        }
    }
}