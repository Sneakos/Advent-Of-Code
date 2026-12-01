using System.Transactions;

namespace AOC_2022
{
    public class Day08 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = FindVisibleTrees();
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = FindBestTreeScore();

            return total.ToString();
        }

        private int FindVisibleTrees()
        {
            string[] input = Input;

            int visibles = input.Length * 2 + input[0].Length * 2 - 4;

            for(int i = 1; i < input.Length - 1; i++)
            {
                for(int j = 1; j < input[i].Length - 1; j++)
                {
                    char check = input[i][j];
                    if (CheckVisible(i, j, input))
                    {
                        visibles++;
                    }
                }
            }

            return visibles;
        }

        private long FindBestTreeScore()
        {
            string[] input = Input;
            long maxScore = 0;

            for (int i = 1; i < input.Length - 1; i++)
            {
                for (int j = 1; j < input[i].Length - 1; j++)
                {
                    char check = input[i][j];
                    long score = GetTreeScore(i, j, input);
                    if (score > maxScore)
                    {
                        maxScore = score;
                    }
                }
            }

            return maxScore;
        }

        private bool CheckVisible(int row, int col, string[] trees)
        {
            char tree = trees[row][col];
            bool invisible = false;
            
            //Check below
            for (int i = row + 1; i < trees.Length; i++)
            {
                char compare = trees[i][col];
                if (compare >= tree)
                {
                    invisible = true;
                    break;
                }
            }

            if (invisible == false) return true;
            invisible = false;

            //Check above
            for (int i = 0; i < row; i++)
            {
                char compare = trees[i][col];
                if (compare >= tree)
                {
                    invisible = true;
                    break;
                }
            }

            if (invisible == false) return true;
            invisible = false;

            //Check left
            for (int j = 0; j < col; j++)
            {
                char compare = trees[row][j];
                if (compare >= tree)
                {
                    invisible = true;
                    break;
                }
            }

            if (invisible == false) return true;

            //Check right
            for (int j = col + 1; j < trees[row].Length; j++)
            {
                char compare = trees[row][j];
                if (compare >= tree)
                {
                    return false;
                }
            }

            return true;
        }

        private long GetTreeScore(int row, int col, string[] trees)
        {
            char tree = trees[row][col];
            long down, up, left, right;
            (down, up, left, right) = (0, 0, 0, 0);

            //Check below
            for (int i = row + 1; i < trees.Length; i++)
            {
                char compare = trees[i][col];
                if (compare >= tree)
                {
                    down++;
                    break;
                }
                down++;
            }

            //Check above
            for (int i = row - 1; i >= 0; i--)
            {
                char compare = trees[i][col];
                if (compare >= tree)
                {
                    up++;
                    break;
                }
                up++;
            }

            //Check left
            for (int j = col - 1; j >= 0; j--)
            {
                char compare = trees[row][j];
                if (compare >= tree)
                {
                    left++;
                    break;
                }
                left++;
            }

            //Check right
            for (int j = col + 1; j < trees[row].Length; j++)
            {
                char compare = trees[row][j];
                if (compare >= tree)
                {
                    right++;
                    break;
                }
                right++;
            }

            return up * left * down * right;
        }
    }
}