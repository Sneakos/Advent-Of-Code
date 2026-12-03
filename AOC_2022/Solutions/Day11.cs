using System.Security.Cryptography.X509Certificates;

namespace AOC_2022
{
    public class Day11 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            int rounds = 20;

            //parallel arrays
            List<Monkey> monkeys = [];
            List<long> monkeyItemCount = [];

            GetMonkeyData(input, monkeys, monkeyItemCount);
            RunRounds(rounds, monkeys, monkeyItemCount);

            monkeyItemCount.Sort();
            monkeyItemCount.Reverse();

            long total = monkeyItemCount[0] * monkeyItemCount[1];

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            int rounds = 10000;

            //parallel arrays
            List<Monkey> monkeys = [];
            List<long> monkeyItemCount = [];

            GetMonkeyData(input, monkeys, monkeyItemCount);
            RunRounds2(rounds, monkeys, monkeyItemCount);

            monkeyItemCount.Sort();
            monkeyItemCount.Reverse();

            long total = monkeyItemCount[0] * monkeyItemCount[1];

            return total.ToString();
        }

        int divisibleLCM = 1;

        private void GetMonkeyData(string[] input, List<Monkey> monkeys, List<long> monkeyItemCount)
        {
            for (int i = 0; i < input.Length; i += 7)
            {
                string startingItems = input[i + 1].Split(":")[1].Trim();
                string operation = input[i + 2].Split(":")[1].Trim();
                string test = input[i + 3].Split(":")[1].Trim();
                string trueResult = input[i + 4].Split(":")[1].Trim();
                string falseResult = input[i + 5].Split(":")[1].Trim();

                List<int> items = startingItems.Split(", ").Select(x => int.Parse(x)).ToList();
                var opParts = operation.Split(" ");
                string mathOp = opParts[3];
                string opMod = opParts[4];
                int divisibleTest = int.Parse(test.Split(" ")[2]);
                divisibleLCM *= divisibleTest;
                int trueMonkey = int.Parse(trueResult.Split(" ")[3]);
                int falseMonkey = int.Parse(falseResult.Split(" ")[3]);

                monkeys.Add(new Monkey(items, mathOp, opMod, divisibleTest, trueMonkey, falseMonkey));
                monkeyItemCount.Add(0);
            }
        }


        private void RunRounds(int rounds, List<Monkey> monkeys, List<long> monkeyItemCount)
        {
            for (int i = 0; i < rounds; i++)
            {
                for (int m = 0; m < monkeys.Count; m++)
                {
                    Monkey monkey = monkeys[m];
                    monkeyItemCount[m] += monkey.Items.Count;

                    while (monkey.Items.Count > 0)
                    {
                        long item = monkey.Items[0];
                        item = monkey.RunOperation(item);
                        item /= 3;
                        int newMonkey = monkey.GetMonkeyTarget(item);
                        monkeys[newMonkey].Items.Add(item);
                        monkey.Items.RemoveAt(0);
                    }
                }
            }
        }

        private void RunRounds2(int rounds, List<Monkey> monkeys, List<long> monkeyItemCount)
        {
            for (int i = 0; i < rounds; i++)
            {
                for (int m = 0; m < monkeys.Count; m++)
                {
                    Monkey monkey = monkeys[m];
                    monkeyItemCount[m] += monkey.Items.Count;

                    while (monkey.Items.Count > 0)
                    {
                        long item = monkey.Items[0];
                        item = monkey.RunOperation(item);
                        item %= divisibleLCM; //so this kind of makes sense in my head, but it was kinda a longshot that it would work. but it did!

                        int newMonkey = monkey.GetMonkeyTarget(item);
                        monkeys[newMonkey].Items.Add(item);
                        monkey.Items.RemoveAt(0);
                    }
                }
            }
        }
    }

    public class Monkey
    {
        public List<long> Items = [];

        private int _divisibleTest;
        private int _trueMonkey, _falseMonkey;
        private Func<long, long> _operation;

        public Monkey(List<int> startingItems, string mathOp, string opMod, int divisibleTest, int trueMonkey, int falseMonkey)
        {
            foreach (int item in startingItems)
            {
                Items.Add(item);
            }

            if (mathOp == "*")
            {
                if (opMod == "old")
                {
                    _operation = (old) => { return old * old; };
                }
                else
                {
                    int mod = int.Parse(opMod);
                    _operation = (old) => { return old * mod; };
                }
            }
            else if (mathOp == "+")
            {
                if (opMod == "old")
                {
                    _operation = (old) => { return old + old; };
                }
                else
                {
                    int mod = int.Parse(opMod);
                    _operation = (old) => { return old + mod; };
                }
            }

            _divisibleTest = divisibleTest;
            _trueMonkey = trueMonkey;
            _falseMonkey = falseMonkey;
        }

        public int GetMonkeyTarget(long item)
        {
            if (item % _divisibleTest == 0)
            {
                return _trueMonkey;
            }

            return _falseMonkey;
        }

        public long RunOperation(long item)
        {
            return _operation(item);
        }
    }
}