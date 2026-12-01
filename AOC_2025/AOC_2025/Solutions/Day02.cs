namespace AOC_2025
{
    public class Day02 : Solution
    {
        public override string GetPartOneSolution()
        {
            string input = Input[0];
            string[] parts = input.Split(",");
            long total = 0;

            foreach (string range in parts)
            {
                string[] rp = range.Split('-');
                long start = long.Parse(rp[0]);
                long last = long.Parse(rp[1]);

                for(long i = start; i <= last; i++)
                {
                    string num = i.ToString();
                    if (num.Length % 2 == 0)
                    {
                        int mid = num.Length / 2;
                        string part1 = num[..mid];
                        string part2 = num[mid..];

                        if (part1 == part2)
                        {
                            total += i;
                        }
                    }
                }
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string input = Input[0];
            string[] parts = input.Split(",");
            long total = 0;

            foreach (string range in parts)
            {
                string[] rp = range.Split('-');
                long start = long.Parse(rp[0]);
                long last = long.Parse(rp[1]);

                for (long i = start; i <= last; i++)
                {
                    string num = i.ToString();
                    int mid = num.Length / 2;

                    for (int j = mid; j >= 1; j--)
                    {
                        if (num.Length % j == 0)
                        {
                            bool allMatch = true;
                            for (int k = 0; k + j < num.Length; k += j)
                            {
                                string part1 = num.Substring(k, j);
                                string part2 = num.Substring(k + j, j);
                                if (part1 != part2)
                                {
                                    allMatch = false;
                                    break;
                                }
                            }
                            if (allMatch)
                            {
                                total += i;
                                break;
                            }
                        }
                    }
                }
            }

            return total.ToString();
        }
    }
}