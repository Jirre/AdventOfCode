namespace AdventOfCode.Y2024.Day18;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("RAM Run")]
class Solution : Solver {
    private const int GRID_SIZE = 70;

    public object PartOne(string input) {
        V2[] blocks = ParseCoordinates(input);
        return FindShortestPath(blocks.Take(1024), GRID_SIZE);
    }

    public object PartTwo(string input) {
        V2[] blocks = ParseCoordinates(input);
        
        int low = 0;
        int high = blocks.Length - 1;
        int resultIndex = -1;

        // Binary search to find the exact index of the block that breaks the path
        while (low <= high) {
            int mid = low + (high - low) / 2;
            
            if (FindShortestPath(blocks.Take(mid + 1), GRID_SIZE) == null) {
                resultIndex = mid; // Continue search for an earlier one
                high = mid - 1;
            } else {
                low = mid + 1;
            }
        }

        V2 resultBlock = blocks[resultIndex];
        return $"{resultBlock.x},{resultBlock.y}";
    }

    private static int? FindShortestPath(IEnumerable<V2> obstacles, int size) {
        V2 start = V2.Zero;
        V2 goal = new V2(size, size);
        HashSet<V2> occupied = [..obstacles, start];

        Queue<(V2 Pos, int Dist)> queue = new Queue<(V2 Pos, int Dist)>();
        queue.Enqueue((start, 0));
        
        ReadOnlySpan<V2> directions = [
            new(1, 0), new(-1, 0), new(0, 1), new(0, -1)
        ];

        while (queue.TryDequeue(out var current)) {
            if (current.Pos == goal) return current.Dist;

            foreach (V2 dir in directions) {
                V2 next = current.Pos + dir;

                if (IsInsideGrid(next, size) && occupied.Add(next)) {
                    queue.Enqueue((next, current.Dist + 1));
                }
            }
        }
        return null;
    }

    private static bool IsInsideGrid(V2 p, int size) => 
        p.x >= 0 && p.x <= size && p.y >= 0 && p.y <= size;

    private static V2[] ParseCoordinates(string input) =>
        Regex.Matches(input, @"(\d+),(\d+)")
            .Select(m => new V2(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)))
            .ToArray();
}