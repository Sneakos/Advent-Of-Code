namespace AOC_2026
{
    public class Day11 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            long acc = 2026;

            foreach (string line in input)
            {
                string[] ifParts = line.Split(" if acc ");
                if (ifParts.Length > 1)
                {
                    char symbol = ifParts[1][0];
                    long compNum = long.Parse(ifParts[1].Substring(2));
                    if ((symbol == '<' && acc >= compNum) ||
                        (symbol == '>' && acc <= compNum))
                    {
                        continue;
                    }
                }
                string newLine = ifParts[0].Replace("acc = ", "");

                if (newLine.Contains("+"))
                {
                    string[] parts = newLine.Split(" + ");
                    string term1 = parts[0];
                    string term2 = parts[1];
                    long term1Value = term1 == "acc" ? acc : long.Parse(term1);
                    long term2Value = term2 == "acc" ? acc : long.Parse(term2);
                    acc = term1Value + term2Value;
                }
                else
                {
                    string[] parts = newLine.Split(" - ");
                    string term1 = parts[0];
                    string term2 = parts[1];
                    long term1Value = term1 == "acc" ? acc : long.Parse(term1);
                    long term2Value = term2 == "acc" ? acc : long.Parse(term2);
                    acc = term1Value - term2Value;
                }
            }
            
            return acc.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = TestInput;

            long[] ids = [412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447,
448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477,
478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507];

            foreach (long id in ids)
            {
                long acc = id;
                foreach (string line in input)
                {
                    string[] ifParts = line.Split(" if acc ");
                    if (ifParts.Length > 1)
                    {
                        char symbol = ifParts[1][0];
                        long compNum = long.Parse(ifParts[1].Substring(2));
                        if ((symbol == '<' && acc >= compNum) ||
                            (symbol == '>' && acc <= compNum))
                        {
                            continue;
                        }
                    }
                    string newLine = ifParts[0].Replace("acc = ", "");

                    if (newLine.Contains("+"))
                    {
                        string[] parts = newLine.Split(" + ");
                        string term1 = parts[0];
                        string term2 = parts[1];
                        long term1Value = term1 == "acc" ? acc : long.Parse(term1);
                        long term2Value = term2 == "acc" ? acc : long.Parse(term2);
                        acc = term1Value + term2Value;
                    }
                    else
                    {
                        string[] parts = newLine.Split(" - ");
                        string term1 = parts[0];
                        string term2 = parts[1];
                        long term1Value = term1 == "acc" ? acc : long.Parse(term1);
                        long term2Value = term2 == "acc" ? acc : long.Parse(term2);
                        acc = term1Value - term2Value;
                    }
                }

                Console.WriteLine(acc.ToString());
            }

            return "";
        }
    }
}