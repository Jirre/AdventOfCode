namespace AdventOfCode.Y2024.Day04;

using System.Collections.Generic;
using System.Linq;
using Shared.Parsing;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Ceres Search")]
class Solution : Solver
{
    public object PartOne(string input)
    {
        Dictionary<V2, char> map = ParseMap(input);
        V2[] directions = new[]
        {
            V2.Right,
            V2.Right + V2.Down,
            V2.Down + V2.Left,
            V2.Down
        };

        return map.Keys.Sum(pt => directions.Count(dir => Matches(map, pt, dir, "XMAS")));
    }

    public object PartTwo(string input)
    {
        Dictionary<V2, char> map = ParseMap(input);
        return map.Keys.Count(pt =>
            Matches(map, pt + V2.Up + V2.Left, V2.Down + V2.Right, "MAS") &&
            Matches(map, pt + V2.Down + V2.Left, V2.Up + V2.Right, "MAS")
        );
    }
    
    private static Dictionary<V2, char> ParseMap(string input)
    {
        string[] lines = input.Lines();
        Dictionary<V2, char> map = new Dictionary<V2, char>();

        for (int y = 0; y < lines.Length; y++)
        {
            string line = lines[y];
            for (int x = 0; x < line.Length; x++)
            {
                map[new V2(x, y)] = line[x];
            }
        }

        return map;
    }

    private static bool Matches(Dictionary<V2, char> map, V2 pt, V2 dir, string pattern) =>
        MatchesForward(map, pt, dir, pattern) || 
        MatchesReverse(map, pt, dir, pattern);

    private static bool MatchesForward(Dictionary<V2, char> map, V2 pt, V2 dir, string pattern)
    {
        for (int i = 0; i < pattern.Length; i++)
        {
            if (!map.TryGetValue(pt + dir * i, out char c) ||
                c != pattern[i])
                return false;
        }
        return true;
    }

    private static bool MatchesReverse(Dictionary<V2, char> map, V2 pt, V2 dir, string pattern)
    {
        for (int i = 0; i < pattern.Length; i++)
        {
            if (!map.TryGetValue(pt + dir * i, out char c) || c != pattern[pattern.Length - 1 - i])
                return false;
        }
        return true;
    }
}
