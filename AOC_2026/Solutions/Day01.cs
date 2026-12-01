using System.Collections.Immutable;

namespace AOC_2026
{
    public class Day01 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            Dictionary<string, int> idCount = [];

            foreach (string id in input)
            {
                if (idCount.ContainsKey(id))
                {
                    idCount[id]++;
                }
                else
                {
                    idCount.Add(id, 1);
                }
            }

            var sorted = idCount.ToImmutableSortedDictionary().OrderByDescending(x => x.Value).Select(x => int.Parse(x.Key)).ToList();

            total = sorted[0] * sorted[1] * sorted[2];

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            Dictionary<string, int> idCount = [];

            foreach (string id in input)
            {
                if (idCount.ContainsKey(id))
                {
                    idCount[id]++;
                }
                else
                {
                    idCount.Add(id, 1);
                }
            }

            var sorted = idCount.ToImmutableSortedDictionary().OrderBy(x => x.Value).Select(x => int.Parse(x.Key)).ToList();

            total = sorted[0] * sorted[1] * sorted[2];

            return total.ToString();
        }
    }
}