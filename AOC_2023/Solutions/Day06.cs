namespace AOC_2023
{
    public class Day06 : Solution
    {
        public override string GetPartOneSolution()
        {
            long total = 1;

            string[] input = Input;

            string[] times = input[0].Replace("Time:", "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] distances = input[1].Replace("Distance:", "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for(int i = 0; i < times.Length; i++)
            {
                int winningWays = 0;
                int distance = int.Parse(distances[i]);
                int time = int.Parse(times[i]);

                for(int t = 1; t < time; t++)
                {
                    int boatDistance = t * (time - t);
                    if (boatDistance > distance)
                    {
                        winningWays++;
                    }
                }

                total *= winningWays;
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = 0;

            string[] input = Input;

            long time = long.Parse(input[0].Replace("Time:", "").Replace(" ", ""));
            long distance = long.Parse(input[1].Replace("Distance:", "").Replace(" ", ""));

            for (long t = 1; t < time; t++)
            {
                long boatDistance = t * (time - t);
                if (boatDistance > distance)
                {
                    total++;
                }
            }

            return total.ToString();
        }
    }
}