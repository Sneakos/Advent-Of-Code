using System.Xml.Linq;

namespace AOC_2025
{
    public class Day11 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = 0;
            var input = Input;

            Dictionary<string, List<string>> servers = [];

            foreach(var item in input)
            {
                string[] parts = item.Split(": ");
                string key = parts[0];
                string[] outputs = parts[1].Split(" ");
                servers.Add(key, outputs.ToList());
            }

            total = CheckPath("you", servers);

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            long total = 0;
            var input = Input;

            Dictionary<string, List<string>> servers = [];

            foreach (var item in input)
            {
                string[] parts = item.Split(": ");
                string key = parts[0];
                string[] outputs = parts[1].Split(" ");
                servers.Add(key, outputs.ToList());
            }

            total = CheckPath2("svr", 0, servers);

            return total.ToString();
        }

        public int CheckPath(string start, Dictionary<string, List<string>> servers)
        {
            if (PathMemo.TryGetValue(start, out int pathTotal))
            {
                return pathTotal;
            }

            int total = 0;

            foreach(string output in servers[start])
            {
                if (output == "out")
                {
                    total += 1;
                }
                else
                {
                    total += CheckPath(output, servers);
                }
            }

            PathMemo.Add(start, total);
            return total;
        }

        public long CheckPath2(string start, int state, Dictionary<string, List<string>> servers)
        {
            if (start == "fft") state |= SeenFft;
            if (start == "dac") state |= SeenDac;

            if (start == "out")
            {
                int t = state == (SeenFft | SeenDac) ? 1 : 0;
                return t;
            }

            if (PathMemo2.TryGetValue((start, state), out long value))
            {
                return value;
            }

            long total = 0;

            foreach (string output in servers[start])
            {
                total += CheckPath2(output, state, servers);
            }

            PathMemo2.Add((start, state), total);

            return total;
        }

        private Dictionary<string, int> PathMemo = [];
        private Dictionary<(string, int), long> PathMemo2 = [];

        const int SeenFft = 1 << 0;
        const int SeenDac = 1 << 1;
    }
}