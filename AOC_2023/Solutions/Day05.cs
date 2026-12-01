namespace AOC_2023
{
    public class Day05 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            long total = 0;
            SeedMap seedMap = new();
            seedMap.LoadSeedMap(input);
            var locs = seedMap.GetSeedLocations();

            total = locs.Min();

            return total.ToString();
        }        

        public override string GetPartTwoSolution()
        {
            string[] input = Input;
            long total = 0;

            SeedMap seedMap = new();
            seedMap.LoadSeedMap(input, true);
            //total = seedMap.GetMinSeedLocation();
            total = seedMap.GetMinSeedLocationThreaded();

            return total.ToString();
        }
    }

    public class SeedMap
    {
        public List<long> Seeds = [];
        public List<SeedData> Seeds2 = [];

        public List<MapData> SeedToSoil = [];
        public List<MapData> SoilToFertilizer = [];
        public List<MapData> FertilizeToWater = [];
        public List<MapData> WaterToLight = [];
        public List<MapData> LightToTemp = [];
        public List<MapData> TempToHumidity = [];
        public List<MapData> HumidityToLocation = [];

        List<List<MapData>> Sets = [];

        public SeedMap()
        {
            Sets = [SeedToSoil, SoilToFertilizer, FertilizeToWater, WaterToLight, LightToTemp, TempToHumidity, HumidityToLocation];
        }

        public void LoadSeedMap(string[] input, bool partTwo = false)
        {
            int lineNum = 0;

            if (!partTwo)
            {
                AddSeeds(input[lineNum].Split(": ")[1].Split(' '));
            }
            else
            {
                AddSeedsPartTwo(input[lineNum].Split(": ")[1].Split(' '));
            }

            lineNum += 3;

            foreach (var set in Sets)
            {
                while (lineNum < input.Length && input[lineNum] != "")
                {
                    string[] parts = input[lineNum].Split(' ');
                    set.Add(MapValues(parts));
                    lineNum++;
                }
                lineNum += 2;
            }
        }

        private MapData MapValues(string[] parts)
        {
            long dest = long.Parse(parts[0]);
            long source = long.Parse(parts[1]);
            long range = long.Parse(parts[2]);
            return new(source, dest, range);
        }

        public List<long> GetSeedLocations()
        {
            List<long> seedLocs = [];

            foreach (long seed in Seeds)
            {
                long dest = seed;
                foreach (var mapData in Sets)
                {
                    dest = GetDestFromMap(mapData, dest);
                }
                seedLocs.Add(dest);
            }

            return seedLocs;
        }

        public long GetMinSeedLocation()
        {
            long minLoc = long.MaxValue;

            foreach (var seed2 in Seeds2)
            {
                long lastSeed = seed2.Start + seed2.Range;

                for (long seed = seed2.Start; seed <= lastSeed; seed++)
                {
                    long dest = seed;
                    foreach (var mapData in Sets)
                    {
                        dest = GetDestFromMap(mapData, dest);
                    }
                    if (dest < minLoc)
                    {
                        minLoc = dest;
                    }
                }
            }

            return minLoc;
        }

        public long GetMinSeedLocationThreaded()
        {
            int threadCount = 5000;
            long minLoc = long.MaxValue;            

            foreach (var seed2 in Seeds2)
            {
                long[] minLocs = new long[threadCount];
                long lastSeed = seed2.Start + seed2.Range;
                long seedRange = seed2.Range / threadCount;
                List<Task> tasks = [];
                for (int i = 0; i < threadCount-1; i++)
                {
                    int index = i;
                    long start = seed2.Start + (seedRange * i);
                    long end = start + seedRange;
                    tasks.Add(Task.Run(() => CheckSeedRange(start, end, index, minLocs)));
                }
                long lastStart = seed2.Start + (seedRange * (threadCount - 1));
                tasks.Add(Task.Run(() => CheckSeedRange(lastStart, lastSeed, threadCount - 1, minLocs)));

                Task.WaitAll(tasks);

                long runMinLoc = minLocs.Min();

                if (runMinLoc < minLoc)
                {
                    minLoc = runMinLoc;
                }
            }

            return minLoc;
        }

        private void CheckSeedRange(long start, long end, int index, long[] minLocs)
        {
            long minLoc = long.MaxValue;
            for (long seed = start; seed <= end; seed++)
            {
                long dest = seed;
                foreach (var mapData in Sets)
                {
                    dest = GetDestFromMap(mapData, dest);
                }
                if (dest < minLoc)
                {
                    minLoc = dest;
                }
            }
            minLocs[index] = minLoc;
        }

        private long GetDestFromMap(List<MapData> mapData, long source)
        {
            foreach(MapData map in mapData)
            {
                if (map.InMapData(source))
                {
                    return map.GetDestination(source);
                }
            }

            return source;
        }

        private void AddSeeds(string[] seeds)
        {
            foreach (string seed in seeds)
            {
                Seeds.Add(long.Parse(seed));
            }
        }

        private void AddSeedsPartTwo(string[] seeds)
        {
            for(int i = 0; i < seeds.Length; i+= 2)           
            {
                long seed = long.Parse(seeds[i]);
                long range = long.Parse(seeds[i+1]);
                Seeds2.Add(new(seed, range));
            }
        }
    }

    public class SeedData
    {
        public long Start { get; set; }
        public long Range { get; set; }

        public SeedData(long start, long range)
        {
            Start = start;
            Range = range;
        }
    }

    public class MapData
    {
        public long Source { get; set; }
        public long Destination { get; set; }
        public long Range { get; set; }

        public MapData(long source, long destination, long range)
        {
            Source = source;
            Destination = destination;
            Range = range;
        }

        public bool InMapData(long source)
        {
            if (source < Source) return false;
            if (source >= Source + Range) return false;

            return true;
        }

        public long GetDestination(long source)
        {
            return Destination + (source - Source);
        }
    }
}