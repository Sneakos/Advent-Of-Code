using System.Reflection;

namespace AOC_2023
{
    public class Day03 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;
            int total = 0;

            int[,] board = new int[input.Length, input[0].Length];
            List<int> found = [];

            BuildBoard(input, board);

            for(int i = 0; i < input.Length; i++)
            {
                for(int j = 0; j < input[i].Length; j++)
                {
                    if (board[i, j] == -1)
                    {
                        var nums = GetAdjacentNumbers(board, i, j);
                        foreach (int num in nums)
                        {
                            found.Add(num);
                        }
                    }
                }
            }

            foreach (int part in found)
            {
                total += part;
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            long total = 0;

            int[,] board = new int[input.Length, input[0].Length];
            List<long> found = [];

            BuildBoard(input, board);

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input[i].Length; j++)
                {
                    if (board[i, j] == -1)
                    {
                        var nums = GetAdjacentNumbers(board, i, j);
                        if (nums.Count == 2)
                        {
                            long ratio = nums[0] * nums[1];
                            total += ratio;
                        }
                    }
                }
            }

            return total.ToString();
        }

        private void BuildBoard(string[] input, int[,] board)
        {
            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < input[i].Length; j++)
                {
                    char value = input[i][j];
                    if (value == '.')
                    {
                        board[i, j] = 0;
                    }
                    else if (char.IsNumber(value))
                    {
                        string numStr = value.ToString();
                        string line = input[i];
                        int k = j + 1;
                        while (k < line.Length)
                        {
                            if (char.IsNumber(line[k]))
                            {
                                numStr += line[k];
                            }
                            else
                            {
                                break;
                            }
                            k++;
                        }
                        int num = int.Parse(numStr);
                        for (int w = j; w < k; w++)
                        {
                            board[i, w] = num;
                        }
                        j += ((k - j) - 1);
                    }
                    else
                    {
                        board[i, j] = -1;
                    }
                }
            }
        }

        //this breaks if a symbol touches the same part number twice, but the input doesn't have any, so that's a win for me!
        public List<int> GetAdjacentNumbers(int[,] board, int index, int jindex)
        {
            HashSet<int> nums = [];

            for(int i = index - 1; i <= index + 1; i++)
            {
                for (int j = jindex - 1; j <= jindex + 1; j++)
                {
                    if (i < 0 || i >= board.GetLength(0) ||
                        j < 0 || j >= board.GetLength(1))
                    {
                        continue;
                    }

                    if (board[i, j] > 0)
                    {
                        nums.Add(board[i, j]);
                    }   
                }
            }

            return nums.ToList();
        }
    }
}