namespace AOC_2025
{
    public class Day12 : Solution
    {
        public override string GetPartOneSolution()
        {
            int total = 0;
            var input = TestInput;

            TreeConfig treeConfig = new TreeConfig(input);

            for(int i = 0; i < treeConfig.TreeSizes.Count; i++)
            {
                int treeWidth = treeConfig.TreeSizes[i].width;
                int treeLength = treeConfig.TreeSizes[i].length;
                int[,] tree = new int[treeWidth, treeLength];
                int[,] shape = treeConfig.PresentShapes[i];

                List<int[,]> shapesToAdd = [];

                for(int j = 0; j < treeConfig.Presents[i].Count; j++)
                {
                    for (int k = 0; k < treeConfig.Presents[i][j]; k++)
                    {
                        shapesToAdd.Add(treeConfig.PresentShapes[j]);
                    }
                }

                bool canSolve = Solve(tree, shapesToAdd, 0);       
                
                if (canSolve)
                {
                    total++;
                }    
            }

            return total.ToString();
        }

        public bool Solve(int[,] tree, List<int[,]> shapesToAdd, int currShape)
        {
            string treeStr = Matrix.ToReadableString(tree);

            if (currShape == shapesToAdd.Count) 
                return true;
            string currShapeStr = Matrix.ToReadableString(shapesToAdd[currShape]);

            string helperStr = "";

            int rowsTree = tree.GetLength(0);
            int colsTree = tree.GetLength(1);

            int rowsShape = shapesToAdd[currShape].GetLength(0);
            int colsShape = shapesToAdd[currShape].GetLength(1);

            for (int startRow = 0; startRow < rowsTree; startRow++)
            {
                for (int startCol = 0; startCol < colsTree; startCol++)
                {
                    int[,] checkShape = shapesToAdd[currShape];
                    for (int rI = 0; rI < 4; rI++)
                    {
                        int[,] resultMatrix = new int[rowsTree, colsTree];
                        for(int rmI = 0; rmI < rowsTree; rmI++)
                        {
                            for(int rmK  = 0; rmK < colsTree; rmK++)
                            {
                                resultMatrix[rmI, rmK] = tree[rmI, rmK];
                            }
                        }
                        string ressult = Matrix.ToReadableString(resultMatrix);
                        bool success = Matrix.AddMatrix(tree, checkShape, rowsTree, colsTree, rowsShape, colsShape, startRow, startCol, resultMatrix);
                        if (success)
                        {
                            helperStr = Matrix.ToReadableString(resultMatrix);
                            success = Solve(resultMatrix, shapesToAdd, currShape + 1);
                            if (success)
                            {
                                return true;
                            }
                        }
                        checkShape = Matrix.Rotate(checkShape);
                        helperStr = Matrix.ToReadableString(checkShape);
                    }
                }
            }

            return false;
        }

        public override string GetPartTwoSolution()
        {
            int total = 0;
            var input = TestInput;

            return total.ToString();
        }
    }

    public class TreeConfig
    {
        public List<int[,]> PresentShapes = [];
        public List<int[,]> AllPresentShapes = [];
        public List<(int length, int width)> TreeSizes = [];
        public List<List<int>> Presents = [];

        public TreeConfig(string[] input)
        {
            LoadInput(input);
        }

        private void LoadInput(string[] input)
        {
            int set2Index = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i].Contains("x"))
                {
                    set2Index = i;
                    break;
                }
            }

            for (int lineIndex = 1; lineIndex < set2Index; lineIndex += 5)
            {
                int[,] shape = new int[3, 3];
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        char c = input[lineIndex + i][j];
                        int num = 0;
                        if (c == '#')
                        {
                            num = 1;
                        }
                        shape[i, j] = num;
                    }
                }
                PresentShapes.Add(shape);
            }

            for (int lineIndex = set2Index; lineIndex < input.Length; lineIndex++)
            {
                string[] split = input[lineIndex].Split(": ");
                string[] treeParts = split[0].Split("x");
                int length = int.Parse(treeParts[0]);
                int width = int.Parse(treeParts[1]);
                TreeSizes.Add((length, width));

                string[] presents = split[1].Split(" ");
                List<int> presentCount = [];
                foreach (string s in presents)
                {
                    presentCount.Add(int.Parse(s));
                }
                Presents.Add(presentCount);
            }
        }
    }
}