namespace AOC_2026
{
    public class Day07 : Solution
    {
        Dictionary<string, Coordinate> KnownSpots = [];
        Dictionary<string, List<string>> FlippedSpots = [];
        Dictionary<string, List<string>> Spots = [];

        List<string> Unknowns = [];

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

            Coordinate shovelLoc = GetSpotFromLocStr(Spots["SHOVEL"][0], []);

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
                    AddFlippedSpot(p[0], p[1]);
                }
            }

            Coordinate shovelLoc = GetSpotFromLocStr(Spots["X"][0], []);

            return $"{shovelLoc.X},{shovelLoc.Y}";
        }

        private Coordinate GetSpotFromLocStr(string locStr, List<string> unknowns)
        {
            if (locStr.StartsWith("between"))
            {
                locStr = locStr.Replace("between ", "");
                if (locStr.Contains("["))
                {
                    return GetFlippedBetween(locStr);
                }

                string[] parts = locStr.Split(" and ");
                Coordinate spot1 = GetSpot(parts[0], unknowns);
                Coordinate spot2 = GetSpot(parts[1], unknowns);

                if (spot1 == null || spot2 == null)
                    return null;

                return GetBetween(spot1, spot2);
            }
            else // +x,-y
            {
                string[] parts = locStr.Split(" from ");
                Coordinate spot1 = GetSpot(parts[1], unknowns);
                if (spot1 == null)
                {
                    return null;
                }
                return GetModified(parts[0], spot1);
            }
        }

        private Coordinate GetSpot(string spot, List<string> unknowns)
        {
            if (KnownSpots.TryGetValue(spot, out Coordinate? value))
            {
                return value;
            }
            else
            {
                unknowns.Add(spot);
            }    

            List<string> locStr = Spots[spot];
            Coordinate calcSpot = null;
            for(int i = 0; i < locStr.Count; i++)
            {
                string loc = locStr[i];
                if (unknowns.Any(x => loc.Contains(x)))
                    continue;
                calcSpot = GetSpotFromLocStr(loc, unknowns);
                if (calcSpot != null)
                {
                    unknowns.Remove(spot);
                    break;
                }
            }

            if (calcSpot != null)
            {
                KnownSpots[spot] = calcSpot;
            }

            return calcSpot;
        }

        private void AddFlippedSpot(string a, string spotStr)
        {
            if (spotStr.Contains("from"))
            {
                string[] p = spotStr.Split(" from ");
                string ops = p[0];
                string b = p[1];
                string[] parts = ops.Split(",");
                if (parts[0][0] == '+') parts[0] = "-" + parts[0][1..];
                else parts[0] = "+" + parts[0][1..];

                if (parts[1][0] == '+') parts[1] = "-" + parts[1][1..];
                else parts[1] = "+" + parts[1][1..];
                string newSpotStr = string.Join(",", parts) + " from " + a;
                if (Spots.ContainsKey(b) == false)
                {
                    Spots.Add(b, [newSpotStr]);
                }
                else
                {
                    Spots[b].Add(newSpotStr);
                }
            }
            else //between
            {
                spotStr = spotStr.Replace("between ", "");
                string[] parts = spotStr.Split(" and ");
                string b = parts[0];
                string c = parts[1];
                string newSpotStrB = $"[{a}-{c}] from {c}";
                string newSpotStrC = $"[{a}-{b}] from {b}";
                if (Spots.ContainsKey(b) == false)
                    Spots.Add(b, [newSpotStrB]);
                else
                    Spots[b].Add(newSpotStrB);
                
                if (Spots.ContainsKey(c) == false)
                    Spots.Add(c, [newSpotStrC]);
                else
                    Spots[c].Add(newSpotStrC);
            }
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



        private Coordinate GetFlippedBetween(string betweenStr)
        {
            betweenStr = betweenStr.Replace("[", "").Replace("]", "");

            Coordinate spot = new Coordinate(0, 0);

            return spot;
        }
    }
}