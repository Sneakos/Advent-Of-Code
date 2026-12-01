namespace AOC_2023
{
    public class Day12 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = TestInput;

            int total = 0;

            List<string> springLines = [];
            List<List<int>> recLines = [];


           LoadSprings(input, springLines, recLines);
            for(int i = 0; i < springLines.Count; i++)
            {
                var springs = springLines[i];
                var recs = recLines[i];

                total += RecursePath(springs, recs);
            }

            return total.ToString();
        }

        public int RecursePath(string springs, List<int> recs)
        {
            int first = springs.IndexOf('?');

            if (first < 0)
            {
                bool valid = CheckSprings(springs, recs);
                return valid ? 1 : 0;
            }

            string springs1 = springs.Substring(0, first) + '.' + springs.Substring(first + 1);
            string springs2 = springs.Substring(0, first) + '#' + springs.Substring(first + 1);
            return RecursePath(springs1, recs) + RecursePath(springs2, recs);
        }

        public bool CheckSprings(string springs, List<int> recs)
        {
            int recLine = 0;
            int recValue = recs[recLine];
            var parts = springs.Split('.', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != recs.Count)
            {
                return false;
            }

            for(int i = 0; i < recs.Count; i++)
            {
                if (parts[i].Length != recs[i])
                {
                    return false;
                }
            }

            return true;
        }

        public string GetPartTwoSolutionOld()
        {
            string[] input = TestInput;

            long total = 0;

            List<string> springLines = [];
            List<List<int>> recLines = [];


            LoadSprings(input, springLines, recLines);
            for (int i = 0; i < springLines.Count; i++)
            {
                string baseSprings = springLines[i];
                string springs = baseSprings;

                var baseRecs = recLines[i];
                var recs = new List<int>(baseRecs);

                for (int expand = 0; expand < 4; expand++)
                {
                    springs += "?" + baseSprings;
                    recs.AddRange(baseRecs);
                }

                long result = RecursePath2(springs, recs);
                Console.WriteLine(result);

                total += result;
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = TestInput;

            long total = 0;

            List<string> springLines = [];
            List<List<int>> recLines = [];


            LoadSprings(input, springLines, recLines);
            for (int i = 0; i < springLines.Count; i++)
            {
                string baseSprings = springLines[i];
                string springs = baseSprings;

                var baseRecs = recLines[i];
                var recs = new List<int>(baseRecs);

                for (int expand = 0; expand < 4; expand++)
                {
                    springs += "?" + baseSprings;
                    recs.AddRange(baseRecs);
                }

                DPPath(springs, recs);
            }

            return total.ToString();
        }

        private Dictionary<(int, int), long> memo = new Dictionary<(int, int), long>();

        public void DPPath(string springs, List<int> recs)
        {
            string s = "";
            List<int> check = [];    

            for (int i = springs.Length - 1; i >= 0; i--)
            {
                s = springs[i] + s;
                int count = s.Length;
                for(int j = recs.Count - 1; count >= recs[j]; j = j--)
                {
                    check.Add(recs[j]);
                    count -= recs[j];
                }
            }
        }

        public int GetPaths(string springs, int recs)
        {
            if (springs.Length < recs)
            {
                return 0;
            }

            int first = springs.IndexOf('?');

            if (springs.Count(x => x == '#') > recs)
            {
                return 0;
            }

            if (first >= 0)
            {
                string springs1 = springs[..first] + '.' + springs[(first + 1)..];
                string springs2 = springs[..first] + '#' + springs[(first + 1)..];

                return GetPaths(springs1, recs) + GetPaths(springs2, recs);
            }
            else
            {
                bool valid = springs.Count(x => x == '#') == recs;
                return valid ? 1 : 0;
            }            
        }











        public long RecursePath2(string springs, List<int> recs)
        {
            int first = springs.IndexOf('?');

            if (first >= 0)
            {
                string partial = springs.Substring(0, first);
                if (partial.Length > 0)
                {
                    if (CheckSprings2(partial, recs, springs.Length) == false)
                    {
                        return 0;
                    }
                }
            }
            else
            {
                bool valid = CheckSprings(springs, recs);
                return valid ? 1 : 0;
            }

            string springs1 = springs[..first] + '.' + springs[(first + 1)..];
            string springs2 = springs[..first] + '#' + springs[(first + 1)..];

            return RecursePath2(springs1, recs) + RecursePath2(springs2, recs);
        }

        public bool CheckSprings2(string springs, List<int> recs, int springLength)
        {
            int recLine = 0;
            int recValue = recs[recLine];
            var parts = springs.Split('.', StringSplitOptions.RemoveEmptyEntries);

            int i = 0;
            for (i = 0; i < parts.Length; i++)
            {
                if (i >= recs.Count)
                {
                    return false;
                }

                if (parts[i].Length < recs[i])
                {
                    if (springs.Last() == '.' || i < parts.Length - 1)
                    {
                        return false;
                    }
                }

                if (parts[i].Length > recs[i])
                {
                    return false;
                }
            }

            int remainingNums = recs.Count - i - 1;
            int check = recs[i..].Sum() + remainingNums;
            if (check > (springLength - springs.Length))
            {
                return false;
            }

            return true;
        }

        private void LoadSprings(string[] input, List<string> springLines, List<List<int>> recLines)
        {
            foreach (var line in input)
            {
                var parts = line.Split(' ');
                springLines.Add(parts[0]);
                recLines.Add(parts[1].Split(',').Select(int.Parse).ToList());
            }
        }
    }
}