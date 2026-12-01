namespace AOC_2023
{
    public class Day07 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            long total = 0;
            List<Hand> handsWithBids = [];

            foreach (string line in input)
            {
                string[] parts = line.Split(' ');
                string hand = parts[0];
                int bid = int.Parse(parts[1]);
                Hand scoredHand = GetCardScore(hand);
                scoredHand.Bid = bid;
                handsWithBids.Add(scoredHand);
            }

            handsWithBids.Sort(new HandComparer());

            for (int i = 0; i < handsWithBids.Count; i++)
            {
                total += ((i + 1) * handsWithBids[i].Bid);
            }

            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            CardValues['J'] = 0;

            int total = 0;

            List<Hand> handsWithBids = [];

            foreach (string line in input)
            {
                string[] parts = line.Split(' ');
                string hand = parts[0];
                int bid = int.Parse(parts[1]);
                Hand scoredHand = GetBestHandScore(hand);
                scoredHand.Bid = bid;
                handsWithBids.Add(scoredHand);
            }

            handsWithBids.Sort(new HandComparer());

            for (int i = 0; i < handsWithBids.Count; i++)
            {
                total += ((i + 1) * handsWithBids[i].Bid);
            }

            return total.ToString();
        }

        public Hand GetBestHandScore(string hand)
        {
            List<Hand> hands = [];
            for(int i = 0; i < hand.Length; i++)
            {
                string newHand = hand;
                if (hand[i] != 'J')
                {
                    newHand = hand.Replace('J', hand[i]);
                }
                Hand scoredHand = GetCardScore(newHand);

                scoredHand.Cards = [];
                //rescore hands
                foreach (char c in hand)
                {
                    scoredHand.Cards.Add(CardValues[c]);
                }
                hands.Add(scoredHand);
            }

            hands.Sort(new HandComparer());

            return hands.Last();
        }

        //0 = High Card, 1 = One Pair, 2 = Two Pair, 3 = Three of a kind, 4 = Full House, 5 = Four of a kind, 6 = Five of a kind
        private Hand GetCardScore(string hand)
        {
            Hand scoredHand = new();

            var charArray = hand.ToCharArray();

            HashSet<char> set = [];

            foreach (char c in charArray)
            {
                set.Add(c);
                scoredHand.Cards.Add(CardValues[c]);
            }

            if (set.Count == 1) scoredHand.Score = 6; //five of a kind
            else if (set.Count == 2) //full house or four of a kind
            {
                if (hand.Count(x => x == hand[0]) == 4 || hand.Count(x => x == hand[1]) == 4)
                {
                    scoredHand.Score = 5; //four of a kind
                }
                else
                {
                    scoredHand.Score = 4; //full house
                }
            }
            else if (set.Count == 3) //three of a kind or two pair
            {

                if (hand.Count(x => x == hand[0]) == 3 || hand.Count(x => x == hand[1]) == 3 || hand.Count(x => x == hand[2]) == 3)
                {
                    scoredHand.Score = 3; //three of a kind
                }
                else
                {
                    scoredHand.Score = 2; //two pair
                }
            }
            else if (set.Count == 4) scoredHand.Score = 1; //one pair
            else scoredHand.Score = 0; //high card

            return scoredHand;
        }

        Dictionary<char, int> CardValues = new Dictionary<char, int>
        {
            {'1', 1 }, { '2', 2 }, {'3', 3 }, {'4', 4 }, 
            {'5', 5 }, {'6', 6 }, {'7', 7 }, {'8', 8 }, {'9', 9 },
            {'T', 10 }, {'J', 11 }, {'Q', 12 }, {'K', 13 }, {'A', 14 },
        };
    }

    public class Hand
    { 
        public int Score { get; set; }
        public List<int> Cards { get; set; } = [];
        public int Bid { get; set; }
    }

    public class HandComparer : Comparer<Hand>
    {
        public override int Compare(Hand? x, Hand? y)
        {
            if (x == null || y == null) return 1;

            if (x.Score < y.Score) return -1;
            if (x.Score > y.Score) return 1;

            for(int i = 0; i < x.Cards.Count; i++)
            {
                if (x.Cards[i] < y.Cards[i])
                {
                    return -1;
                }
                else if (x.Cards[i] > y.Cards[i])
                {
                    return 1;
                }
            }

            return 0;
        }
    }
}