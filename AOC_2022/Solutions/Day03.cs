namespace AOC_2022
{
    public class Day03 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                string r1 = line.Substring(0, line.Length / 2);
                string r2 = line.Substring(line.Length / 2);

                foreach (char c in r1)
                {
                    if (r2.Contains(c))
                    {
                        total += p[c];
                        break;
                    }
                }
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            for (int i = 0; i < input.Length; i+=3)
            {
                string line1 = input[i];
                string line2 = input[i+1];
                string line3 = input[i+2];

                foreach (char c in line1)
                {
                    if (line2.Contains(c) && line3.Contains(c))
                    {
                        total += p[c];
                        break;
                    }
                }
            }

            return total.ToString();
        }

        Dictionary<char, int> p = new Dictionary<char, int>()
        {
            { 'a', 1 }, { 'b', 2 }, { 'c', 3 }, { 'd', 4 }, { 'e', 5 }, { 'f', 6 }, { 'g', 7 }, { 'h', 8 }, { 'i', 9 }, { 'j', 10 },
            { 'k', 11 }, { 'l', 12 }, { 'm', 13 }, { 'n', 14 }, { 'o', 15 }, { 'p', 16 }, { 'q', 17 }, { 'r', 18 }, { 's', 19 }, { 't', 20 },
            { 'u', 21 }, { 'v', 22 }, { 'w', 23 }, { 'x', 24 }, { 'y', 25 }, { 'z', 26 }, { 'A', 27 }, { 'B', 28 }, { 'C', 29 }, { 'D', 30 },
            { 'E', 31 }, { 'F', 32 }, { 'G', 33 }, { 'H', 34 }, { 'I', 35 }, { 'J', 36 }, { 'K', 37 }, { 'L', 38 }, { 'M', 39 }, { 'N', 40 },
            { 'O', 41 }, { 'P', 42 }, { 'Q', 43 }, { 'R', 44 }, { 'S', 45 }, { 'T', 46 }, { 'U', 47 }, { 'V', 48 }, { 'W', 49 }, { 'X', 50 },
            { 'Y', 51 }, { 'Z', 52 }
        };
    }
}