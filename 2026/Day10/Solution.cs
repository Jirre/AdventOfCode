using Shared.Numerics;

namespace AdventOfCode.Y2026.Day10;

using System;
using System.Collections.Generic;
using System.Linq;

[ProblemName("Icy Expanse")]
class Solution : Solver 
{
    public object PartOne(string input) => Solve(input, SolveIndividually);

    /// <summary>
    /// Calculates the total distance required when each entity moves independently to its corresponding target.
    /// </summary>
    private long SolveIndividually(Map map)
    {
        Vector2Int[] entities = map.FindAll('@');
        Dictionary<Vector2Int, int>[] targetDistances = map.TargetDistances();
        return entities.Zip(targetDistances, (entity, distances) => distances[entity]).Sum();
    }
    
    public object PartTwo(string input) => Solve(input, SolveBroadcast);

    /// <summary>
    /// Determines the minimum number of broadcast moves required to place all entities on target tiles.
    /// </summary>
    private static long SolveBroadcast(Map map)
    {
        Vector2Int[] start = map.FindAll('@');
        Dictionary<Vector2Int, int>[] targetDistances = map.TargetDistances();

        PriorityQueue<(Vector2Int[] Entities, int Steps), int> open = new ();
        HashSet<Vector2Int[]> visited = new (new Comparer());

        open.Enqueue((start, 0), Estimate(start, targetDistances));
        while (open.Count > 0) 
        {
            (Vector2Int[] entities, int steps) = open.Dequeue();

            if (!visited.Add(entities))
                continue;
            
            if (map.AllOnTarget(entities))
                return steps;

            foreach (Vector2Int direction in Map.DIRECTIONS) 
            {
                Vector2Int[] moved = Broadcast(map, entities, direction);
                if (!visited.Contains(moved)) 
                {
                    open.Enqueue((moved, steps + 1), steps + 1 + Estimate(moved, targetDistances));
                }
            }
        }
        throw new InvalidOperationException("Region cannot be solved");
    }

    /// <summary>
    /// Estimates the remaining cost by finding the greatest known distance from any entity to its corresponding target.
    /// </summary>
    private static int Estimate(Vector2Int[] entities, Dictionary<Vector2Int, int>[] distances) =>
        entities.Zip(distances, (e, d) => d[e]).Max();

    /// <summary>
    /// Moves each entity one step in the specified direction when the destination tile is open; otherwise leaves it in place.
    /// </summary>
    private static Vector2Int[] Broadcast(Map map, Vector2Int[] entities, Vector2Int direction) =>
        entities.Select(e => map.IsOpen(e + direction) ? e + direction : e)
            .ToArray();

    /// <summary>
    /// Parses the input into separate map regions, applies the specified solver function to each region, and returns the product of the results.
    /// </summary>
    private static long Solve(string input, Func<Map, long> solveFn)
    {
        string[] regions = input.Replace("\r", "").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        long product = 1;
        foreach (string region in regions) 
        {
            string[] lines = region.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Map map = new Map();
            for (int y = 0; y < lines.Length; y++) 
            {
                for (int x = 0; x < lines[y].Length; x++) 
                {
                    map[new Vector2Int(x, y)] = lines[y][x];
                }
            }
            product *= solveFn(map);
        }
        return product;
    }
}

internal class Map : Dictionary<Vector2Int, char>
{
    public static readonly Vector2Int[] DIRECTIONS =
        [Vector2Int.Up, Vector2Int.Down, Vector2Int.Left, Vector2Int.Right];

    /// <summary>
    /// Finds all positions in the map that contain the specified tile.
    /// </summary>
    public Vector2Int[] FindAll(char tile) =>
        this.Where(kv => kv.Value == tile)
            .Select(kv => kv.Key)
            .OrderBy(p => p.x)
            .ToArray();

    /// <summary>
    /// Determines whether the specified position is traversable on the map.
    /// </summary>
    public bool IsOpen(Vector2Int pos) =>
        this.GetValueOrDefault(pos, '#') != '#';

    /// <summary>
    /// Computes the shortest path distances from each target tile to all reachable positions in the map.
    /// </summary>
    public Dictionary<Vector2Int, int>[] TargetDistances() =>
        FindAll('S').Select(DistancesFrom).ToArray();

    /// <summary>
    /// Computes the shortest walking distance from the specified position to every reachable open tile on the map.
    /// </summary>
    private Dictionary<Vector2Int, int> DistancesFrom(Vector2Int pos)
    {
        Dictionary<Vector2Int, int> distances = new Dictionary<Vector2Int, int> { [pos] = 0 };
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(pos);

        while (queue.Count > 0) 
        {
            Vector2Int position = queue.Dequeue();
            foreach (Vector2Int direction in DIRECTIONS) 
            {
                Vector2Int next = position + direction;
                if (!IsOpen(next) || distances.ContainsKey(next)) continue;
                distances[next] = distances[position] + 1;
                queue.Enqueue(next);
            }
        }
        return distances;
    }

    /// <summary>
    /// Determines whether every entity is positioned on a target tile.
    /// </summary>
    public bool AllOnTarget(Vector2Int[] entities) =>
        entities.All(e => this[e] == 'S');
}

/// <summary>
/// Compares arrays of <see cref="Vector2Int"/> values by sequence content.
/// </summary>
/// <remarks>
/// Two arrays are considered equal when they contain the same positions in the same order.
/// The generated hash code is based on each vector in sequence, making this comparer suitable
/// for hash-based collections that store ordered entity position states.
/// </remarks>
internal class Comparer : IEqualityComparer<Vector2Int[]> {
    public bool Equals(Vector2Int[] a, Vector2Int[] b) => a.AsSpan().SequenceEqual(b);

    public int GetHashCode(Vector2Int[] entities) {
        HashCode hash = new HashCode();
        foreach (Vector2Int e in entities) {
            hash.Add(e);
        }
        return hash.ToHashCode();
    }
}