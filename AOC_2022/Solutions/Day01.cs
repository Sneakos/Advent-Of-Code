namespace AOC_2022
{
    public class Day01 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;
            List<int> elves = [];

            int currentTotal = 0;
            foreach(string line in input)
            {
                if (string.IsNullOrEmpty(line))
                {
                    elves.Add(currentTotal);
                    currentTotal = 0;
                }
                else
                {
                    currentTotal += int.Parse(line);
                }
            }
            elves.Add(currentTotal);

            int total = elves.Max();
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            List<int> elves = [];

            int currentTotal = 0;
            foreach (string line in input)
            {
                if (string.IsNullOrEmpty(line))
                {
                    elves.Add(currentTotal);
                    currentTotal = 0;
                }
                else
                {
                    currentTotal += int.Parse(line);
                }
            }
            elves.Add(currentTotal);

            int total = elves.OrderByDescending(x => x).Take(3).Sum();

            return total.ToString();
        }
    }
}