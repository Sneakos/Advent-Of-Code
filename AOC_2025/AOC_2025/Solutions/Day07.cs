namespace AOC_2025
{
    public class Day07 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = 0;
            var board = Input;
            board[0] = board[0].Replace("S", "|");
            int splits = 0;

            while(splits != -1)
            {
                total += splits;
                splits = IterateBoardPartOne(board);
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = 0;
            var board = Input;
            int index = board[0].IndexOf('S');

            total = IterateBoardPartTwo(0, index, board, []);

            return total.ToString();
        }

        public long IterateBoardPartTwo(int row, int col, string[] board, Dictionary<(int row, int col), long> memo)
        {
            if (row == board.Length - 1)
            {
                return 1;
            }

            long count = 0;
            long total;

            (int row, int col) newDown = (row + 1, col);
            if (board[newDown.row][newDown.col] != '^')
            {
                if (memo.TryGetValue(newDown, out total))
                {
                    count += total;
                }
                else
                {
                    total = IterateBoardPartTwo(newDown.row, newDown.col, board, memo);
                    memo.Add(newDown, total);
                    count += total;
                }
            }
            else
            {
                (int row, int col) newLeft = (row + 1, col - 1);
                (int row, int col) newRight = (row + 1, col + 1);

                if (memo.TryGetValue(newLeft, out total))
                {
                    count += total;
                }
                else
                {
                    if (newLeft.row >= 0 && newLeft.row < board.Length &&
                        newLeft.col >= 0 && newLeft.col < board[newLeft.row].Length)
                    {
                        total = IterateBoardPartTwo(newLeft.row, newLeft.col, board, memo);
                        memo.Add(newLeft, total);
                        count += total;
                    }
                }

                if (memo.TryGetValue(newRight, out total))
                {
                    count += total;
                }
                else
                {
                    if (newRight.row >= 0 && newRight.row < board.Length &&
                        newRight.col >= 0 && newRight.col < board[newRight.row].Length)
                    {
                        total = IterateBoardPartTwo(newRight.row, newRight.col, board, memo);
                        memo.Add(newRight, total);
                        count += total;
                    }
                }
            }
            return count;
        }

        public int IterateBoardPartOne(string[] board)
        {
            bool found = false;
            int totalSplits = 0;
            for (int i = board.Length - 1; !found && i >= 0; i--)
            {
                for (int j = 0; j < board[i].Length; j++)
                {
                    char cellValue = board[i][j];
                    if (cellValue == '|')
                    {
                        if (i == board.Length - 1) //end of board
                            return -1;

                        found = true;
                        (int row, int col) newDown = (i + 1, j);
                        if (board[newDown.row][newDown.col] != '^')
                        {
                            board[newDown.row] = board[newDown.row].Remove(newDown.col, 1).Insert(newDown.col, "|");
                            continue;
                        }

                        (int row, int col) newLeft = (i + 1, j - 1);
                        (int row, int col) newRight = (i + 1, j + 1);

                        if (newLeft.row >= 0 && newLeft.row < board.Length && 
                            newLeft.col >= 0 && newLeft.col < board[newLeft.row].Length)
                        {
                            board[newLeft.row] = board[newLeft.row].Remove(newLeft.col, 1).Insert(newLeft.col, "|");
                        }

                        if (newRight.row >= 0 && newRight.row < board.Length &&
                            newRight.col >= 0 && newRight.col < board[newRight.row].Length)
                        {
                            board[newRight.row] = board[newRight.row].Remove(newRight.col, 1).Insert(newRight.col, "|");
                        }
                        totalSplits++;
                    }
                }
                if (found)
                    break;
            }
            return totalSplits;
        }
    }
}