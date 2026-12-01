namespace AOC_2023
{
    public class Day11 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int total = 0;

            List<Point> galaxies = [];

            List<int> doubleRows = [];
            List<int> doubleCols = [];

            Dictionary<int, bool> colHasGs = [];
            for(int i = 0; i < input[0].Length; i++)
            {
                colHasGs[i] = false;
            }

            for (int i = 0; i < input.Length; i++)
            {
                bool rowHasGalaxies = false;
                for(int j = 0; j < input[i].Length; j++)
                {
                    char c = input[i][j];
                    if (c == '#')
                    {
                        galaxies.Add(new(i, j));
                        rowHasGalaxies = true;
                        colHasGs[j] = true;
                    }
                }
                if (rowHasGalaxies == false)
                {
                    doubleRows.Add(i);
                }
            }

            doubleCols = colHasGs.Where(x => x.Value == false).Select(x => x.Key).ToList();

            for(int i = 0; i < galaxies.Count - 1; i++)
            {
                var g = galaxies[i];
                for(int j = i + 1; j < galaxies.Count; j++)
                {
                    var g2 = galaxies[j];
                    int minRow = Math.Min(g.Row, g2.Row);
                    int maxRow = Math.Max(g.Row, g2.Row);

                    int minCol = Math.Min(g.Col, g2.Col);
                    int maxCol = Math.Max(g.Col, g2.Col);

                    int distance = (maxRow - minRow) + (maxCol - minCol);

                    int rowCount = doubleRows.Count(x => x > minRow && x < maxRow);
                    int colCount = doubleCols.Count(x => x > minCol && x < maxCol);

                    distance += rowCount + colCount;
                    total += distance;
                }
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            long total = 0;

            List<Point> galaxies = [];

            List<int> doubleRows = [];
            List<int> doubleCols = [];

            Dictionary<int, bool> colHasGs = [];
            for (int i = 0; i < input[0].Length; i++)
            {
                colHasGs[i] = false;
            }

            for (int i = 0; i < input.Length; i++)
            {
                bool rowHasGalaxies = false;
                for (int j = 0; j < input[i].Length; j++)
                {
                    char c = input[i][j];
                    if (c == '#')
                    {
                        galaxies.Add(new(i, j));
                        rowHasGalaxies = true;
                        colHasGs[j] = true;
                    }
                }
                if (rowHasGalaxies == false)
                {
                    doubleRows.Add(i);
                }
            }

            doubleCols = colHasGs.Where(x => x.Value == false).Select(x => x.Key).ToList();

            for (int i = 0; i < galaxies.Count - 1; i++)
            {
                var g = galaxies[i];
                for (int j = i + 1; j < galaxies.Count; j++)
                {
                    var g2 = galaxies[j];
                    int minRow = Math.Min(g.Row, g2.Row);
                    int maxRow = Math.Max(g.Row, g2.Row);

                    int minCol = Math.Min(g.Col, g2.Col);
                    int maxCol = Math.Max(g.Col, g2.Col);

                    long distance = (maxRow - minRow) + (maxCol - minCol);

                    long rowCount = doubleRows.Count(x => x > minRow && x < maxRow);
                    long colCount = doubleCols.Count(x => x > minCol && x < maxCol);

                    distance += (rowCount * 999999) + (colCount * 999999);
                    total += distance;
                }
            }

            return total.ToString();
        }
    }
}