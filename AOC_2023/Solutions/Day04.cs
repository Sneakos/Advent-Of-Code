namespace AOC_2023
{
    public class Day04 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            long total = 0;

            foreach(string line in input)
            {
                LottoTicket ticket = new(line);
                total += ticket.CalculatePoints();
            }
            
            return total.ToString();
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            long total = 0;

            Dictionary<int, List<LottoTicket>> tickets = [];
            Dictionary<int, LottoTicket> ticketQueue = [];
            int maxCardId = 0;

            foreach (string line in input)
            {
                LottoTicket ticket = new(line);
                tickets.Add(ticket.CardID, [ticket]);
                maxCardId = ticket.CardID;
            }

            for(int cardId = 1; cardId <= maxCardId; cardId++)
            {
                int matches = tickets[cardId][0].GetMatchCount();
                for (int i = 0; i < tickets[cardId].Count; i++)
                {
                    LottoTicket ticket = tickets[cardId][i];
                    //matches = ticket.GetMatchCount();
                    for (int k = 1; k <= matches; k++)
                    {
                        tickets[ticket.CardID + k].Add(tickets[ticket.CardID + k][0]);
                    }
                }
                total += tickets[cardId].Count;
            }

            return total.ToString();
        }
    }

    class LottoTicket
    {
        public int CardID;
        public List<int> WinningNumbers = [];
        public List<int> PlayerNumbers = [];

        public LottoTicket(string line)
        {
            string[] parts1 = line.Split(": ");
            string[] parts2 = parts1[1].Split(" | ");
            string[] wNums = parts2[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] pNums = parts2[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string numStr in wNums)
            {
                WinningNumbers.Add(int.Parse(numStr));
            }

            foreach (string numStr in pNums)
            {
                PlayerNumbers.Add(int.Parse(numStr));
            }

            CardID = int.Parse(parts1[0].Replace("Card ", ""));
        }

        public int GetMatchCount()
        {
            int matches = 0;
            foreach (int number in PlayerNumbers)
            {
                if (WinningNumbers.Contains(number))
                {
                    matches++;
                }
            }

            return matches;
        }

        public long CalculatePoints()
        {
            long points = 0;
            foreach(int number in PlayerNumbers)
            {
                if (WinningNumbers.Contains(number))
                {
                    if (points == 0)
                    {
                        points = 1;
                    }
                    else
                    {
                        points *= 2;
                    }
                }
            }

            return points;
        }
    }
}