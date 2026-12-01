using System.Security.Cryptography;

namespace AOC_2022
{
    public class Day10 : Solution
    {
        private int _index = 0;
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int[] cycles = [20, 60, 100, 140, 180, 220];

            long total = 1;

            bool addCycle = false;
            long toAdd = 0;

            long signalStrength = 0;

            List<long> debug = [];

            for (int i = 1; i <= cycles.Last(); i++)
            {
                if (cycles.Contains(i))
                {
                    signalStrength += (i * total);
                }

                if (addCycle)
                {
                    debug.Add(toAdd);
                    total += toAdd;
                    addCycle = false;
                }
                else
                {
                    string command = GetNextCommand(input);
                    string[] commParts = command.Split(' ');

                    if (commParts[0] == "addx")
                    {
                        toAdd = long.Parse(commParts[1]);
                        addCycle = true;
                    }
                }
            }
            
            return signalStrength.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            int rows = 6;
            int cols = 40;

            long register = 1;

            bool addCycle = false;
            long toAdd = 0;

            string crt = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (j >= register - 1 && j <= register + 1)
                    {
                        crt += "#";
                    }
                    else
                    {
                        crt += ".";
                    }

                    if (addCycle)
                    {
                        register += toAdd;
                        addCycle = false;
                    }
                    else
                    {
                        string command = GetNextCommand(input);
                        string[] commParts = command.Split(' ');

                        if (commParts[0] == "addx")
                        {
                            toAdd = long.Parse(commParts[1]);
                            addCycle = true;
                        }
                    }
                }
                crt += Environment.NewLine;
            }

            return crt;
        }

        private string GetNextCommand(string[] input)
        {
            return input[_index++];
        }
    }
}