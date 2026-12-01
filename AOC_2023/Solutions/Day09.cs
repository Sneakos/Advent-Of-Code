namespace AOC_2023
{
    public class Day09 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;
            long total = 0;

            List<List<long>> oasis = [];

            foreach (string line in input)
            {
                oasis.AddRange(line.Split(' ').Select(x => long.Parse(x)).ToList());
            }

            foreach (var reading in oasis)
            {
                List<List<long>> calculations = [];
                calculations.AddRange(reading);
                int row = 0;

                //setup history
                while (calculations[row].Count(x => x == 0) != calculations[row].Count())
                {
                    calculations.Add([]);
                    for (int i = 0; i < reading.Count - row - 1; i++)
                    {
                        long firstNum = calculations[row][i];
                        long secondNum = calculations[row][i + 1];
                        long diff = secondNum - firstNum;

                        calculations[row + 1].Add(diff);
                    }
                    row++;
                }

                long history = 0;

                //bottom up
                for(int i = calculations.Count - 2; i >= 0; i--)
                {
                    history += calculations[i].Last();
                }
                total += history;
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            long total = 0;

            List<List<long>> oasis = [];

            foreach (string line in input)
            {
                oasis.AddRange(line.Split(' ').Select(x => long.Parse(x)).ToList());
            }

            foreach (var reading in oasis)
            {
                List<List<long>> calculations = [];
                calculations.AddRange(reading);
                int row = 0;

                //setup history
                while (calculations[row].Count(x => x == 0) != calculations[row].Count())
                {
                    calculations.Add([]);
                    for (int i = 0; i < reading.Count - row - 1; i++)
                    {
                        long firstNum = calculations[row][i];
                        long secondNum = calculations[row][i + 1];
                        long diff = secondNum - firstNum;

                        calculations[row + 1].Add(diff);
                    }
                    row++;
                }

                long history = 0;

                //bottom up
                for (int i = calculations.Count - 2; i >= 0; i--)
                {
                    history = calculations[i].First() - history;
                }
                total += history;
            }

            return total.ToString();
        }
    }
}