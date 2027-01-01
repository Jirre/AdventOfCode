namespace AdventOfCode.Y2024.Day16;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Reindeer Maze")]
class Solution : Solver {
    
    private record Node(V2 Pos, V2 Dir);
    
    public object PartOne(string input) {
        (char[][] grid, V2 start, V2 goal) = Parse(input);
        Dictionary<Node, int> distances = Dijkstra(grid, goal);
        return distances[new Node(start, V2.Right)];
    }

    public object PartTwo(string input) {
        (char[][] grid, V2 start, V2 goal) = Parse(input);
        Dictionary<Node, int> distances = Dijkstra(grid, goal);
        
        Node startNode = new Node(start, V2.Right);
        Queue<Node> queue = new Queue<Node>();
        queue.Enqueue(startNode);

        HashSet<V2> bestSpots = [start];
        HashSet<Node> visited = [startNode];

        while (queue.TryDequeue(out Node current)) {
            int currentRemaining = distances[current];

            foreach ((Node next, int stepCost) in GetNeighbors(grid, current, forward: true))
            {
                // If this neighbor's cost matches exactly what we expect for a shortest path
                if (!distances.TryGetValue(next, out int nextRemaining) ||
                    nextRemaining != currentRemaining - stepCost) continue;
                
                bestSpots.Add(next.Pos);
                if (visited.Add(next)) {
                    queue.Enqueue(next);
                }
            }
        }
        return bestSpots.Count;
    }

    private static Dictionary<Node, int> Dijkstra(char[][] grid, V2 goal) {
        Dictionary<Node, int> distances = new Dictionary<Node, int>();
        PriorityQueue<Node, int> queue = new PriorityQueue<Node, int>();

        // Backward Dijkstra: Start from the goal facing all directions with 0 cost
        foreach (V2 d in new[] { V2.Up, V2.Down, V2.Left, V2.Right }) {
            Node node = new Node(goal, d);
            distances[node] = 0;
            queue.Enqueue(node, 0);
        }

        while (queue.TryDequeue(out Node curr, out int cost)) {
            if (cost > distances[curr]) continue;

            foreach ((Node prev, int stepCost) in GetNeighbors(grid, curr, forward: false)) {
                int newCost = cost + stepCost;
                if (newCost >= distances.GetValueOrDefault(prev, int.MaxValue)) continue;
                distances[prev] = newCost;
                queue.Enqueue(prev, newCost);
            }
        }
        return distances;
    }

    private static IEnumerable<(Node Node, int Cost)> GetNeighbors(char[][] grid, Node node, bool forward) {
        V2 moveDir = forward ? node.Dir : node.Dir * -1;
        V2 nextPos = node.Pos + moveDir;
        if (grid[nextPos.y][nextPos.x] != '#') {
            yield return (new Node(nextPos, node.Dir), 1);
        }
        
        yield return (node with {Dir = new V2(-node.Dir.y, node.Dir.x)}, 1000);
        yield return (node with {Dir = new V2(node.Dir.y, -node.Dir.x)}, 1000);
    }

    private static (char[][] grid, V2 start, V2 goal) Parse(string input) {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        char[][] grid = lines.Select(l => l.ToCharArray()).ToArray();
        V2 s = default, g = default;

        for (int y = 0; y < grid.Length; y++) {
            for (int x = 0; x < grid[y].Length; x++) {
                if (grid[y][x] == 'S') s = new V2(x, y);
                if (grid[y][x] == 'E') g = new V2(x, y);
            }
        }
        return (grid, s, g);
    }
}