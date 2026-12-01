namespace AOC_2022
{
    public class Day06 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int index = 0;

            string lastThree = "";

            for(int i = 0; i < input[0].Length; i++)
            {
                char c = input[0][i];

                int match = lastThree.IndexOf(c);

                if (match >= 0)
                {
                    lastThree = lastThree[(match+1)..] + c;
                }
                else
                {
                    if (lastThree.Length < 3)
                    {
                        lastThree += c;
                    }
                    else
                    {
                        index = i + 1; 
                        break;
                    }
                }
            }
            
            return index.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int index = 0;

            string lastSet = "";

            for (int i = 0; i < input[0].Length; i++)
            {
                char c = input[0][i];

                int match = lastSet.IndexOf(c);

                if (match >= 0)
                {
                    lastSet = lastSet[(match + 1)..] + c;
                }
                else
                {
                    if (lastSet.Length < 13)
                    {
                        lastSet += c;
                    }
                    else
                    {
                        index = i + 1;
                        break;
                    }
                }
            }

            return index.ToString();
        }
    }
}