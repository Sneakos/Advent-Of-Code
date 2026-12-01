namespace AOC_2025
{
    public class Day03 : Solution
    {
        public override string GetPartOneSolution()
        {
            int solution = 0;
            var input = Input;

            foreach(string bank in input)
            {
                char first = bank[0..(bank.Length-1)].Max();
                int index = bank.IndexOf(first) + 1;
                char second = bank[index..].Max();
                string num = first.ToString() + second.ToString();
                solution += int.Parse(num);
            }

            return solution.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long solution = 0;
            var input = Input;

            foreach (string bank in input)
            {
                string line = bank;
                string num = "";
                for (int i = 11; i >= 0; i--)
                {
                    int limit = line.Length - i;
                    char digit = line[0..limit].Max();
                    int index = line.IndexOf(digit) + 1;
                    line = line[index..];

                    num += digit.ToString();
                }

                solution += long.Parse(num);
            }

            return solution.ToString();
        }
    }
}