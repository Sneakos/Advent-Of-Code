namespace AOC_2026
{
    public class Day08 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = TestInput;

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
            string[] input = TestInput;

            string seed = input[0].Replace("Seed: ", "");
            int start = int.Parse(input[1].Replace("Password start: ", "")) - 1;
            int length = int.Parse(input[2].Replace("Password length: ", ""));
            //14144136
            int index = 0;
            for (int i = 0; seed.Length < 14142137; i++)
            {
              //  Console.WriteLine(seed);
                seed += string.Join("", seed.Substring(i, i + 1).Reverse());
                index += i;
            }

            int test = seed.Length;
            int dbg = test - (start + length) - 1;

           // string password = seed.Substring(start, length);
            //string tmp = seed.Substring(i, i);
            string testPassword = string.Join("", seed.Substring(index-1, length).Reverse());

            return testPassword;
        }
    }
}