using System.Collections.Immutable;

namespace AOC_2025
{
    public class Day08 : Solution
    {
        public override string GetPartOneSolution()
        {
            var input = Input;
            int loops = 1000;
            int products = 3;

            var coordinates = GetCoordinates(input);
            List<List<Coordinate>> circuits = [];
            List<(int, int)> connections = [];

            List<(Coordinate, Coordinate)> sortedCoordinates = GetSortedCoordinates(coordinates);

            for (int i = 0; i < loops; i++)
            {
                (Coordinate closestA, Coordinate closestB) circuit = sortedCoordinates[i];
                int indexA = circuits.FindIndex(x => x.Contains(circuit.closestA));
                int indexB = circuits.FindIndex(x => x.Contains(circuit.closestB));
                connections.Add((coordinates.IndexOf(circuit.closestA), coordinates.IndexOf(circuit.closestB)));

                if (indexA < 0 && indexB >= 0)
                {
                    circuits[indexB].Add(circuit.closestA);

                }
                else if (indexA >= 0 && indexB < 0)
                {
                    circuits[indexA].Add(circuit.closestB);
                }
                else if (indexA < 0 && indexB < 0)
                {
                    circuits.Add([circuit.closestA, circuit.closestB]);
                }
                else if (indexA >= 0 && indexB >= 0 && indexA != indexB)
                {
                    circuits[indexA].AddRange(circuits[indexB]);
                    circuits.RemoveAt(indexB);
                }
            }

            var orderedCircuits = circuits.OrderByDescending(x => x.Count).ToList();
            int product = 1;

            for (int i = 0; i < products; i++)
            {
                product *= orderedCircuits[i].Count;
            }

            return product.ToString();
        }

        public override string GetPartTwoSolution()
        {
            var input = Input;
            double product = 0;

            var coordinates = GetCoordinates(input);
            List<List<Coordinate>> circuits = [];
            List<(int, int)> connections = [];

            List<(Coordinate, Coordinate)> sortedCoordinates = GetSortedCoordinates(coordinates);

            for(int i = 0; i < sortedCoordinates.Count; i++)
            {
                (Coordinate closestA, Coordinate closestB) circuit = sortedCoordinates[i];
                int indexA = circuits.FindIndex(x => x.Contains(circuit.closestA));
                int indexB = circuits.FindIndex(x => x.Contains(circuit.closestB));
                connections.Add((coordinates.IndexOf(circuit.closestA), coordinates.IndexOf(circuit.closestB)));

                if (indexA < 0 && indexB >= 0)
                {
                    circuits[indexB].Add(circuit.closestA);

                }
                else if (indexA >= 0 && indexB < 0)
                {
                    circuits[indexA].Add(circuit.closestB);
                }
                else if (indexA < 0 && indexB < 0)
                {
                    circuits.Add([circuit.closestA, circuit.closestB]);
                }
                else if (indexA >= 0 && indexB >= 0 && indexA != indexB)
                {
                    circuits[indexA].AddRange(circuits[indexB]);
                    circuits.RemoveAt(indexB);
                }

                if (circuits[0].Count == coordinates.Count)
                {
                    product = circuit.closestA.X * circuit.closestB.X;
                    break;
                }
            }

            return product.ToString();
        }

        private List<Coordinate> GetCoordinates(string[] input)
        {
            List<Coordinate> coordinates = [];

            foreach (string line in input)
            {
                var parts = line.Split(',');
                if (parts.Length == 3)
                {
                    int x = int.Parse(parts[0]);
                    int y = int.Parse(parts[1]);
                    int z = int.Parse(parts[2]);
                    coordinates.Add(new Coordinate(x, y, z));
                }
            }

            return coordinates;
        }

        private List<(Coordinate, Coordinate)> GetSortedCoordinates(List<Coordinate> coordinates)
        {
            Dictionary<(Coordinate, Coordinate), double> connectionCosts = [];

            for (int i = 0; i < coordinates.Count; i++)
            {
                for (int j = i + 1; j < coordinates.Count; j++)
                {
                    double distance = GetDistance(coordinates[i], coordinates[j]);
                    connectionCosts.Add((coordinates[i], coordinates[j]), distance);
                }
            }

            var sortedList = connectionCosts.OrderBy(x => x.Value).Select(x => x.Key).ToList();

            return sortedList;
        }

        private double GetDistance(Coordinate a, Coordinate b)
        {
            long x = a.X - b.X;
            long y = a.Y - b.Y;
            long z = a.Z - b.Z;

            return Math.Sqrt(x * x + y * y + z * z);
        }
    }
}