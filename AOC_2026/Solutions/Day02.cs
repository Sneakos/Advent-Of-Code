namespace AOC_2026
{
    public class Day02 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            
            string line = input[0];
            int total = GetTotalDistance(line);

            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = TestInput;

            string[] waypointStrings = ["", "", "", "", "", ""];
            Dictionary<char, int> waypoints = new() { { 'r', 0 }, { 'o', 5 }, { 'y', 4 }, { 'g', 3 }, { 'b', 2 }, { 'v', 1 } };
            string line = input[0];

            foreach (char c in line)
            {
                waypointStrings[waypoints[c]] += c;
            }
            
            //could also solve this with basic math, but this was easier to code
            line = string.Join("", waypointStrings);
            int total = GetTotalDistance(line);

            return total.ToString();
        }

        private int GetTotalDistance(string line)
        {
            int curr = 0;
            int total = 0;
            Dictionary<char, int> waypoints = new() { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };
            int size = waypoints.Count;

            foreach (char c in line)
            {
                int target = waypoints[c];
                if (target <= curr)
                {
                    total += ((target + size) - curr);
                }
                else
                {
                    total += (target - curr);
                }

                curr = target;
            }

            return total;
        }
    }
}