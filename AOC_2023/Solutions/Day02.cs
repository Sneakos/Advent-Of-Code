namespace AOC_2023
{
    public class Day02 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;
            int maxRed = 12;
            int maxGreen = 13;
            int maxBlue = 14;

            for(int i = 0; i < input.Length; i++)
            {
                string line = input[i];
                line = line.Split(": ")[1];
                bool pass = true;
                string[] parts = line.Split("; ");
                foreach (string part in parts)
                {
                    string[] cubes = part.Split(", ");
                    foreach(string cube in cubes)
                    {
                        int cubeCount = int.Parse(cube.Split(" ")[0]);

                        if (cube.Contains("red"))
                        {
                            if (cubeCount > maxRed)
                            {
                                pass = false;
                                break;
                            }
                        }
                        else if (cube.Contains("blue"))
                        {
                            if (cubeCount > maxBlue)
                            {
                                pass = false;
                                break;
                            }
                        }
                        else if (cube.Contains("green"))
                        {
                            if (cubeCount > maxGreen)
                            {
                                pass = false;
                                break;
                            }
                        }
                    }
                }

                if (pass)
                {
                    total += (i + 1);
                }    
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            long total = 0;

            for (int i = 0; i < input.Length; i++)
            {
                long maxRed = 0;
                long maxGreen = 0;
                long maxBlue = 0;

                string line = input[i];
                line = line.Split(": ")[1];
                string[] parts = line.Split("; ");
                foreach (string part in parts)
                {
                    string[] cubes = part.Split(", ");
                    foreach (string cube in cubes)
                    {
                        long cubeCount = long.Parse(cube.Split(" ")[0]);

                        if (cube.Contains("red"))
                        {
                            if (cubeCount > maxRed)
                            {
                                maxRed = cubeCount;
                            }
                        }
                        else if (cube.Contains("blue"))
                        {
                            if (cubeCount > maxBlue)
                            {
                                maxBlue = cubeCount;
                            }
                        }
                        else if (cube.Contains("green"))
                        {
                            if (cubeCount > maxGreen)
                            {
                                maxGreen = cubeCount;
                            }
                        }
                    }
                }

                long power = maxRed * maxGreen * maxBlue;
                total += power;
            }

            return total.ToString();
        }
    }
}