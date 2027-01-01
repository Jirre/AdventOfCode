namespace AdventOfCode.Y2026.Day03;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Foggy Forest")]
class Solution : Solver 
{
    /// <summary>
    /// Counts axis-aligned squares whose four corners are trees.
    /// </summary>
    public object PartOne(string input)
    {
        HashSet<V2> trees = Parse(input);
        V2[] positions = trees.ToArray();
        long count = 0;
        
        foreach (V2 a in positions)
        {
            foreach (V2 b in positions)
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
        HashSet<V2> trees = Parse(input);
        V2[] positions = trees.ToArray();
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
    private static HashSet<V2> Parse(string input) =>
        input
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany((line, y) => Enumerable.Range(0, line.Length)
                .Where(x => line[x] == '#')
                .Select(x => new V2(x, y)))
            .ToHashSet();
    
    /// <summary>
    /// Counts squares with the given tree pair as a side, on either side of that edge.
    /// </summary>
    private static int CountSquares(
        HashSet<V2> trees,
        V2 a,
        V2 b)
    {
        int dx = b.x - a.x;
        int dy = b.y - a.y;

        int count = 0;

        foreach (int direction in new[] { -1, 1 })
        {
            // Rotate the edge vector 90 degrees in either direction to find the other corners.
            int px = -dy * direction;
            int py = dx * direction;

            V2 c = new V2(b.x + px, b.y + py);
            V2 d = new V2(a.x + px, a.y + py);

            if (trees.Contains(c) && trees.Contains(d))
                count++;
        }

        return count;
    }
}

