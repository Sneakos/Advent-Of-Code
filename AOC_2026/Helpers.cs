using System;
using System.Collections.Generic;
using System.Text;

namespace AOC_2026
{
    public class Location
    {
        public int Row { get; set; }
        public int Col { get; set; }

        public Location(int row, int col)
        {
            Row = row;
            Col = col;
        }
    }
}
