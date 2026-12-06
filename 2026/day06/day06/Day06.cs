namespace day06;

public static class Day06
{
    public static Dictionary<int, Node> Graph { get; set; } = [];

    public static int Part1(string input)
    {
        InitializeGraph(input);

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

    private static void InitializeGraph(string input)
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

    public static Tuple<int, int> Part2(string input, int nodeToFind, int node1X = 47, int node1Y = 30, int node2X = 29, int node2Y = 59, int node3X = 56, int node3Y = 35)
    {
        var result = Tuple.Create(0, 0);
        Graph.Clear();
        InitializeGraph(input);

        var node1 = Graph.Values.First(x => x.Value == 1);
        node1.XCoord = node1X;
        node1.YCoord = node1Y;
        var node2 = Graph.Values.First(x => x.Value == 2);
        node2.XCoord = node2X;
        node2.YCoord = node2Y;
        var node3 = Graph.Values.First(x => x.Value == 3);
        node3.XCoord = node3X;
        node3.YCoord = node3Y;
        var stopNode = Graph.Values.First(x => x.Value == nodeToFind);

        // Identify the corner nodes of the graph (nodes with exactly 2 children) and select two corners c0 and c1 to define the coordinate system.
        var corners = Graph.Values.Where(n => n.Children.Count == 2).ToList();
        var c0 = corners[0];
        var distC0 = CalculateNodeDistances(c0);
        var c1 = corners.Skip(1).MinBy(c => distC0[c.Value])!;
        int w = distC0[c1.Value];
        var distC1 = CalculateNodeDistances(c1);

        // Compute the coordinates (a, b) for each known node relative to the corners c0 and c1 using distances and side length w
        int a1 = (distC0[1] - distC1[1] + w) / 2;
        int b1 = (distC0[1] + distC1[1] - w) / 2;
        int a2 = (distC0[2] - distC1[2] + w) / 2;
        int b2 = (distC0[2] + distC1[2] - w) / 2;
        int a3 = (distC0[3] - distC1[3] + w) / 2;
        int b3 = (distC0[3] + distC1[3] - w) / 2;

        // Compute the coordinates (a, b) for the stop node relative to the corners c0 and c1 using distances and side length w
        int aStop = (distC0[nodeToFind] - distC1[nodeToFind] + w) / 2;
        int bStop = (distC0[nodeToFind] + distC1[nodeToFind] - w) / 2;

        (int, int)[] local = [(a1, b1), (a2, b2), (a3, b3)];
        Node[] nodesWithKnownCoords = [node1, node2, node3];

        Func<int, int, (int, int)>[] orientations =
        [
            (a, b) => (a, b), // Identity (no transformation)
            (a, b) => (-a, b), // Reflect over the y-axis
            (a, b) => (a, -b), // Reflect over the x-axis
            (a, b) => (-a, -b), // Reflect over both axes
            (a, b) => (b, a), // Reflect over the line y = x
            (a, b) => (-b, a), // Reflect over the line y = -x
            (a, b) => (b, -a), // Rotate 90 degrees clockwise
            (a, b) => (-b, -a), // Rotate 90 degrees counterclockwise
        ];

        foreach (var f in orientations)
        {
            var (p, q) = f(a1, b1);
            int dx = node1.XCoord - p, dy = node1.YCoord - q;

            bool fits = Enumerable.Range(0, 3).All(i =>
            {
                var (x, y) = f(local[i].Item1, local[i].Item2);
                return x + dx == nodesWithKnownCoords[i].XCoord && y + dy == nodesWithKnownCoords[i].YCoord;
            });

            if (fits)
            {
                var (sx, sy) = f(aStop, bStop);
                result = Tuple.Create(sx + dx, sy + dy);
            }
        }

        return result;
    }

    private static Dictionary<int, int> CalculateNodeDistances(Node start)
    {
        var dist = new Dictionary<int, int> { [start.Value] = 0 };
        var queue = new Queue<Node>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = Graph[queue.Dequeue().Value];
            foreach (var child in current.Children)
            {
                if (dist.TryAdd(child.Value, dist[current.Value] + 1))
                {
                    queue.Enqueue(child);
                }
            }
        }

        return dist;
    }
}

public class Node(int value)
{
    public int Value { get; set; } = value;
    public int Eccentricity { get; set; } = 0;
    public HashSet<Node> Children { get; set; } = [];
    public int XCoord { get; set; } = 0;
    public int YCoord { get; set; } = 0;
}