namespace AdventOfCode.Y2026.Day10;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Icy Expanse")]
class Solution : Solver 
{
    public object PartOne(string input) => Solve(input, SolveIndividually);

    /// <summary>
    /// Calculates the total distance required when each entity moves independently to its corresponding target.
    /// </summary>
    private long SolveIndividually(Map map)
    {
        V2[] entities = map.FindAll('@');
        Dictionary<V2, int>[] targetDistances = map.TargetDistances();
        return entities.Zip(targetDistances, (entity, distances) => distances[entity]).Sum();
    }
    
    public object PartTwo(string input) => Solve(input, SolveBroadcast);

    /// <summary>
    /// Determines the minimum number of broadcast moves required to place all entities on target tiles.
    /// </summary>
    private static long SolveBroadcast(Map map)
    {
        V2[] start = map.FindAll('@');
        Dictionary<V2, int>[] targetDistances = map.TargetDistances();

        PriorityQueue<(V2[] Entities, int Steps), int> open = new ();
        HashSet<V2[]> visited = new (new Comparer());

        open.Enqueue((start, 0), Estimate(start, targetDistances));
        while (open.Count > 0) 
        {
            (V2[] entities, int steps) = open.Dequeue();

            if (!visited.Add(entities))
                continue;
            
            if (map.AllOnTarget(entities))
                return steps;

            foreach (V2 direction in Map.DIRECTIONS) 
            {
                V2[] moved = Broadcast(map, entities, direction);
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
    private static int Estimate(V2[] entities, Dictionary<V2, int>[] distances) =>
        entities.Zip(distances, (e, d) => d[e]).Max();

    /// <summary>
    /// Moves each entity one step in the specified direction when the destination tile is open; otherwise leaves it in place.
    /// </summary>
    private static V2[] Broadcast(Map map, V2[] entities, V2 direction) =>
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
                    map[new V2(x, y)] = lines[y][x];
                }
            }
            product *= solveFn(map);
        }
        return product;
    }
}

internal class Map : Dictionary<V2, char>
{
    public static readonly V2[] DIRECTIONS =
        [V2.Up, V2.Down, V2.Left, V2.Right];

    /// <summary>
    /// Finds all positions in the map that contain the specified tile.
    /// </summary>
    public V2[] FindAll(char tile) =>
        this.Where(kv => kv.Value == tile)
            .Select(kv => kv.Key)
            .OrderBy(p => p.x)
            .ToArray();

    /// <summary>
    /// Determines whether the specified position is traversable on the map.
    /// </summary>
    public bool IsOpen(V2 pos) =>
        this.GetValueOrDefault(pos, '#') != '#';

    /// <summary>
    /// Computes the shortest path distances from each target tile to all reachable positions in the map.
    /// </summary>
    public Dictionary<V2, int>[] TargetDistances() =>
        FindAll('S').Select(DistancesFrom).ToArray();

    /// <summary>
    /// Computes the shortest walking distance from the specified position to every reachable open tile on the map.
    /// </summary>
    private Dictionary<V2, int> DistancesFrom(V2 pos)
    {
        Dictionary<V2, int> distances = new Dictionary<V2, int> { [pos] = 0 };
        Queue<V2> queue = new Queue<V2>();
        queue.Enqueue(pos);

        while (queue.Count > 0) 
        {
            V2 position = queue.Dequeue();
            foreach (V2 direction in DIRECTIONS) 
            {
                V2 next = position + direction;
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
    public bool AllOnTarget(V2[] entities) =>
        entities.All(e => this[e] == 'S');
}

/// <summary>
/// Compares arrays of <see cref="V2"/> values by sequence content.
/// </summary>
/// <remarks>
/// Two arrays are considered equal when they contain the same positions in the same order.
/// The generated hash code is based on each vector in sequence, making this comparer suitable
/// for hash-based collections that store ordered entity position states.
/// </remarks>
internal class Comparer : IEqualityComparer<V2[]> {
    public bool Equals(V2[] a, V2[] b) => a.AsSpan().SequenceEqual(b);

    public int GetHashCode(V2[] entities) {
        HashCode hash = new HashCode();
        foreach (V2 e in entities) {
            hash.Add(e);
        }
        return hash.ToHashCode();
    }
}