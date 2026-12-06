namespace day06;

public static class Day06
{
    public static Dictionary<int, Node> Graph { get; set; } = [];

    public static int Part1(string input)
    {
        foreach (var line in input.Split('\n'))
        {
            var parts = line.Split("-");
            var node = new Node(int.Parse(parts[0]));

            foreach (var neighbour in parts[1].Split(","))
            {
                var neighbourNode = new Node(int.Parse(neighbour));
                // neighbour exists, so add node to its children
                if (Graph.ContainsKey(int.Parse(neighbour)))
                {
                    Graph[int.Parse(neighbour)].Children.Add(node);
                }
                else
                {
                    neighbourNode.Children.Add(node);
                    Graph[int.Parse(neighbour)] = neighbourNode;
                }

                // node exists, so add neighbour to its children if not already present
                if (Graph.TryGetValue(node.Value, out Node? value))
                {
                    value.Children.Add(neighbourNode);
                }
                else
                {
                    node.Children.Add(neighbourNode);
                    Graph[node.Value] = node;
                }
            }
        }

        var nodeWithMinEccentricity = Graph.Values.First();
        var minEccentricity = int.MaxValue;
        foreach (var node in Graph.Values)
        {
            var eccentricity = BFS(node);
            if (eccentricity < minEccentricity)
            {
                minEccentricity = eccentricity;
                nodeWithMinEccentricity = node;
            }

            foreach (var initialNode in Graph.Values)
            {
                // clear eccentricity for all nodes for next BFS
                initialNode.Eccentricity = 0;
            }
        }

        return nodeWithMinEccentricity.Value;
    }

    private static int BFS(Node start)
    {
        var queue = new Queue<Node>();
        var visited = new HashSet<int>();
        queue.Enqueue(start);
        visited.Add(start.Value);
        var maxEccentricity = 0;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var child in current.Children)
            {
                if (!visited.Contains(child.Value))
                {
                    var newChild = Graph[child.Value];
                    newChild.Eccentricity = current.Eccentricity + 1;
                    maxEccentricity = Math.Max(maxEccentricity, newChild.Eccentricity);
                    queue.Enqueue(Graph[child.Value]);
                    visited.Add(child.Value);
                }
            }
        }

        return maxEccentricity;
    }

    public static int Part2(string input)
    {
        return 0;
    }
}

public class Node(int value)
{
    public int Value { get; set; } = value;
    public int Eccentricity { get; set; } = 0;
    public HashSet<Node> Children { get; set; } = [];
}