namespace AOC_2023
{
    public class Day01 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                total += GetNumValue(line);
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                //doubles
                string newLine = line.Replace("oneight", "18").Replace("nineight", "98").Replace("fiveight", "58").Replace("twone", "21").Replace("threeight", "38")
                                     .Replace("sevenine", "79").Replace("eightwo", "82").Replace("eighthree", "83");

                //normal
                newLine = newLine.Replace("nine", "9").Replace("eight", "8").Replace("two", "2").Replace("one", "1").Replace("three", "3")
                              .Replace("four", "4").Replace("five", "5").Replace("six", "6").Replace("seven", "7");

                total += GetNumValue(newLine);
            }

            return total.ToString();
        }

        private int GetNumValue(string line)
        {
            string num = "";
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (char.IsNumber(c))
                {
                    num += c;
                    break;
                }
            }
            for (int i = line.Length - 1; i >= 0; i--)
            {
                char c = line[i];
                if (char.IsNumber(c))
                {
                    num += c;
                    break;
                }
            }

            return int.Parse(num);
        }
    }
}