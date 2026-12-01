namespace AOC_2022
{
    public class Day04 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input =Input;

            int total = 0;

            foreach (string line in input)
            {
                string[] parts = line.Split(',');
                int[] p1Parts = parts[0].Split('-').Select(int.Parse).ToArray();
                int[] p2Parts = parts[1].Split('-').Select(int.Parse).ToArray();

                int min1 = p1Parts[0];
                int max1 = p1Parts[1];

                int min2 = p2Parts[0];
                int max2 = p2Parts[1];

                if (min2 >= min1 && max2 <= max1 ||
                    min1 >= min2 && max1 <= max2)
                {
                    total++;
                }
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                string[] parts = line.Split(',');
                int[] p1Parts = parts[0].Split('-').Select(int.Parse).ToArray();
                int[] p2Parts = parts[1].Split('-').Select(int.Parse).ToArray();

                int min1 = p1Parts[0];
                int max1 = p1Parts[1];

                int min2 = p2Parts[0];
                int max2 = p2Parts[1];

                if (min2 >= min1 && min2 <= max1 ||
                    min1 >= min2 && min1 <= max2)
                {
                    total++;
                }
            }

            return total.ToString();
        }
    }
}