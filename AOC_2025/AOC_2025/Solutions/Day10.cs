using System.Diagnostics;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AOC_2025
{
    public class Day10 : Solution
    {
        public override string GetPartOneSolution()
        {
            long total = 0;
            var input = TestInput;            

            foreach(string line in input)
            {
                long best = long.MaxValue;
                Machine machine = new(line);

                for(int mask = 0; mask < (1 << machine.Buttons.Count); mask++) //2^lightCount
                {
                    int lights = 0;

                    for (int i = 0; i < machine.Buttons.Count; i++)
                    {
                        if ((mask & (1 << i)) != 0)
                            lights ^= machine.Buttons[i];
                    }

                    if (lights == machine.Lights)
                    {
                        best = Math.Min(best, BitOperations.PopCount((uint)mask));
                    }
                }

                total += best;
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            int total = 0;
            var input = Input;
            int i = 0;
            foreach(string line in input)
            {
                string lights = line.Split(" ")[0];
                Machine machine = new(line);
                Console.Write($"[{i++}] Solving machine with {machine.Switches.Count} buttons and {machine.Joltages.Count} jolatges ({lights}) - ");
                ButtonPuzzleSolver buttonPuzzleSolver = new ButtonPuzzleSolver(machine.Switches, machine.Joltages.Count);
                int result = buttonPuzzleSolver.Solve(machine.Joltages.ToArray());
                Console.WriteLine(result);
                total += result;
            }

            return total.ToString();
        }
    }

    public class Machine
    {
        public int Lights { get; set; } = 0;
        public List<int> Buttons { get; set; } = [];
        public List<int[]> Switches { get; set; } = [];
        public List<int> Joltages { get;set;  } = [];
        public int LightCount { get; set; } = 0;

        public Machine(string input)
        {
            string[] parts1 = input.Split("] ");
            string lightBinary = "";
            foreach (char c in parts1[0])
            {
                if (c == '.')
                {
                    lightBinary += "0";
                }
                else if (c == '#')
                {
                    lightBinary += "1";
                }
            }
            LightCount = lightBinary.Length;
            Lights = int.Parse(lightBinary, System.Globalization.NumberStyles.BinaryNumber);
            string[] parts2 = parts1[1].Split(" {");

            string[] buttons = parts2[0].Split(" ");
            foreach(string button in buttons)
            {
                List<int> buttonSet = [];
                string[] lightSwitches = button.Replace("(", "").Replace(")", "").Split(",");
                string buttonBinary = lightBinary.Replace("1", "0"); // 0000
                int[] delta = new int[lightBinary.Length];
                var switches = new int[lightSwitches.Length];
                int i = 0;
                foreach(string b in lightSwitches)
                {
                    int index = int.Parse(b);
                    switches[i++] = index;
                    buttonBinary = buttonBinary.Substring(0, index) + "1" + ((index + 1) >= buttonBinary.Length ? "" : buttonBinary.Substring(index + 1));
                }
                int lightSwitch = int.Parse(buttonBinary, System.Globalization.NumberStyles.BinaryNumber);
                Buttons.Add(lightSwitch);
                Switches.Add(switches);
            }

            string[] joltages = parts2[1].Replace("}", "").Split(",");
            foreach(string joltage in joltages)
            {
                Joltages.Add(int.Parse(joltage));
            }
        }

        public Machine(int lights, List<int> buttons, List<int> joltages)
        {
            Lights = lights;
            Buttons = buttons;
            Joltages = joltages;
        }
    }

/// <summary>
/// Minimizes sum(x_i) subject to A x = target, x_i >= 0 integer,
/// where A is the 0/1 button-coverage matrix. This is a small MILP.
///
/// Approach: branch-and-bound over variable bounds [lower_i, upper_i], using
/// the LP relaxation (solved via Big-M simplex) as the bounding function at
/// each node. The old approach (DFS over press-counts with a max(remaining)
/// lower bound) explodes on inputs with heavy button overlap and large target
/// values, because that bound is very weak. The LP bound is the true fractional
/// optimum, which for these 0/1 covering matrices is usually integral or
/// near-integral already -- in practice most instances solve at the root node.
/// </summary>
    public class SimplexResult
    {
        public bool Feasible;
        public double ObjectiveValue;
        public double[] Solution = Array.Empty<double>();
    }

    static class SimplexSolver
    {
        // Minimize c^T x  s.t.  Aeq x = beq,  Ale x <= ble,  x >= 0
        // (beq assumed adjusted so components are >= 0 by caller; if not, rows are flipped)
        public static SimplexResult Solve(double[] c, double[][] Aeq, double[] beq, double[][] Ale, double[] ble)
        {
            int nVars = c.Length;
            int nEq = Aeq.Length;
            int nLe = Ale.Length;

            Aeq = Aeq.Select(r => (double[])r.Clone()).ToArray();
            beq = (double[])beq.Clone();

            for (int i = 0; i < nEq; i++)
            {
                if (beq[i] < 0)
                {
                    for (int k = 0; k < nVars; k++) Aeq[i][k] = -Aeq[i][k];
                    beq[i] = -beq[i];
                }
            }

            int nSlack = nLe;
            int nArt = nEq;
            int totalVars = nVars + nSlack + nArt;
            int totalRows = nEq + nLe;
            const double bigM = 1e7;
            const double eps = 1e-7;

            double[,] tab = new double[totalRows + 1, totalVars + 1];
            int[] basis = new int[totalRows];

            int row = 0;
            for (int i = 0; i < nEq; i++)
            {
                for (int k = 0; k < nVars; k++) tab[row, k] = Aeq[i][k];
                int artCol = nVars + nSlack + i;
                tab[row, artCol] = 1;
                tab[row, totalVars] = beq[i];
                basis[row] = artCol;
                row++;
            }
            for (int i = 0; i < nLe; i++)
            {
                for (int k = 0; k < nVars; k++) tab[row, k] = Ale[i][k];
                int slackCol = nVars + i;
                tab[row, slackCol] = 1;
                tab[row, totalVars] = ble[i];
                basis[row] = slackCol;
                row++;
            }

            double[] cost = new double[totalVars];
            for (int k = 0; k < nVars; k++) cost[k] = c[k];
            for (int k = 0; k < nArt; k++) cost[nVars + nSlack + k] = bigM;

            for (int k = 0; k <= totalVars; k++)
            {
                double z = 0;
                for (int r = 0; r < totalRows; r++) z += cost[basis[r]] * tab[r, k];
                tab[totalRows, k] = (k < totalVars ? cost[k] : 0) - z;
            }

            for (int iter = 0; iter < 5000; iter++)
            {
                int pivotCol = -1;
                double best = -eps;
                for (int k = 0; k < totalVars; k++)
                {
                    if (tab[totalRows, k] < best) { best = tab[totalRows, k]; pivotCol = k; }
                }
                if (pivotCol == -1) break; // optimal

                int pivotRow = -1;
                double bestRatio = double.PositiveInfinity;
                for (int r = 0; r < totalRows; r++)
                {
                    if (tab[r, pivotCol] > 1e-9)
                    {
                        double ratio = tab[r, totalVars] / tab[r, pivotCol];
                        if (ratio < bestRatio - 1e-12) { bestRatio = ratio; pivotRow = r; }
                    }
                }
                if (pivotRow == -1) return new SimplexResult { Feasible = false }; // unbounded (shouldn't occur, problem is bounded)

                double pivotVal = tab[pivotRow, pivotCol];
                for (int k = 0; k <= totalVars; k++) tab[pivotRow, k] /= pivotVal;
                for (int r = 0; r <= totalRows; r++)
                {
                    if (r == pivotRow) continue;
                    double factor = tab[r, pivotCol];
                    if (Math.Abs(factor) < 1e-12) continue;
                    for (int k = 0; k <= totalVars; k++) tab[r, k] -= factor * tab[pivotRow, k];
                }
                basis[pivotRow] = pivotCol;
            }

            for (int r = 0; r < totalRows; r++)
            {
                if (basis[r] >= nVars + nSlack && tab[r, totalVars] > 1e-6)
                    return new SimplexResult { Feasible = false }; // artificial variable stuck positive -> infeasible
            }

            double[] solution = new double[nVars];
            for (int r = 0; r < totalRows; r++)
                if (basis[r] < nVars) solution[basis[r]] = tab[r, totalVars];

            double objVal = 0;
            for (int k = 0; k < nVars; k++) objVal += c[k] * solution[k];

            return new SimplexResult { Feasible = true, ObjectiveValue = objVal, Solution = solution };
        }
    }

    public class ButtonPuzzleSolver
    {
        private readonly int[][] buttons;
        private readonly int n, m;
        private bool[][] covers = null!;
        private List<int>[] rowButtons = null!;
        private int best;
        private int[]? bestSolution;

        public ButtonPuzzleSolver(List<int[]> buttonList, int arraySize)
        {
            buttons = buttonList.ToArray();
            n = arraySize;
            m = buttons.Length;
        }

        public int Solve(int[] target) => Solve(target, out _);

        public int Solve(int[] target, out int[]? pressCounts)
        {
            if (target.Length != n) throw new ArgumentException("Target size mismatch");

            covers = new bool[m][];
            for (int i = 0; i < m; i++)
            {
                covers[i] = new bool[n];
                foreach (var idx in buttons[i]) covers[i][idx] = true;
            }

            rowButtons = new List<int>[n];
            for (int j = 0; j < n; j++) rowButtons[j] = new List<int>();
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (covers[i][j]) rowButtons[j].Add(i);

            for (int j = 0; j < n; j++)
            {
                if (target[j] > 0 && rowButtons[j].Count == 0) { pressCounts = null; return -1; }
                if (target[j] < 0) { pressCounts = null; return -1; }
            }

            double[] upper0 = new double[m];
            for (int i = 0; i < m; i++)
            {
                double mn = double.PositiveInfinity;
                foreach (var idx in buttons[i]) mn = Math.Min(mn, target[idx]);
                upper0[i] = double.IsInfinity(mn) ? 0 : mn;
            }
            double[] lower0 = new double[m];

            best = int.MaxValue;
            bestSolution = null;

            Recurse(target, lower0, upper0);

            pressCounts = bestSolution;
            return best == int.MaxValue ? -1 : best;
        }

        private void Recurse(int[] target, double[] lower, double[] upper)
        {
            // Cheap infeasibility check before invoking simplex
            for (int j = 0; j < n; j++)
            {
                double mn = 0, mx = 0;
                foreach (var i in rowButtons[j]) { mn += lower[i]; mx += upper[i]; }
                if (target[j] < mn - 1e-9 || target[j] > mx + 1e-9) return;
            }

            double[][] Aeq = new double[n][];
            double[] beq = new double[n];
            for (int j = 0; j < n; j++)
            {
                Aeq[j] = new double[m];
                double sub = 0;
                for (int i = 0; i < m; i++)
                {
                    if (covers[i][j]) { Aeq[j][i] = 1.0; sub += lower[i]; }
                }
                beq[j] = target[j] - sub;
            }

            double[][] Ale = new double[m][];
            double[] ble = new double[m];
            for (int i = 0; i < m; i++)
            {
                Ale[i] = new double[m];
                Ale[i][i] = 1.0;
                ble[i] = upper[i] - lower[i];
            }

            double[] c = Enumerable.Repeat(1.0, m).ToArray();
            var res = SimplexSolver.Solve(c, Aeq, beq, Ale, ble);
            if (!res.Feasible) return;

            double lpBound = res.ObjectiveValue + lower.Sum();
            int lpBoundInt = (int)Math.Ceiling(lpBound - 1e-6);
            if (lpBoundInt >= best) return;

            double[] x = new double[m];
            for (int i = 0; i < m; i++) x[i] = res.Solution[i] + lower[i];

            int fracIdx = -1;
            double fracDist = 1e-6;
            for (int i = 0; i < m; i++)
            {
                double f = x[i] - Math.Floor(x[i] + 1e-9);
                double d = Math.Min(f, 1 - f);
                if (d > fracDist) { fracDist = d; fracIdx = i; }
            }

            if (fracIdx == -1)
            {
                int[] xi = x.Select(v => (int)Math.Round(v)).ToArray();
                int val = xi.Sum();
                if (val < best) { best = val; bestSolution = xi; }
                return;
            }

            double v = x[fracIdx];

            double[] upper2 = (double[])upper.Clone();
            upper2[fracIdx] = Math.Floor(v + 1e-9);
            if (upper2[fracIdx] >= lower[fracIdx] - 1e-9) Recurse(target, lower, upper2);

            double[] lower2 = (double[])lower.Clone();
            lower2[fracIdx] = Math.Ceiling(v - 1e-9);
            if (lower2[fracIdx] <= upper[fracIdx] + 1e-9) Recurse(target, lower2, upper);
        }
    }
}