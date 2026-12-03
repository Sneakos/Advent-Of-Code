namespace AOC_2022
{
    public class Day12 : Solution
    {
        Dictionary<Location12, int> _visited = [];

        public override string GetPartOneSolution()
        {
            string[] input = TestInput;

            int[,] board = new int[input.Length,input[0].Length];

            Location12 start = new(0, 0);
            Location12 end = new(0, 0);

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

            int total = MoveToGoal(start, end, board, 0);
            
            return total.ToString();
        }

        private int MoveToGoal(Location12 curr, Location12 goal, int[,] board, int steps)
        {
            if (curr.Equals(goal))
            {
                return steps;
            }



            return 0;
        }

        private List<Location12> GetMoves(Location12 loc, int[,] board, int moves)
        {
            List<Location12> locs = [];
            int compare = board[loc.Row, loc.Col];

            Location12 up = new(loc.Row - 1, loc.Col);
            Location12 down = new(loc.Row + 1, loc.Col);
            Location12 left = new(loc.Row, loc.Col - 1);
            Location12 right = new(loc.Row, loc.Col + 1);

            Location12[] locsToCheck = { up, down, left, right};

            foreach(var spot in locsToCheck)
            {
                if (board[spot.Row, spot.Col] <= compare + 1)
                {
                    if (_visited.ContainsKey(spot))
                    {
                        if (_visited[spot] < moves)
                        {
                            continue;
                        }
                    }

                    locs.Add(spot);
                }
            }

            return locs;
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            return total.ToString();
        }
    }

    public class Location12
    {
        public Location12(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public int Row { get; set; }
        public int Col { get; set; }

        public override string ToString()
        {
            return $"({Row},{Col})"
        }

        public override bool Equals(object? obj)
        {
            if (obj is Location12 loc)
            {
                return loc.Row == Row && loc.Col == Col;
            }
            else
            {
                return false;
            }
        }
    }
}