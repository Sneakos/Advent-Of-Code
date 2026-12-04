namespace AOC_2026
{
    public class Day04 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                int moves = GetMinMoves(line);
                total += moves;
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            string line = string.Join("", input);

            int total = GetMinMoves(line);

            return total.ToString();
        }

        private int GetMinMoves(string line)
        {
            string substr = "";

            for(int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                substr += c;
                string testSubst = "";
                int repeat = (int)Math.Ceiling(line.Length / (double)substr.Length);
                for (int j = 0; j < repeat; j++)
                {
                    testSubst += substr;
                }
                //if (testSubst.Substring(0, line.Length) == line)
                if (Equals(testSubst.Substring(0, line.Length), line, substr.Length))
                {
                    return i + 1;
                }
            }

            return 0;
        }

        public bool Equals(string substr, string line, int repeatedLength)
        {
            char[] c1 = substr.ToArray();
            char[] c2 = line.ToArray();

            for (int i = 0; i < c1.Length; i++)
            {
                if (c1[i] != c2[i])
                {
                    if (c1[i] == '?')
                    {
                        char toReplace = c2[i];
                        for (int j = i; j < c1.Length; j += repeatedLength)
                        {
                            if (c2[j] == '?')
                            {
                                c2[j] = toReplace;
                            }
                            else if (c2[j] != toReplace)
                            {
                                return false;
                            }
                        }
                    }
                    else if (c2[i] == '?')
                    {
                        char toReplace = c1[i];
                        for (int j = i; j < c2.Length; j += repeatedLength)
                        {
                            if (c1[j] == '?')
                            {
                                c1[j] = toReplace;
                            }
                            else if (c1[j] != toReplace)
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }    
            }

            return true;
        }
    }
}