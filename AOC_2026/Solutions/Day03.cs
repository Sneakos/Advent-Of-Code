namespace AOC_2026
{
    public class Day03 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            for(int i = 0; i < input.Length; i++)
            {
                for(int j = 0; j < input[i].Length; j++)
                {
                    if (input[i][j] == '#')
                    {
                        total += CheckCorners(new(i, j), input);
                    }
                }
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input[i].Length; j++)
                {
                    if (input[i][j] == '#')
                    {
                        total += CheckCornersRotated(new(i, j), input);
                    }
                }
            }

            return total.ToString();
        }

        private int CheckCorners(Location topLeft, string[] board)
        {
            int squares = 0;

            for(int i = topLeft.Col + 1; i < board[topLeft.Row].Length; i++)
            {
                if (board[topLeft.Row][i] == '#')
                {
                    Location? topRight = new(topLeft.Row, i);

                    int length = topRight.Col - topLeft.Col;

                    if (topLeft.Row + length >= board.Length)
                    {
                        break;
                    }

                    Location bottomLeft = new(topLeft.Row + length, topLeft.Col);
                    Location bottomRight = new(topLeft.Row + length, topLeft.Col + length);

                    if (board[bottomLeft.Row][bottomLeft.Col] == '#' &&
                        board[bottomRight.Row][bottomRight.Col] == '#')
                    {
                        squares++;
                    }
                }
            }

            return squares;
        }

        private int CheckCornersRotated(Location topLeft, string[] board)
        {
            int squares = 0;

            //could definitely optimize this a bit, doing a lot of pointless checks,
            //but it runs quick enough for what I need it to do
            for (int i = topLeft.Row; i < board.Length; i++)
            {
                for (int j = topLeft.Col + 1; j < board[topLeft.Row].Length; j++)
                {
                    if (board[i][j] == '#')
                    {
                        Location? topRight = new(i, j);

                        int rowLen = topRight.Row - topLeft.Row;
                        int colLen = topRight.Col - topLeft.Col;

                        Location bottomLeft = new(topLeft.Row + colLen, topLeft.Col - rowLen);
                        Location bottomRight = new(bottomLeft.Row + rowLen, bottomLeft.Col + colLen);

                        if (bottomLeft.Row >= board.Length || bottomRight.Row >= board.Length ||
                            bottomLeft.Col >= board[0].Length || bottomRight.Col >= board[0].Length ||
                            bottomLeft.Col < 0 || bottomRight.Col < 0)
                        {
                            break;
                        }

                        if (board[bottomLeft.Row][bottomLeft.Col] == '#' &&
                            board[bottomRight.Row][bottomRight.Col] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }

            return squares;
        }
    }
}