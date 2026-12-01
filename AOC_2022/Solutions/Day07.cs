namespace AOC_2022
{
    public class Day07 : Solution
    {
        long totalDiskSpace = 70000000;
        long spaceNeeded = 30000000;

        long maxSize = 100000;

        public override string GetPartOneSolution()
        {
            DirectoryNode parentNode = BuildTree();

            GetTotalSize(parentNode);

            string close = dirs.Where(x => x <= maxSize).Sum().ToString();
            return dirsUnderTotal.ToString();
        }

        public override string GetPartTwoSolution()
        {

            DirectoryNode parentNode = BuildTree();

            long totalSize = GetTotalSize(parentNode);

            long unusedSpace = totalDiskSpace - totalSize;

            long spaceToClear = spaceNeeded - unusedSpace;

            long toDel = dirs.Where(x => x >= spaceToClear).Min();

            return toDel.ToString();
        }
        
        private DirectoryNode BuildTree()
        {
            string[] input = Input;

            DirectoryNode parentNode = new() { Name = "/" };
            DirectoryNode walkerNode = parentNode;

            for (int i = 0; i < input.Length; i++)
            {
                string line = input[i];
                if (line == "$ cd /")
                {
                    walkerNode = parentNode;
                }
                else if (line.StartsWith("$ cd "))
                {
                    string newNodeName = line.Replace("$ cd ", "");
                    if (newNodeName == "..")
                    {
                        walkerNode = walkerNode.Parent;
                    }
                    else
                    {
                        walkerNode = walkerNode.GetChildNode(newNodeName);
                    }
                }
                else if (line == "$ ls")
                {
                    for (i = i + 1; i < input.Length && input[i][0] != '$'; i++)
                    {
                        string[] parts = input[i].Split(" ");

                        string name = parts[1];
                        if (parts[0] == "dir")
                        {
                            DirectoryNode child = new() { Name = name, Parent = walkerNode };
                            walkerNode.AddChildDirectory(child);
                        }
                        else
                        {
                            long size = long.Parse(parts[0]);
                            walkerNode.AddFile(name, size);
                        }
                    }
                    i--;
                }
            }

            return parentNode;
        }

        long dirsUnderTotal = 0;
        List<long> dirs = [];

        public long GetTotalSize(DirectoryNode node)
        {
            long size = node.Size;

            foreach (DirectoryNode child in node.Children)
            {
                size += GetTotalSize(child);
            }

            if (size <= maxSize)
            {
                dirsUnderTotal += size;
            }

            dirs.Add(size);

            return size;
        }
    }

    public class DirectoryNode
    {
        public List<DirectoryNode> Children { get; set; } = [];
        public Dictionary<string, long> Files { get; set; } = [];
        public DirectoryNode Parent = null;
        public string Name { get; set; } = "";
        public long Size
        {
            get
            {
                return Files.Values.Sum();
            }
        }

        public void AddFile(string file, long size)
        {
            Files[file] = size;
        }

        public void AddChildDirectory(DirectoryNode node)
        {
            if (Children.Any(x => x.Name == node.Name) == false)
            {
                Children.Add(node);
            }
        }

        public DirectoryNode GetChildNode(string name)
        {
            return Children.First(x => x.Name == name);
        }
    }
}