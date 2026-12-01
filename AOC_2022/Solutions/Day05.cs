namespace AOC_2022
{
    public class Day05 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            List<Stack<string>> crates = GetCrates(input);

            int start = 0;
            string topCrates = "";

            while (true)
            {
                if (input[start].Contains("move")) break;
                start++;
            }

            for(int i = start; i < input.Length; i++)
            {
                string[] parts = input[i].Replace("move", "").Replace("from", "").Replace("to", "").Split(" ", StringSplitOptions.RemoveEmptyEntries);

                int count = int.Parse(parts[0]);
                int from = int.Parse(parts[1]) - 1;
                int to = int.Parse(parts[2]) - 1;

                for(int j = 0; j < count; j++)
                {
                    crates[to].Push(crates[from].Pop());
                }
            }

            for(int i = 0; i < crates.Count; i++)
            {
                topCrates += crates[i].Peek();
            }

            return topCrates;
        }

        public override string GetPartTwoSolution()
        {
            string[] input = TestInput;

            List<Stack<string>> crates = GetCrates(input);

            int start = 0;
            string topCrates = "";

            while (true)
            {
                if (input[start].Contains("move")) break;
                start++;
            }

            for (int i = start; i < input.Length; i++)
            {
                string[] parts = input[i].Replace("move", "").Replace("from", "").Replace("to", "").Split(" ", StringSplitOptions.RemoveEmptyEntries);

                int count = int.Parse(parts[0]);
                int from = int.Parse(parts[1]) - 1;
                int to = int.Parse(parts[2]) - 1;

                Stack<string> poppers = new();

                for (int j = 0; j < count; j++)
                {
                    poppers.Push(crates[from].Pop());
                }

                for (int j = 0; j < count; j++)
                {
                    crates[to].Push(poppers.Pop());
                }                
            }

            for (int i = 0; i < crates.Count; i++)
            {
                topCrates += crates[i].Peek();
            }

            return topCrates;
        }

        private List<Stack<string>> GetCrates(string[] input)
        {
            List<Stack<string>> crateStacks = new();
            int bottom = 0;

            while(true)
            {
                if (input[bottom].Contains('[') == false) break;
                bottom++;
            }

            bottom--;

            for (int i = bottom; i >= 0; i--)
            {
                string line = input[i];

                string test = line.Replace("[", "").Replace("]", "").Replace("    ",  " 0 ");

                var crates = line.Replace("[", "").Replace("]", "").Replace("    ", " 0 ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < crates.Length; j++)
                {
                    if (crateStacks.Count <= j) crateStacks.Add(new());

                    if (crates[j] == "0") continue;

                    crateStacks[j].Push(crates[j]);
                }
            }

            return crateStacks;
        }
    }
}