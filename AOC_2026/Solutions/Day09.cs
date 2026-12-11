namespace AOC_2026
{
    public class Day09 : Solution
    {
        List<(Location, char)> badLocs = [];
        Dictionary<Location, char> goodLocs = [];

        public override string GetPartOneSolution()
        {
            string[] input = TestInput;

            char[,] board = ConvertInputToCharArr(input);

            SolveBoardPartOne(board);

            long total = GetMicroseconds(board);

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            char[,] board = ConvertInputToCharArr(input);

            SolveBoardPartOne(board);

            Location startLocation = new(0, 0);
            bool found = false;

            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] == '.')
                    {
                        startLocation = new(i, j);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }

            SolveBoardPartTwo(board, startLocation, 0);

            PrintBoard(board, true);

            long total = GetMicroseconds(board);

            return total.ToString();
        }

        private void SolveBoardPartOne(char[,] board)
        {
            int changes = 1;

            while (changes > 0)
            {
                changes = 0;
                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        if (board[i, j] == '.')
                        {
                            ValidMoves validMoves = GetValidMoves(i, j, board);
                            char move = validMoves.GetMove();
                            if (board[i, j] != move)
                            {
                                board[i, j] = move;
                                changes++;
                            }
                        }
                    }
                }
            }
        }

        public LoopResult SolveBoardPartTwo(char[,] board, Location currLoc, int depth)
        {
            List<char> validChars;
            if (goodLocs.ContainsKey(currLoc))
            {
                validChars = [goodLocs[currLoc]];
            }
            else
            {
                ValidMoves moves = GetValidMoves(currLoc.Row, currLoc.Col, board, false);
                validChars = moves.GetAllMoves();
            }
            LoopResult result = new();
            if(validChars.Count == 0)
            {
                result.NoValidSpots = true;
                return result;
            }

            foreach(char c in validChars)
            {
                var checking = (currLoc, c);
                char before = board[currLoc.Row, currLoc.Col];
                board[currLoc.Row, currLoc.Col] = c;
                result = CheckLoop(board);

                if (result.HitDot)
                {
                    Location nextToCheck = result.HitDotLocation;

                    result = SolveBoardPartTwo(board, nextToCheck, depth+1);

                    if (result.Valid) break;
                }
                else if (result.Valid)
                {
                    break;
                }
                if (result.SmallLoop)
                {
                    //PrintBoard(board);
                    bool dots = CheckForDots(currLoc, board);
                    if (!dots)
                    {
                        goodLocs[currLoc] = c;
                    }
                }

                board[currLoc.Row, currLoc.Col] = before;
            }

            return result;
        }

        private bool CheckForDots(Location loc, char[,] board)
        {
            if (loc.Row - 1 >= 0 && board[loc.Row - 1, loc.Col] == '.')
                return true;
            if (loc.Row + 1 < board.GetLength(0) && board[loc.Row + 1, loc.Col] == '.')
                return true;
            if (loc.Col - 1 >= 0 && board[loc.Row, loc.Col - 1] == '.')
                return true;
            if (loc.Col + 1 < board.GetLength(1) && board[loc.Row, loc.Col + 1] == '.')
                return true;

            return false;
        }

        private long GetMicroseconds(char[,] board)
        {
            Dictionary<char, long> traces = new() { { '|', 2 }, { '-', 3 }, { 'F', 5 },
                                                    { '7', 7 }, { 'L', 11 }, { 'J', 13 } };
            long seconds = 0;
            long topPosFactor = 0;
            for (int i = 0; i < board.GetLength(0); i++)
            {
                long leftPosFactor = 0;
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] != '.' && board[i, j] != '#')
                    {
                        seconds += traces[board[i, j]] * (1 + topPosFactor + leftPosFactor);
                    }
                    leftPosFactor += 1000;
                }
                topPosFactor++;
            }
            return seconds;
        }

        private ValidMoves GetValidMoves(int i, int j, char[,] board, bool removeAmbiguous = true)
        {
            ValidMoves validMoves = new ValidMoves();
            bool[] dots = [false, false, false, false]; //up, down, left, right
            int validMoveCount = 0;

            //up
            if (i - 1 >= 0)
            {
                char upChar = board[i - 1, j];
                if (upChar == 'F' || upChar == '7' || upChar == '|' || upChar == '.')
                {
                    validMoveCount++;
                    validMoves.Up = true;
                    if (upChar == '.')
                    {
                        validMoves.UpDot = true;
                        dots[0] = true;
                    }
                }
            }

            //down
            if (i + 1 < board.GetLength(0))
            {
                char downChar = board[i + 1, j];
                if (downChar == 'L' || downChar == 'J' || downChar == '|' || downChar == '.')
                {
                    validMoveCount++;
                    validMoves.Down = true;
                    if (downChar == '.')
                    {
                        validMoves.DownDot = true;
                        dots[1] = true;
                    }
                }
            }

            //left
            if (j - 1 >= 0)
            {
                char leftChar = board[i, j - 1];
                if (leftChar == 'F' || leftChar == 'L' || leftChar == '-' || leftChar == '.')
                {
                    validMoveCount++;
                    validMoves.Left = true;
                    if (leftChar == '.')
                    {
                        validMoves.LeftDot = true;
                        dots[2] = true;
                    }
                }
            }

            //right
            if (j + 1 < board.GetLength(1))
            {
                char rightChar = board[i, j + 1];
                if (rightChar == 'J' || rightChar == '7' || rightChar == '-' || rightChar == '.')
                {
                    validMoveCount++;
                    validMoves.Right = true;
                    if (rightChar == '.')
                    {
                        validMoves.RightDot = true;
                        dots[3] = true;
                    }
                }
            }

            if (removeAmbiguous)
            {
                //if there's more than 2 valid moves, remove any ambiguous moves
                if (validMoveCount == 3 && dots.Count(x => x) == 1 ||
                    validMoveCount == 4 && dots.Count(x => x) == 2)
                {
                    if (dots[0]) validMoves.Up = false;
                    if (dots[1]) validMoves.Down = false;
                    if (dots[2]) validMoves.Left = false;
                    if (dots[3]) validMoves.Right = false;
                }
            }

            return validMoves;
        }

        private char[,] ConvertInputToCharArr(string[] input)
        {
            char[,] board = new char[input.Length, input[0].Length];

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input[i].Length; j++)
                {
                    board[i, j] = input[i][j];
                }
            }

            return board;
        }

        private void PrintBoard(char[,] board, bool swap = false)
        {
            Dictionary<char, char> swaps = new() { { '|', '|' }, { '-', '─' }, { 'F', '┌'  },
                                                   { '7', '┐' }, { 'L', '└' }, { 'J', '┘' },
                                                   { '#', '#' }, { '.', '.' }  };

            //Console.Clear();
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (swap)
                        Console.Write(swaps[board[i, j]]);
                    else
                        Console.Write(board[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public LoopResult CheckLoop(char[,] board)
        {
            int targetCount = 0;
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] != '#')
                    {
                        targetCount++;
                    }
                }
            }

            LoopResult result = new();
            Location invalid = new(-1, -1);

            Location start = new(0, 0);
            Location last = start;
            Location walker = GetNextStep(last, start, board);
            List<Location> travelledSpots = [start, walker];
            while (true)
            {
                Location nextStep = GetNextStep(last, walker, board);

                if (nextStep.Equals(invalid)) //we hit an obstruction
                {
                    result.HitObstruction = true;
                    break;
                }
                if (nextStep.Equals(walker)) //we are a dot
                {
                    result.HitDot = true;
                    result.HitDotLocation = walker;
                    break;
                }
                if (BoundsCheck(nextStep, board) == false)
                {
                    result.OutOfBounds = true;
                    break;
                }
                
                if (travelledSpots.Contains(nextStep))
                {
                    break;
                }
                travelledSpots.Add(nextStep);
                last = walker;
                walker = nextStep;
            }

            if (result.HitDot == false && result.HitObstruction == false)
            {
                result.SmallLoop = travelledSpots.Count < targetCount;
            }

            return result;
        }

        private Location GetNextStep(Location last, Location from, char[,] board)
        {
            Location temp1 = new(from.Row, from.Col);
            Location temp2 = new(from.Row, from.Col);
            switch (board[from.Row, from.Col])
            {
                case 'F':
                    temp1.Row += 1;
                    temp2.Col += 1;
                    break;
                case '7':
                    temp1.Row += 1;
                    temp2.Col -= 1;
                    break;
                case 'L':
                    temp1.Row -= 1;
                    temp2.Col += 1;
                    break;
                case 'J':
                    temp1.Row -= 1;
                    temp2.Col -= 1;
                    break;
                case '-':
                    temp1.Col += 1;
                    temp2.Col -= 1;
                    break;
                case '|':
                    temp1.Row += 1;
                    temp2.Row -= 1;
                    break;
                case '#':
                    return new(-1, -1);
                default:
                    return from;
            }

            if (last.Equals(temp1))
            {
                return temp2;
            }
            else
            {
                return temp1;
            }
        }

        private bool BoundsCheck(Location location, char[,] board)
        {
            if (location.Row < 0 || location.Row >= board.GetLength(0) ||
                location.Col < 0 || location.Col >= board.GetLength(1))
            {
                return false;
            }
            return true;
        }
    }

    public class ValidMoves
    {
        public bool Up { get; set; }
        public bool Down { get; set; }
        public bool Left { get; set; }
        public bool Right { get; set; }

        //for use in part two
        public bool UpDot { get; set; }
        public bool DownDot { get; set; }
        public bool LeftDot { get; set; }
        public bool RightDot { get; set; }

        public ValidMoves()
        {
            Up = false;
            Down = false;
            Left = false;
            Right = false;
        }

        public int ValidMoveCount()
        {
            int count = 0;
            if (Up) count++;
            if (Down) count++;
            if (Left) count++;
            if (Right) count++;
            return count;
        }

        public char GetMove()
        {
            if (ValidMoveCount() == 2)
            {
                if (Up && Down) return '|';
                if (Left && Right) return '-';
                if (Right && Down) return 'F';
                if (Left && Down) return '7';
                if (Up && Right) return 'L';
                if (Up && Left) return 'J';
            }

            return '.';
        }

        public List<char> GetAllMoves()
        {
            List<char> moves = [];

            if (Up && Down) moves.Add('|');
            if (Left && Right) moves.Add('-');
            if (Right && Down) moves.Add('F');
            if (Left && Down) moves.Add('7');
            if (Up && Right) moves.Add('L');
            if (Up && Left) moves.Add('J');



            if (Up && !UpDot)
            {
                moves.Remove('-'); 
                moves.Remove('F');
                moves.Remove('7');
            }
            if (Left && !LeftDot)
            {
                moves.Remove('L');
                moves.Remove('|');
                moves.Remove('F');
            }
            if (Right && !RightDot) 
            {
                moves.Remove('|');
                moves.Remove('J');
                moves.Remove('7');
            }
            if (Down && !DownDot)
            {
                moves.Remove('-');
                moves.Remove('J');
                moves.Remove('L');
            }

            return moves;
        }
    }

    public class LoopResult
    {
        public bool OutOfBounds { get; set; } = false;
        public bool SmallLoop { get; set; } = false;
        public bool HitObstruction { get; set; } = false;
        public bool HitDot { get; set; } = false;
        public Location HitDotLocation { get; set; }
        public bool NoValidSpots { get; set; } = false;

        public bool Valid
        {
            get
            {
                return !OutOfBounds && !SmallLoop && !HitObstruction && !HitDot && !NoValidSpots;
            }
        }
    }
}