namespace AOC_2025
{
    public class Coordinate(int x, int y, int z)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
        public int Z { get; set; } = z;

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }

    public class Matrix
    {
        public static int[,] Rotate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[,] result = new int[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[j, rows - 1 - i] = matrix[i, j];
                }
            }
            return result;
        }

        public static bool AddMatrix(int[,] matrixA, int[,] matrixB, int matrixARows, 
                                     int matrixACols, int matrixBRows, int matrixBCols,
                                     int matrixAStartRow, int matrixAStartCol, int[,] result)
        {
            string ma = ToReadableString(matrixA);
            string mb = ToReadableString(matrixB);

            if (matrixAStartRow + matrixBRows > matrixARows) return false;
            if (matrixAStartCol + matrixBCols > matrixACols) return false;

            for (int i = 0; i < matrixBRows; i++)
            {
                for (int j = 0; j < matrixBCols; j++)
                {
                    int resultRow = matrixAStartRow + i;
                    int resultCol = matrixAStartCol + j;
                    int additionResult = matrixA[resultRow, resultCol] + matrixB[i, j];

                    if (additionResult > 1) return false;

                    result[resultRow, resultCol] = additionResult;
                }
            }

            return true;
        }

        public static string ToReadableString(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            string result = "";

            for(int i = 0; i < rows; i++)
            {
                for(int j = 0; j < cols; j++)
                {
                    result += matrix[i, j] == 1 ? "#" : ".";
                }
                result += "\n";
            }

            return result;
        }
    }
}