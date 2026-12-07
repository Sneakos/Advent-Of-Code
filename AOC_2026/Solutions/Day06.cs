namespace AOC_2026
{
    public class Day06 : Solution
    {
        public override string GetPartOneSolution()
        {
            string[] input = Input;

            List<LightNode> nodes = GetNodes(input);

            List<List<LightNode>> layers = [];

            int currentLayer = 0;

            layers.Add([]);
            layers[currentLayer].AddRange(nodes.Where(x => x.GetEdgeCount() <= 3));

            while (true)
            {
                layers.Add([]);
                foreach (LightNode node in layers[currentLayer])
                {
                    foreach (LightNode edge in node.Edges)
                    {
                        if (layers[currentLayer].Contains(edge) == false &&
                            (currentLayer == 0 || layers[currentLayer - 1].Contains(edge) == false))
                        {
                            if (layers[currentLayer + 1].Contains(edge) == false)
                            {
                                
                                layers[currentLayer + 1].Add(edge);
                            }
                        }
                    }
                }
                currentLayer++;
                if (layers[currentLayer].Count <= 1)
                {
                    break;
                }
            }

            string total = layers[currentLayer][0].Value;
            
            return total;
        }

        public override string GetPartTwoSolution()
        {
            string[] input = Input;

            List<LightNode> nodes = GetNodes(input);

            List<List<LightNode>> layers = [];

            Dictionary<LightNode, int> nodeLayers = new();

            int currentLayer = 0;

            layers.Add([]);
            layers[currentLayer].AddRange(nodes.Where(x => x.GetEdgeCount() <= 3));
            foreach(LightNode node in layers[currentLayer])
            {
                node.Layer = currentLayer;
                nodeLayers.Add(node, currentLayer);
            }

            while (true)
            {
                layers.Add([]);
                foreach (LightNode node in layers[currentLayer])
                {
                    foreach (LightNode edge in node.Edges)
                    {
                        if (edge.Layer == -1)
                        {
                            layers[currentLayer + 1].Add(edge);
                            edge.Layer = currentLayer + 1;
                        }
                    }
                }
                currentLayer++;
                if (layers[currentLayer].Count <= 1)
                {
                    break;
                }
            }

            LightNode node2026 = nodes.First(x => x.Value == "2026");
            LightNode node2 = nodes.First(x => x.Value == "2");
            LightNode node3 = nodes.First(x => x.Value == "3");

            LightNode walkerNode = node2026;

            for (int layer = node2026.Layer - 1; layer >= node3.Layer; layer--)
            {
                walkerNode = walkerNode.Edges.First(x => x.Layer == layer);
            }

            var paths = walkerNode.Edges.Where(x => x.Layer == node3.Layer).ToList();

            //sooo, I ran this program a few times to determine which path to take, and I don't want to try and 
            //program some logic to make this work with the "most optimal" path, so I'm just going to hardcode the path I want to take.
            //This is a bit of a hack, but it works for this problem, and I'm not going to spend the time to make it more elegant
            var path2 = paths[1];
            LightNode previous = node2026;
            int cols = 0;
            while (true)
            {
                var next = path2.Edges.First(x => x.Value != previous.Value && x.Layer == node3.Layer);
                if (next.Value == "3")
                {
                    break; //this won't ever be hit, 2026 is in the top edge, and node 3 is on the right edge. so just go till we hit a corner to determine cols
                }
                if (next.Edges.Count(x => x.Layer == node3.Layer - 1) > 1)
                {
                    break;
                }
                cols++;
                previous = path2;
                path2 = next;
            }

            int row = node2.Location.Row - (node2026.Layer - node2.Layer);
            int col = node3.Location.Col - cols;

            string total = $"{col},{row}";

            return total;
        }

        private List<LightNode> GetNodes(string[] input)
        {
            List<LightNode> nodes = [];

            foreach (string line in input)
            {
                string[] parts = line.Split('-');
                LightNode lightNode = new(parts[0]);
                int index = nodes.IndexOf(lightNode);
                if (index == -1)
                {
                    nodes.Add(lightNode);
                }
                else
                {
                    lightNode = nodes[index];
                }

                string[] edges = parts[1].Split(',');
                foreach (string edge in edges)
                {
                    LightNode edgeNode = new(edge);
                    index = nodes.IndexOf(edgeNode);
                    if (index == -1)
                    {
                        nodes.Add(edgeNode);
                    }
                    else
                    {
                        edgeNode = nodes[index];
                    }

                    edgeNode.AddEdge(lightNode);
                    lightNode.AddEdge(edgeNode);
                }
            }

            foreach(LightNode node in nodes)
            {
                if (node.Value == "1")
                {
                    node.Location = new Location(30, 47);
                }
                if (node.Value == "2")
                {
                    node.Location = new Location(59, 29);
                }
                if (node.Value == "3")
                {
                    node.Location = new Location(35, 56);
                }
            }

            return nodes;
        }
    }

    public class LightNode
    {
        public List<LightNode> Edges = [];
        public string Value { get; set; }
        public int Layer { get; set; } = -1;
        public Location? Location { get; set; }

        public LightNode(string value)
        {
            Value = value;
        }

        public void AddEdge(LightNode node)
        {
            Edges.Add(node);
        }

        public int GetEdgeCount()
        {
            return Edges.Count;
        }

        public override bool Equals(object? obj)
        {
            if (obj is LightNode node)
            {
                return Value == node.Value;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }
}