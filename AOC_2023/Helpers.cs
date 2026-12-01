namespace AOC_2023
{
    public class Point(int row, int col)
    {
        public int Row = row;
        public int Col = col;

        public bool Valid(int maxRows, int maxCols)
        {
            return Row >= 0 && Col >= 0 && Row < maxRows && Col < maxCols;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Point point)
            {
                return point.Col == Col && point.Row == Row;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Col);
        }

        public override string ToString()
        {
            return $"({Row}, {Col})";
        }
    }
}
