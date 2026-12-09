using System.Diagnostics;

namespace AOC
{
    public abstract class Solution
    {
        private string[] _testInput = null;
        private string[] _input = null;

        public string[] TestInput
        {
            get
            {
                _testInput ??= ReadFile("00.txt");
                return _testInput;
            }
        }

        public string[] Input
        {
            get
            {
                if (_input == null)
                {
                    string dayNum = GetType().Name.Replace("Day", "");
                    _input = ReadFile(dayNum + ".txt");
                }
                return _input;
            }
        }

        public void SolvePartOne()
        {
            var sw = Stopwatch.StartNew();

            Console.WriteLine(GetPartOneSolution());

            sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"Run Time: {sw.Elapsed.TotalMilliseconds:F4} ms");
        }

        public void SolvePartTwo()
        {
            var sw = Stopwatch.StartNew();

            Console.WriteLine(GetPartTwoSolution());

            sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"Run Time: {sw.Elapsed.TotalMilliseconds:F4} ms");
        }

        private string[] ReadFile(string fileName)
        {
            try
            {
                string _relPath = "..\\..\\..\\Inputs\\";
                return File.ReadAllLines(_relPath + fileName);
            }
            catch
            {
                return [];
            }
        }

        public abstract string GetPartOneSolution();
        public abstract string GetPartTwoSolution();
    }
}