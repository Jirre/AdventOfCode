namespace AdventOfCode.Y2026.Day06;

using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Numerics;

[ProblemName("Obscured Airfield")]
class Solution : Solver
{
    private class Grid
    {
        public int Size { get; }
        public Dictionary<string, Vector2Int> Positions { get; }
        private readonly Dictionary<string, HashSet<string>> _neighbours = new();

        public Grid(string input)
        {
            foreach (string raw in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string[] parts = raw.Split('-', 2);
                foreach (string other in parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    Link(parts[0].Trim(), other);
            }

            // The input describes a complete square grid, so its node count is size squared.
            Size = (int)Math.Round(Math.Sqrt(_neighbours.Count));
            Positions = BuildPositions();
        }

        private HashSet<string> Node(string id) =>
            _neighbours.TryGetValue(id, out HashSet<string> set) ? set : _neighbours[id] = new HashSet<string>();

        private void Link(string a, string b)
        {
            Node(a).Add(b);
            Node(b).Add(a);
        }

        /// <summary>
        /// Finds the shortest distance from a node to every reachable node.
        /// </summary>
        private Dictionary<string, int> Distances(string start)
        {
            Dictionary<string, int> dist = new Dictionary<string, int> { [start] = 0 };
            Queue<string> queue = new Queue<string>([start]);
            while (queue.TryDequeue(out string c))
            {
                foreach (string next in _neighbours[c])
                {
                    if (dist.TryAdd(next, dist[c] + 1))
                        queue.Enqueue(next);
                }
            }
            return dist;
        }

        /// <summary>
        /// Assigns coordinates relative to two adjacent corners of the square grid.
        /// </summary>
        private Dictionary<string, Vector2Int> BuildPositions()
        {
            int m = Size - 1;
            // Only corners have two neighbours; adjacent corners are m wires apart.
            List<string> corners = _neighbours.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();

            Dictionary<string, int> d1 = Distances(corners[0]);
            Dictionary<string, int> d2 = Distances(corners.First(k => d1[k] == m));

            // With corners at (0,0) and (m,0), d1 = x + y and d2 = m - x + y.
            return _neighbours.Keys.ToDictionary(
                id => id,
                id => new Vector2Int((d1[id] - d2[id] + m) / 2, (d1[id] + d2[id] - m) / 2));
        }
    }
    
    /// <summary>
    /// Returns the identifier of the node at the center of the grid.
    /// </summary>
    public object PartOne(string input) {
        Grid grid = new Grid(input);
        int mid = grid.Size / 2;
        string id = grid.Positions.First(kv => kv.Value == new Vector2Int(mid, mid)).Key;
        return int.TryParse(id, out int n) ? n : id;
    }

    /// <summary>
    /// Aligns the reconstructed grid with three known nodes and returns node 2026's coordinates.
    /// </summary>
    public object PartTwo(string input)
    {
        Grid grid = new Grid(input);
        Dictionary<string, Vector2Int> targets = new Dictionary<string, Vector2Int>
        {
            ["1"] = new(47, 30),
            ["2"] = new(29, 59),
            ["3"] = new(56, 35),
        };

        // Rotation and reflection conversion functions.
        Func<Vector2Int, Vector2Int>[] orientations =
        {
            p => new Vector2Int(p.x, p.y),
            p => new Vector2Int(p.x, -p.y),
            p => new Vector2Int(-p.x, p.y),
            p => new Vector2Int(-p.x, -p.y),

            p => new Vector2Int(p.y, p.x),
            p => new Vector2Int(p.y, -p.x),
            p => new Vector2Int(-p.y, p.x),
            p => new Vector2Int(-p.y, -p.x)
        };

        foreach (Func<Vector2Int, Vector2Int> orientation in orientations)
        {
            Vector2Int node1 = orientation(grid.Positions["1"]);
            Vector2Int target1 = targets["1"];

            Vector2Int shift = new(
                target1.x - node1.x,
                target1.y - node1.y
            );

            bool matches = true;
            
            foreach (KeyValuePair<string, Vector2Int> target in targets)
            {
                Vector2Int position = orientation(grid.Positions[target.Key]);
                position += shift;

                if (position == target.Value) continue;
                matches = false;
                break;
            }

            if (!matches)
                continue;
            
            Vector2Int result = orientation(grid.Positions["2026"]);
            result += shift;

            return $"{result.x},{result.y}";
        }

        // No rotation or reflection aligns all three known lights.
        return "no valid orientation";
    }
}