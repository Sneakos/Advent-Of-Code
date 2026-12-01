namespace AOC_2022
{
    public class Day02 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                int score = 0;
                string[] parts = line.Split(' ');
                string p1 = parts[0];
                string p2 = parts[1];

                if (p2 == "X") //rock
                {
                    score += 1;
                    if (p1 == "A") //rock - tie
                    {
                        score += 3;
                    }
                    else if (p1 == "B") //paper - lose
                    {
                        score += 0;
                    }
                    else if (p1 == "C") //scissors - win
                    {
                        score += 6;
                    }
                }
                else if (p2 == "Y") //paper
                {
                    score += 2;
                    if (p1 == "A") //rock - win
                    {
                        score += 6;
                    }
                    else if (p1 == "B") //paper - tie
                    {
                        score += 3;
                    }
                    else if (p1 == "C") //scissors - lose
                    {
                        score += 0;
                    }
                }
                else if (p2 == "Z") //scissors
                {
                    score += 3;
                    if (p1 == "A") //rock - lose
                    {
                        score += 0;
                    }
                    else if (p1 == "B") //paper - win
                    {
                        score += 6;
                    }
                    else if (p1 == "C") //scissors - tie
                    {
                        score += 3;
                    }
                }
                total += score;
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int total = 0;

            foreach (string line in input)
            {
                int score = 0;
                string[] parts = line.Split(' ');
                string p1 = parts[0];
                string p2 = parts[1];

                if (p2 == "X") //lose
                {
                    if (p1 == "A") //rock - choose scissors
                    {
                        score += 3;
                    }
                    else if (p1 == "B") //paper - choose rock
                    {
                        score += 1;
                    }
                    else if (p1 == "C") //scissors - choose paper
                    {
                        score += 2;
                    }
                }
                else if (p2 == "Y") //draw
                {
                    score += 3;
                    if (p1 == "A") //rock - choose rock
                    {
                        score += 1;
                    }
                    else if (p1 == "B") //paper - choose paper
                    {
                        score += 2;
                    }
                    else if (p1 == "C") //scissors - choose scissors
                    {
                        score += 3;
                    }
                }
                else if (p2 == "Z") //win
                {
                    score += 6;
                    if (p1 == "A") //rock - choose paper
                    {
                        score += 2;
                    }
                    else if (p1 == "B") //paper - choose scissors
                    {
                        score += 3;
                    }
                    else if (p1 == "C") //scissors - choose rock
                    {
                        score += 1;
                    }
                }
                total += score;
            }

            return total.ToString();
        }
    }
}