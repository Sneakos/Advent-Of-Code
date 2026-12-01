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
            Console.WriteLine(GetPartOneSolution());
        }

        public void SolvePartTwo()
        {
            Console.WriteLine(GetPartTwoSolution());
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