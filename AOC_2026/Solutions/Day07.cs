namespace AOC_2026
{
    public class Day07 : Solution
    {
        Dictionary<string, Coordinate> KnownSpots = [];
        Dictionary<string, List<string>> Spots = [];

        public override string GetPartOneSolution()
        {
            string[] input = Input;

            foreach (string line in input)
            {
                string[] parts = line.Split(" is at ");
                if (parts.Length == 2)
                {
                    string[] coords = parts[1].Split(",");
                    int x = int.Parse(coords[0]);
                    int y = int.Parse(coords[1]);
                    KnownSpots[parts[0]] = new Coordinate(x, y);
                }
                else
                {
                    string[] p = line.Split(" is ");
                    if (Spots.ContainsKey(p[0]) == false)
                    {
                        Spots.Add(p[0], [p[1]]);
                    }
                    else
                    {
                        Spots[p[0]].Add(p[1]);
                    }
                }
            }

            Coordinate shovelLoc = GetSpotFromLocStr(Spots["SHOVEL"][0]);

            return $"{shovelLoc.X},{shovelLoc.Y}";
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            foreach (string line in input)
            {
                string[] parts = line.Split(" is at ");
                if (parts.Length == 2)
                {
                    string[] coords = parts[1].Split(",");
                    int x = int.Parse(coords[0]);
                    int y = int.Parse(coords[1]);
                    KnownSpots[parts[0]] = new Coordinate(x, y);
                }
                else
                {
                    string[] p = line.Split(" is ");
                    if (Spots.ContainsKey(p[0]) == false)
                    {
                        Spots.Add(p[0], [p[1]]);
                    }
                    else
                    {
                        Spots[p[0]].Add(p[1]);
                    }
                }
            }

            Coordinate shovelLoc = GetSpotFromLocStr(Spots["X"][0]);

            return $"{shovelLoc.X},{shovelLoc.Y}";
        }

        private Coordinate GetSpotFromLocStr(string locStr)
        {
            if (locStr.StartsWith("between"))
            {
                locStr = locStr.Replace("between ", "");
                string[] parts = locStr.Split(" and ");
                Coordinate spot1 = GetSpot(parts[0]);
                Coordinate spot2 = GetSpot(parts[1]);

                if (spot1 == null || spot2 == null)
                    return null;

                return GetBetween(spot1, spot2);
            }
            else // +x,-y
            {
                string[] parts = locStr.Split(" from ");
                Coordinate spot1 = GetSpot(parts[1]);
                if (spot1 == null)
                {
                    return null;
                }
                return GetModified(parts[0], spot1);
            }
        }

        private Coordinate GetSpot(string spot)
        {
            if (KnownSpots.TryGetValue(spot, out Coordinate? value))
            {
                return value;
            }

            if (Spots.ContainsKey(spot) == false)
            {
                return null;
            }
            List<string> locStr = Spots[spot];
            Coordinate calcSpot = null;
            foreach (string loc in locStr)
            {
                calcSpot = GetSpotFromLocStr(loc);
                if (calcSpot != null)
                {
                    break;
                }
            }

            if (calcSpot != null)
            {
                KnownSpots[spot] = calcSpot;
            }

            return calcSpot;
        }

        private Coordinate GetModified(string ops, Coordinate spot)
        {
            Coordinate newSpot = new(spot.X, spot.Y);
            string[] parts = ops.Split(",");
            int xMod = int.Parse(parts[0][1..]);
            int yMod = int.Parse(parts[1][1..]);
            if (parts[0][0] == '+')
                newSpot.X += xMod;
            else
                newSpot.X -= xMod;

            if (parts[1][0] == '+')
                newSpot.Y += yMod;
            else
                newSpot.Y -= yMod;

            return newSpot;
        }

        private Coordinate GetBetween(Coordinate c1, Coordinate c2)
        {
            int xMod = (c2.X - c1.X) / 2;
            int yMod = (c2.Y - c1.Y) / 2;

            Coordinate spot = new Coordinate
            (
                c1.X + xMod,
                c1.Y + yMod
            );

            return spot;
        }
    }
}