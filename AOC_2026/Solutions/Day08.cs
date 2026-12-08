namespace AOC_2026
{
    public class Day08 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            string seed = input[0].Replace("Seed: ", "");
            int start = int.Parse(input[1].Replace("Password start: ", "")) - 1;
            int length = int.Parse(input[2].Replace("Password length: ", ""));

            for(int i = 0; seed.Length < start + length; i++)
            {
                seed += string.Join("", seed.Substring(i, i + 1).Reverse());
            }

            string password = seed.Substring(start, length);

            return password;
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            string seed = input[0].Replace("Seed: ", "");
            int start = int.Parse(input[1].Replace("Password start: ", "")) - 1;
            int length = int.Parse(input[2].Replace("Password length: ", ""));

            for (int i = 0; seed.Length < start + length; i++)
            {
                seed += string.Join("", seed.Substring(i, i + 1).Reverse());
            }

            string password = seed.Substring(start, length);

            return password;
        }
    }
}