namespace AOC_2026
{
    public class Day12 : Solution
    {
        Dictionary<char, Room> rooms = [];
        char[,] grid;
        Stack<Room> bufferedRooms = [];

        long maxLength = 0;

        public override string GetPartOneSolution()
        {
            string[] input = TestInput;

            BuildRooms(input);

            int total = int.MaxValue;

            for (int i = 0; i < maxLength; i++)
            {
                int steps = WalkGrid(new(i, 0), new(i-1, -1), 0);
                total = Math.Min(total, steps);
            }

            return total.ToString();
        }

        public int WalkGrid(Location current, Location last, int steps)
        {
            if (current.Col == maxLength - 1)
            {
                return 1;
            }

            char c = grid[current.Row, current.Col];

            if (c != '#' && c != '.')
            {
                c = LoadBuffer(c);
            }

            if (c == '#')
            {
                return 0;
            }
            else
            {
                Location up = new(current.Row - 1, current.Col);
                Location down = new(current.Row + 1, current.Col);
                Location left = new(current.Row, current.Col - 1);
                Location right = new(current.Row, current.Col + 1);

                int totalSteps = 0;

                if (up.Equals(last) == false && up.Row >= 0)
                {
                    totalSteps = WalkGrid(up, current, steps + 1);
                }
                if (down.Equals(last) == false && down.Row < maxLength)
                {
                    totalSteps = WalkGrid(down, current, steps + 1);
                }
                if (left.Equals(last) == false && left.Col >= 0)
                {
                    totalSteps = WalkGrid(left, current, steps + 1);
                }
                if (right.Equals(last) == false && right.Col < maxLength)
                {
                    totalSteps += WalkGrid(right, current, steps + 1);
                }

                return totalSteps;
            }
        }

        public char LoadBuffer(char room)
        {
            bufferedRooms.Push(rooms[room]);
            for (int i = 0; i < 8; i++)
            {                
                room = rooms[room].Recursive[0, 0];
                bufferedRooms.Push(rooms[room]);
            }
            var tmp = rooms[room];
            grid = rooms[room].Mundane;

            PrintBufferGrid();

            return grid[0, 0];
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            return total.ToString();
        }

        private void PrintBufferGrid()
        {
            for(int i = 0; i < grid.GetLength(0); i++)
            {
                for(int j = 0; j < grid.GetLength(1); j++)
                {
                    Console.Write(grid[i, j]);
                }
                Console.WriteLine();
            }
        }

        private void BuildRooms(string[] input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                char r = input[i][6];
                i += 2;
                long length = input[i].Length; //assume it's a square
                rooms[r] = new Room()
                {
                    Recursive = new char[length, length],
                    Mundane = new char[length, length]
                };
                if (maxLength == 0)
                {
                    maxLength = length * length * length * length * length * length * length * length * length * length;
                }
                int row = 0;
                while (input[i].Length > 1)
                {
                    string line = input[i];
                    for (int j = 0; j < line.Length; j++)
                    {
                        rooms[r].Recursive[row, j] = line[j];
                    }
                    i++;
                    row++;
                }
                i++;
                row = 0;
                while (i < input.Length && input[i].Length > 1)
                {
                    string line = input[i];
                    for (int j = 0; j < line.Length; j++)
                    {
                        rooms[r].Mundane[row, j] = line[j];
                    }
                    i++;
                    row++;
                }
                i++;
            }

            grid = rooms['T'].Recursive;
        }
    }

    public class Room
    {
        public char[,] Recursive;
        public char[,] Mundane;
    }
}