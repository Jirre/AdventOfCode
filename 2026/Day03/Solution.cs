namespace AdventOfCode.Y2026.Day03;

using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Numerics;

[ProblemName("Foggy Forest")]
class Solution : Solver 
{
    /// <summary>
    /// Counts axis-aligned squares whose four corners are trees.
    /// </summary>
    public object PartOne(string input)
    {
        HashSet<Vector2Int> trees = Parse(input);
        Vector2Int[] positions = trees.ToArray();
        long count = 0;
        
        foreach (Vector2Int a in positions)
        {
            foreach (Vector2Int b in positions)
            {
                // Only consider pairs on the same row, going right.
                if (b.y != a.y || b.x <= a.x)
                    continue;

                // Find the bottom corners.
                int bottom = a.y + (b.x - a.x);

                if (trees.Contains(a with {y = bottom}) &&
                    trees.Contains(b with {y = bottom}))
                    count++;
            }
        }

        return count;
    }
    
    /// <summary>
    /// Counts squares of any orientation whose four corners are trees.
    /// </summary>
    public object PartTwo(string input)
    {
        HashSet<Vector2Int> trees = Parse(input);
        Vector2Int[] positions = trees.ToArray();
        long count = 0;

        for (int i = 0; i < positions.Length; i++)
        {
            for (int j = i + 1; j < positions.Length; j++)
            {
                count += CountSquares(trees, positions[i], positions[j]);
            }
        }

        // Every square is found 4 times, as each tree finds a square it's a part of.
        return count / 4;
    }

    /// <summary>
    /// Parses the tree map into a set of their positions.
    /// </summary>
    private static HashSet<Vector2Int> Parse(string input) =>
        input
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) => Enumerable.Range(0, line.Length)
                .Where(x => line[x] == '#')
                .Select(x => new Vector2Int(x, y)))
            .ToHashSet();
    
    /// <summary>
    /// Counts squares with the given tree pair as a side, on either side of that edge.
    /// </summary>
    private static int CountSquares(
        HashSet<Vector2Int> trees,
        Vector2Int a,
        Vector2Int b)
    {
        int dx = b.x - a.x;
        int dy = b.y - a.y;

        int count = 0;

        foreach (int direction in new[] { -1, 1 })
        {
            // Rotate the edge vector 90 degrees in either direction to find the other corners.
            int px = -dy * direction;
            int py = dx * direction;

            Vector2Int c = new Vector2Int(b.x + px, b.y + py);
            Vector2Int d = new Vector2Int(a.x + px, a.y + py);

            if (trees.Contains(c) && trees.Contains(d))
                count++;
        }

        return count;
    }
}

