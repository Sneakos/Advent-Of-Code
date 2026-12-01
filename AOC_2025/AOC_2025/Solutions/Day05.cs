namespace AOC_2025
{
    public class Day05 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = 0;
            var input = Input;

            List<(long low, long high)> ranges = [];
            List<long> ingredients = [];
            LoadData(input, ranges, ingredients);

            foreach(var ingredient in ingredients)
            {
                foreach(var (low, high) in ranges)
                {
                    if (ingredient >= low && ingredient <= high)
                    {
                        total++;
                        break;
                    }
                }
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = 0;
            var input = Input;

            List<(long low, long high)> ranges = [];
            LoadData(input, ranges, []);

            NormalizeRanges(ranges);

            for(int i = 0; i < ranges.Count; i++)
            {
                total += ranges[i].high - ranges[i].low + 1;
            }

            return total.ToString();
        }

        public void NormalizeRanges(List<(long low, long high)> ranges)
        {
            ranges.Sort((a, b) => a.low.CompareTo(b.low));
            List<(long low, long high)> normalized = [];
            (long low, long high) current = ranges[0];
            for (int i = 1; i < ranges.Count; i++)
            {
                var next = ranges[i];
                if (next.low <= current.high + 1)
                {
                    current.high = Math.Max(current.high, next.high);
                }
                else
                {
                    normalized.Add(current);
                    current = next;
                }
            }
            normalized.Add(current);
            ranges.Clear();
            ranges.AddRange(normalized);
        }

        private void LoadData(string[] input, List<(long low, long high)> ranges, List<long> ingredients)
        {
            int index = 0;

            while (index < input.Length)
            {
                string line = input[index];
                if (string.IsNullOrEmpty(line))
                {
                    index++;
                    break;
                }

                string[] parts = line.Split('-');
                long low = long.Parse(parts[0]);
                long high = long.Parse(parts[1]);
                ranges.Add((low, high));

                index++;
            }

            while (index < input.Length)
            {
                string line = input[index];
                ingredients.Add(long.Parse(line));

                index++;
            }
        }
    }
}