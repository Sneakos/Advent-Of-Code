namespace AOC_2023
{
    public class Day08 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;
            Dictionary<string, (string, string)> Map = [];

            int total = 0;

            string directions = input[0];

            for(int i = 2; i < input.Length; i++)
            {
                string line = input[i].Replace("(", "").Replace(")", "");

                string[] parts = line.Split(" = ");
                string node = parts[0];
                string[] locParts = parts[1].Split(", ");

                Map[node] = (locParts[0], locParts[1]);
            }

            string location = "AAA";
            while (location != "ZZZ")
            {
                foreach (char c in directions)
                {
                    if (c == 'L')
                    {
                        location = Map[location].Item1;
                    }
                    else
                    {
                        location = Map[location].Item2;
                    }

                    total++;

                    if (location == "ZZZ")
                    {
                        break;
                    }
                }
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            long total = 0;
            List<long> totals = [];
            Dictionary<string, (string, string)> Map = [];
            string directions;

           Dictionary<(string, string), long> visited = [];

            directions = input[0];

            for (int i = 2; i < input.Length; i++)
            {
                string line = input[i].Replace("(", "").Replace(")", "");

                string[] parts = line.Split(" = ");
                string node = parts[0];
                string[] locParts = parts[1].Split(", ");

                Map[node] = (locParts[0], locParts[1]);
            }

            List<string> startingLocs = Map.Keys.Where(x => x[2] == 'A').ToList();

            foreach(string loc in startingLocs)
            {
                visited = [];
                string location = loc;
                bool foundCycle = false;
                total = 0;
                while (true)
                {
                    string dirs = "";
                    if (foundCycle) break;
                    foreach (char c in directions)
                    {                       
                        dirs += c;

                        if (location[2] == 'Z')
                        {
                            if (visited.ContainsKey((location, dirs)))
                            {
                                var firstSeenTotal = visited[(location, dirs)];
                                foundCycle = true;
                                totals.Add(total - firstSeenTotal);
                                break;
                            }
                            else
                            {
                                visited[(location, dirs)] = total;
                            }
                        }

                        if (c == 'L')
                        {
                            location = Map[location].Item1;
                        }
                        else
                        {
                            location = Map[location].Item2;
                        }

                        total++;
                    }
                }
            }

            return Get_LCM(totals).ToString();
        }

        public long Get_LCM(List<long> numbers)
        {
            long lcm = numbers[0];

            for (int i = 1; i < numbers.Count; i++)
            {
                long num = numbers[i];
                long gcd = GCD(lcm, num);

                lcm = (lcm * num) / gcd;
            }

            return lcm;
        }

        public long GCD(long num1, long num2)
        {
            long a = Math.Max(num1, num2);
            long b = Math.Min(num1, num2);
            while(true)
            {
                long temp = b;
                b = a % b;
                if (b == 0)
                {
                    return temp;
                }

                a = temp;
            }
        }

        /*
        
        //Keeping this here because it was a clever threaded approach, but was nowhere near fast enough to get the answer

        List<long> currCount;
        List<string> currLocations;
        Dictionary<string, (string, string)> Map = [];
        string directions;
        
        public string GetPartTwoSolution_Old()
        {
            string[] input = Input;

            long total = 0;

            directions = input[0];

            for (int i = 2; i < input.Length; i++)
            {
                string line = input[i].Replace("(", "").Replace(")", "");

                string[] parts = line.Split(" = ");
                string node = parts[0];
                string[] locParts = parts[1].Split(", ");

                Map[node] = (locParts[0], locParts[1]);
            }

            List<string> startingLocs = Map.Keys.Where(x => x[2] == 'A').ToList();
            currCount = new List<long>(new long[startingLocs.Count]);
            currLocations = new List<string>(new string[startingLocs.Count]);
            List<Task> tasks = [];

            for(int i = 0; i < startingLocs.Count; i++)
            {
                int index = i;
                currLocations[i] = startingLocs[i];
                Task t = new(() => Move(index));
                tasks.Add(t);
                t.Start();
            }

            while (true)
            {
                Task.WaitAll(tasks);

                if (currCount.Distinct().Count() == 1)
                {
                    total = currCount[0];
                    break;
                }
                else
                {

                    long maxCount = currCount.Max();

                    for(int i = 0; i < tasks.Count; i++)
                    {
                        if (currCount[i] < maxCount)
                        {
                            int index = i;
                            tasks[i] = new Task(() => Move(index));
                            tasks[i].Start();
                        }
                    }
                }
            }

            return total.ToString();
        }

        private void Move(int index)
        {
            string location = currLocations[index];
            long totalMoves = currCount[index];
            do
            {
                foreach (char c in directions)
                {
                    if (c == 'L')
                    {
                        location = Map[location].Item1;
                    }
                    else
                    {
                        location = Map[location].Item2;
                    }
                    totalMoves++;

                    if (location[2] == 'Z')
                    {
                        break;
                    }
                }
            }
            while (location[2] != 'Z');

            currLocations[index] = location;
            currCount[index] = totalMoves;
        }
        */
    }
}