namespace AOC_2022
{
    public class Location
    {
        public Location(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public int Row { get; set; }
        public int Col { get; set; }

        public override string ToString()
        {
            return $"({Row},{Col})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Location loc)
            {
                return loc.Row == Row && loc.Col == Col;
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Col);
        }
    }
}
