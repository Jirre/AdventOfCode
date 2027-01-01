namespace AdventOfCode.Y2024.Day06;

using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;
using Shared.Parsing;

[ProblemName("Guard Gallivant")]
class Solution : Solver
{
    private readonly record struct Map(Dictionary<V2, char> Nodes, V2 Start);
    private readonly record struct Route(IEnumerable<V2> Positions, bool IsLoop);
    private readonly record struct Step(V2 Position,  V2 Direction);

    public object PartOne(string input)
    {
        Map map = ParseMap(input);
        return Walk(map.Nodes, map.Start).Positions.Count();
    }

    public object PartTwo(string input)
    {
        Map map = ParseMap(input);
        return Walk(map.Nodes, map.Start).Positions
            .AsParallel()
            .Count(pos => Walk(AddObstacle(map.Nodes, pos), map.Start).IsLoop);
    }

    private static Route Walk(Dictionary<V2, char> map, V2 start)
    {
        HashSet<Step> seen = new();

        V2 pos = start;
        V2 dir = V2.Down;

        while (map.ContainsKey(pos) && !seen.Contains(new Step(pos, dir)))
        {
            seen.Add(new Step(pos, dir));

            // If the next tile in the current direction is blocked, rotate clockwise
            if (map.TryGetValue(pos + dir, out char next) && next == '#')
            {
                dir = new V2(-dir.y, dir.x);
            }
            else
            {
                pos += dir; // move forward
            }
        }

        bool isLoop = seen.Contains(new Step(pos, dir));
        return new Route(seen.Select(s => s.Position).Distinct(), isLoop);
    }

    private static Dictionary<V2, char> AddObstacle(Dictionary<V2, char> map, V2 pos)
    {
        Dictionary<V2, char> copy = new (map)
        {
            [pos] = '#'
        };
        return copy;
    }

    private static Map ParseMap(string input)
    {
        string[] lines = input.Lines();
        Dictionary<V2, char> nodes = new Dictionary<V2, char>();

        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                nodes[new V2(x, y)] = lines[y][x];
            }
        }

        V2 start = nodes.First(kvp => kvp.Value == '^').Key;
        return new Map(nodes, start);
    }
}
