namespace AOC_2026
{
    public class Day05 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            List<string> baseOperations = [];
            List<List<string>> operations = [];

            foreach (string line in input[0].Split(" "))
            {
                baseOperations.Add(line.Replace("[", "").Replace("]", ""));
            }

            foreach (string o1 in baseOperations)
            {
                operations.Add([o1]);
                foreach (string o2 in baseOperations)
                {
                    operations.Add([o1, o2]);
                    foreach (string o3 in baseOperations)
                    {
                        operations.Add([o1, o2, o3]);
                    }
                }
            }

            List<int> totals = [];

            foreach (List<string> op in operations)
            {
                int result = 0;
                foreach (string o in op)
                {
                    result = RunOperation(o, result);
                    if (totals.Contains(result) == false)
                    {
                        totals.Add(result);
                    }
                }
            }

            return totals.Sum().ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            List<string> baseOperations = [];

            foreach (string line in input[0].Split(" "))
            {
                baseOperations.Add(line.Replace("[", "").Replace("]", ""));
            }

            foreach (string op in baseOperations)
            {
                RunOps(op, 0, baseOperations);
            }

            return allresults.Sum().ToString();
        }

        List<int> allresults = [];

        private void RunOps(string op, int currVal, List<string> baseOperations)
        {
            int result = RunOperation(op, currVal);

            if (result > 9999)
            {
                result = currVal;
            }

            if (allresults.Contains(result))
            {
                return;
            }
            allresults.Add(result);

            foreach(string o in baseOperations)
            {
                RunOps(o, result, baseOperations);
            }
        }

        private int RunOperation(string op, int currVal)
        {
            if (op.Length <= 1)
            {
                if (currVal == 0)
                {
                    currVal = int.Parse(op);
                }
                else
                {
                    currVal = int.Parse(currVal.ToString() + op);
                }
            }
            else
            {
                if (op[0] == '*')
                {
                    currVal *= int.Parse(op.Substring(1));
                }
                else if (op[0] == '/')
                {
                    currVal /= int.Parse(op.Substring(1));
                }
                else if (op == "oct")
                {
                    currVal = int.Parse(Convert.ToString(currVal, 8));

                }
                else if (op == "bksp")
                {
                    if (currVal != 0)
                    {
                        if (currVal < 10)
                        {
                            currVal = 0;
                        }
                        else
                        {
                            currVal = int.Parse(currVal.ToString().Substring(0, currVal.ToString().Length - 1));
                        }
                    }
                }
                else if (op.Contains("->"))
                {
                    string[] parts = op.Split("->");
                    if (parts.Length == 2)
                    {
                        currVal = int.Parse(currVal.ToString().Replace(parts[0], parts[1]));
                    }
                }
                else
                {
                    string debg = $"how did we get here?: {op}";
                }
            }
            return currVal;
        }
    }
}