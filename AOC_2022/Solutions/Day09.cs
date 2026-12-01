namespace AOC_2022
{
    public class Day09 : Solution
    {
        private List<(int, int)> moves = [];
        private List<(int, int)> travelled = [];

        public override string GetPartOneSolution()
        {
            string[] input = Input;

            BuildMoves(input);

            (int, int) head = (0, 0);
            (int, int) tail = (0, 0);

            AddToTravelled(tail);

            foreach (var move in moves)
            {
                int x = move.Item1;
                int y = move.Item2;
                
                if (x != 0)
                {
                    int mod = x > 0 ? 1 : -1;

                    for(int i = 0; i < Math.Abs(x); i++)
                    {
                        head.Item1 += 1 * mod;

                        tail = MoveTailToHead(tail, head);

                        AddToTravelled(tail);
                    }
                }
                else // y != 0
                {
                    int mod = y > 0 ? 1 : -1;

                    for (int i = 0; i < Math.Abs(y); i++)
                    {
                        head.Item2 += 1 * mod;

                        tail = MoveTailToHead(tail, head);

                        AddToTravelled(tail);
                    }
                }
            }

            int total = travelled.Count;
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            BuildMoves(input);

            (int, int) head = (0, 0);

            (int, int)[] tails = new (int, int)[9];

            for (int i = 0; i < tails.Length; i++)
            {
                tails[i] = (0, 0);
            }

            AddToTravelled(tails[tails.Length - 1]);

            foreach (var move in moves)
            {
                int x = move.Item1;
                int y = move.Item2;

                if (x != 0)
                {
                    int mod = x > 0 ? 1 : -1;

                    for (int i = 0; i < Math.Abs(x); i++)
                    {
                        head.Item1 += 1 * mod;

                        MoveTailsToHead(head, tails);

                        AddToTravelled(tails[tails.Length - 1]);
                    }
                }
                else // y != 0
                {
                    int mod = y > 0 ? 1 : -1;

                    for (int i = 0; i < Math.Abs(y); i++)
                    {
                        head.Item2 += 1 * mod;

                        MoveTailsToHead(head, tails);

                        AddToTravelled(tails[tails.Length - 1]);
                    }
                }
            }

            int total = travelled.Count;

            return total.ToString();
        }

        private void AddToTravelled((int,int) loc)
        {
            if (travelled.Contains(loc) == false)
            {
                travelled.Add(loc);
            }
        }

        private (int, int) MoveTailToHead((int, int) locTail, (int, int) locHead)
        {
            int hx = locHead.Item1;
            int hy = locHead.Item2;
            int tx = locTail.Item1;
            int ty = locTail.Item2;

            for(int x = hx - 1; x <= hx + 1; x++)
            {
                for(int y = hy - 1; y <= hy + 1; y++)
                {
                    if ((x,y) == locTail)
                    {
                        return locTail; //already adjacent
                    }
                }
            }

            if (hx > tx)
            {
                tx++;
            }
            else if (hx < tx)
            {
                tx--;
            }

            if (hy > ty)
            {
                ty++;
            }
            else if (hy < ty)
            {
                ty--;
            }

            return (tx,ty);
        }

        public void MoveTailsToHead((int, int) head, (int, int)[] tails)
        {
            int hx = head.Item1;
            int hy = head.Item2;

            for (int i = 0; i < tails.Length; i++)
            {
                int tx = tails[i].Item1;
                int ty = tails[i].Item2;

                for (int x = hx - 1; x <= hx + 1; x++)
                {
                    for (int y = hy - 1; y <= hy + 1; y++)
                    {
                        if ((x, y) == (tx,ty))
                        {
                            return; //already adjacent
                        }
                    }
                }

                if (hx > tx)
                {
                    tx++;
                }
                else if (hx < tx)
                {
                    tx--;
                }

                if (hy > ty)
                {
                    ty++;
                }
                else if (hy < ty)
                {
                    ty--;
                }

                tails[i] = (tx, ty);

                hx = tx;
                hy = ty;
            }
        }

        private void BuildMoves(string[] input)
        {
            foreach(string line in input)
            {
                string[] parts = line.Split(' ');

                string dir = parts[0];
                int dist = int.Parse(parts[1]);

                switch (dir)
                {
                    case "R":  moves.Add((dist, 0)); break;
                    case "L":  moves.Add((dist * -1, 0)); break;
                    case "U":  moves.Add((0, dist * -1)); break;
                    case "D":  moves.Add((0, dist)); break;
                }
            }
        }
    }
}