namespace AOC_2025
{
    public class Day06 : Solution
    {
        public override string GetPartOneSolution()
        {
            long total = 0;
            var input = Input;
            var lastLine = input.Last().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            List<long> results = [];
            for (int i = 0; i < lastLine.Length; i++)
            {
                if (lastLine[i] == "+")
                    results.Add(0);
                else
                    results.Add(1);
            }

            for(int i = 0; i < input.Length - 1; i++)
            {
                var line = input[i].Split(" ", StringSplitOptions.RemoveEmptyEntries);

                for(int j = 0; j < line.Length; j++)
                {
                    if (lastLine[j] == "+")
                        results[j] += long.Parse(line[j]);
                    else
                        results[j] *= long.Parse(line[j]);
                }
            }

            total = results.Sum();

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = 0;
            var input = Input;
            long[,] transformedInput = TransformInput(input[0..(input.Length - 1)]);
            var lastLine = input.Last().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            List<long> results = [];
            for (int i = 0; i < lastLine.Length; i++)
            {
                if (lastLine[i] == "+")
                    results.Add(0);
                else
                    results.Add(1);
            }

            int rows = transformedInput.GetLength(0);
            int cols = transformedInput.GetLength(1);

            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    long num = transformedInput[j, i];

                    if (lastLine[i] == "+")
                        results[i] += num;
                    else
                        results[i] *= Math.Max(num, 1); ;
                }
            }

            total = results.Sum();

            return total.ToString();
        }

        public long[,] TransformInput(string[] input)
        {
            int index = 0;
            int colCount = input[0].Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;
            long[,] nums = new long[input.Length, colCount];

            for(int i = 0; i < input[0].Length; i++)
            {
                string num = "";
                for (int j = 0; j < input.Length; j++)
                {
                    num += input[j][i];
                }
                if (string.IsNullOrWhiteSpace(num))
                {
                    index++;
                }
                else
                {
                    nums[i % input.Length, index] = long.Parse(num);
                }
            }
            return nums;
        }
    }
}