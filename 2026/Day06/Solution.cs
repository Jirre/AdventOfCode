namespace AdventOfCode.Y2026.Day06;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Obscured Airfield")]
class Solution : Solver
{
    private class Grid
    {
        public int Size { get; }
        public Dictionary<string, V2> Positions { get; }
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
        private Dictionary<string, V2> BuildPositions()
        {
            int m = Size - 1;
            // Only corners have two neighbours; adjacent corners are m wires apart.
            List<string> corners = _neighbours.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();

            Dictionary<string, int> d1 = Distances(corners[0]);
            Dictionary<string, int> d2 = Distances(corners.First(k => d1[k] == m));

            // With corners at (0,0) and (m,0), d1 = x + y and d2 = m - x + y.
            return _neighbours.Keys.ToDictionary(
                id => id,
                id => new V2((d1[id] - d2[id] + m) / 2, (d1[id] + d2[id] - m) / 2));
        }
    }
    
    /// <summary>
    /// Returns the identifier of the node at the center of the grid.
    /// </summary>
    public object PartOne(string input) {
        Grid grid = new Grid(input);
        int mid = grid.Size / 2;
        string id = grid.Positions.First(kv => kv.Value == new V2(mid, mid)).Key;
        return int.TryParse(id, out int n) ? n : id;
    }

    /// <summary>
    /// Aligns the reconstructed grid with three known nodes and returns node 2026's coordinates.
    /// </summary>
    public object PartTwo(string input)
    {
        Grid grid = new Grid(input);
        Dictionary<string, V2> targets = new Dictionary<string, V2>
        {
            ["1"] = new(47, 30),
            ["2"] = new(29, 59),
            ["3"] = new(56, 35),
        };

        // Rotation and reflection conversion functions.
        Func<V2, V2>[] orientations =
        {
            p => new V2(p.x, p.y),
            p => new V2(p.x, -p.y),
            p => new V2(-p.x, p.y),
            p => new V2(-p.x, -p.y),

            p => new V2(p.y, p.x),
            p => new V2(p.y, -p.x),
            p => new V2(-p.y, p.x),
            p => new V2(-p.y, -p.x)
        };

        foreach (Func<V2, V2> orientation in orientations)
        {
            V2 node1 = orientation(grid.Positions["1"]);
            V2 target1 = targets["1"];

            V2 shift = new(
                target1.x - node1.x,
                target1.y - node1.y
            );

            bool matches = true;
            
            foreach (KeyValuePair<string, V2> target in targets)
            {
                V2 position = orientation(grid.Positions[target.Key]);
                position += shift;

                if (position == target.Value) continue;
                matches = false;
                break;
            }

            if (!matches)
                continue;
            
            V2 result = orientation(grid.Positions["2026"]);
            result += shift;

            return $"{result.x},{result.y}";
        }

        // No rotation or reflection aligns all three known lights.
        return "no valid orientation";
    }
}