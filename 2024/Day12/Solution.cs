namespace AdventOfCode.Y2024.Day12;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Garden Groups")]
class Solution : Solver {

    public object PartOne(string input) => Solve(input, CalcEdges);
    public object PartTwo(string input) => Solve(input, CalcCorners);

    /// <summary>
    /// Core logic that identifies regions and sums their (Area * Metric).
    /// </summary>
    private static long Solve(string input, Func<HashSet<V2>, int> calc) {
        List<HashSet<V2>> regions = FindRegions(input);
        return regions.Sum(region => (long)region.Count * calc(region));
    }
    
    /// <summary>
    /// Calculates the standard perimeter by checking how many neighbors are NOT in the region.
    /// </summary>
    private static int CalcEdges(HashSet<V2> region) {
        int perimeter = 0;
        V2[] directions = [V2.Up, V2.Down, V2.Left, V2.Right];

        foreach (V2 pos in region) {
            foreach (V2 dir in directions) {
                if (!region.Contains(pos + dir)) perimeter++;
            }
        }
        return perimeter;
    }

    /// <summary>
    /// Calculates sides by counting corners. Each corner (convex or concave) 
    /// represents the start of a new side.
    /// </summary>
    private static int CalcCorners(HashSet<V2> region) {
        int corners = 0;
        (V2, V2)[] diagonalPairs =
        [
            (V2.Up, V2.Right),
            (V2.Right, V2.Down),
            (V2.Down, V2.Left),
            (V2.Left, V2.Up)
        ];

        foreach (V2 p in region) {
            foreach ((V2 a, V2 b) in diagonalPairs) {
                bool hasA = region.Contains(p + a);
                bool hasB = region.Contains(p + b);
                bool hasDiagonal = region.Contains(p + a + b);

                switch (hasA)
                {
                    // Convex
                    case false when !hasB:
                    // Concave
                    case true when hasB && !hasDiagonal:
                        corners++;
                        break;
                }
            }
        }
        return corners;
    }

    /// <summary>
    /// Identifies distinct connected regions of points from the input grid.
    /// Each region consists of adjacent cells marked as part of the same group.
    /// </summary>
    private static List<HashSet<V2>> FindRegions(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        HashSet<V2> visited = [];
        List<HashSet<V2>> regions = [];

        foreach (V2 pos in GetGridPoints(lines)) {
            if (visited.Contains(pos)) continue;
            regions.Add(FloodFill(pos, lines, visited));
        }

        return regions;
    }

    /// <summary>
    /// BFS to aggregate all connected points of the same type.
    /// </summary>
    private static HashSet<V2> FloodFill(V2 start, string[] lines, HashSet<V2> visited) {
        HashSet<V2> region = [];
        Queue<V2> queue = new();
        char target = lines[start.y][start.x];

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.TryDequeue(out V2 c)) {
            region.Add(c);

            foreach (V2 neighbor in GetNeighbors(c, target, lines, visited)) {
                visited.Add(neighbor);
                queue.Enqueue(neighbor);
            }
        }
        return region;
    }

    /// <summary>
    /// Helper to find adjacent points that match the target and are within bounds.
    /// </summary>
    private static IEnumerable<V2> GetNeighbors(V2 curr, char target, string[] lines, HashSet<V2> visited) {
        V2[] directions = [V2.Up, V2.Down, V2.Left, V2.Right];
        int rows = lines.Length;
        int cols = lines[0].Length;

        foreach (V2 dir in directions) {
            V2 next = curr + dir;

            if (next.x >= 0 && next.x < cols && next.y >= 0 && next.y < rows &&
                !visited.Contains(next) && 
                lines[next.y][next.x] == target) {
                yield return next;
            }
        }
    }

    /// <summary>
    /// Helper to iterate through a 2D grid
    /// </summary>
    private static IEnumerable<V2> GetGridPoints(string[] lines)
    {
        for (int y = 0; y < lines.Length; y++) {
            for (int x = 0; x < lines[y].Length; x++) {
                yield return new V2(x, y);
            }
        }
    }
}