namespace AOC_2025
{
    public class Day04 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = 0;
            var board = Input;

            for(int row = 0; row < board.Length; row++)
            {
                for (int col = 0; col < board[row].Length; col++)
                {
                    if (board[row][col] != '@')
                    {
                        continue;
                    }

                    int adj = CheckAdjacent(board, row, col);
                    if (adj < 4)
                    {
                        total++;
                    }
                }
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            int total = 0;
            var board = Input;
            int iterTotal;

            do
            {
                iterTotal = 0;
                var newBoard = new string[board.Length];
                for (int row = 0; row < board.Length; row++)
                {
                    for (int col = 0; col < board[row].Length; col++)
                    {
                        if (board[row][col] != '@')
                        {
                            newBoard[row] += ".";
                            continue;
                        }

                        int adj = CheckAdjacent(board, row, col);
                        if (adj < 4)
                        {
                            newBoard[row] += ".";
                            iterTotal++;
                        }
                        else
                        {
                            newBoard[row] += "@";
                        }
                    }
                }
                total += iterTotal;
                board = newBoard;
            }
            while (iterTotal > 0);

            return total.ToString();
        }

        private int CheckAdjacent(string[] board, int row, int col)
        {
            int adj = 0;
            for (int i = row - 1; i <= row + 1; i++)
            {
                for (int j = col - 1; j <= col + 1; j++)
                {
                    if (i >= 0 && i < board.Length && j >= 0 && j < board[row].Length)
                    {
                        if (i == row && j == col)
                        {
                            continue;
                        }

                        if (board[i][j] == '@')
                        {
                            adj++;
                        }
                    }
                }
            }

            return adj;
        }
    }
}