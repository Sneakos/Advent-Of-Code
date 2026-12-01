namespace AOC_2025
{
    public class Day01 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;
            int currentSpot = 50;

            foreach(string line in input)
            {
                string dir = line[0..1];
                string value = line[1..];

                int mod = dir == "R" ? 1 : -1;

                int rotation = int.Parse(value) * mod;

                currentSpot = (currentSpot + rotation) % 100;

                if (currentSpot < 0)
                {
                    currentSpot = currentSpot + 100;
                }

                if (currentSpot == 0)
                {
                    total++;
                }
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;
            int currentSpot = 50;
            int lastSpot = currentSpot;

            foreach (string line in input)
            {
                string dir = line[0..1];
                string value = line[1..];

                int mod = dir == "R" ? 1 : -1;

                int rotation = int.Parse(value) * mod;

                total += Math.Abs(rotation / 100);

                rotation %= 100;

                currentSpot += rotation;
                
                if (currentSpot == 0)
                {
                    total++;
                }

                if (currentSpot < 0 && lastSpot != 0)
                {
                    total++;
                }

                if (currentSpot >= 100)
                {
                    total++;
                }

                currentSpot %= 100;

                if (currentSpot < 0)
                {
                    currentSpot += 100;
                }

                lastSpot = currentSpot;
            }

            return total.ToString();
        }
    }
}